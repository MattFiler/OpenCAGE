using AlienPAK;
using CATHODE;
using CATHODE.ShaderTypes;
using CathodeLib;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;

namespace OpenCAGE.ModelExport
{
    internal sealed partial class SceneExporter
    {
        private readonly Dictionary<int, float> _cutoffs = new Dictionary<int, float>();
        private readonly Dictionary<int, float> _packedUv = new Dictionary<int, float>();

        private static bool Feature(Shaders.Shader shader, string name)
        {
            int? bit = ShaderUtility.GetShaderFunctionalityIndex(shader.Ubershader, ShaderIndexType.FEATURES, name);
            return bit.HasValue && (shader.UbershaderFeatureFlags & (1L << bit.Value)) != 0;
        }

        // A glTF base-colour texture carries coverage in its alpha channel. The game can
        // sample a second texture (even at a different scale) to supply that channel.
        private string DiffuseTexture(Materials.Material material, int index, ref float opacity, out bool alpha)
        {
            var diffuse = MaterialApplier.GetDiffuseTexture(material);
            var shader = material.Shader;
            alpha = opacity < 1;
            if (shader == null) return Texture(diffuse);

            bool environment = shader.Ubershader == SHADER_LIST.CA_ENVIRONMENT;
            bool glass = environment && Feature(shader, "GLASS");
            bool cutout = Feature(shader, "ALPHA_TEST") && !Feature(shader, "SIGNED_DISTANCE_FIELD");
            bool decal = Feature(shader, "DECAL");
            var mask = Feature(shader, "SEPARATE_ALPHA") ? MaterialApplier.GetSamplerTexture(material,
                s => ShaderUtility.GetShaderFunctionalityIndex(s.Ubershader, ShaderIndexType.SAMPLERS, "SEPARATE_ALPHA_MAP") ?? -1) : null;
            bool blend = glass || mask != null || decal || MaterialApplier.HasAlphaBlendingEnabled(shader)
                || Feature(shader, "FOG_ALPHA") || Feature(shader, "VERTEX_ALPHA_OPACITY_ONLY");
            if (!blend && !cutout) return Texture(diffuse);
            alpha = true;
            opacity *= MaterialApplier.GetDiffuseTint(material).A / 255f;
            if (environment && decal)
                opacity *= Clamp(MaterialApplier.GetRemappedShaderFloat(material, (int)CA_ENVIRONMENT.PARAMETERS.OPACITY_MODIFIER_VALUE, 1));
            if (cutout && !glass)
                _cutoffs[index] = shader.Ubershader == SHADER_LIST.CA_DECAL_ENVIRONMENT
                    ? Clamp(MaterialApplier.GetRemappedShaderFloat(material, (int)CA_DECAL_ENVIRONMENT.PARAMETERS.ALPHATHRESHOLD_RANGE, .5f)) : .5f;

            if (mask == null && !glass) return Texture(diffuse);
            float pane = glass ? GlassOpacity(material) : 0;
            // A8 signage and distance fields are a single byte per texel. The DDS
            // colour decoder cannot read them, so sample their top mip directly.
            var raw = mask?.Format == Textures.TextureFormat.A8
                ? (mask.TextureStreamed?.Content != null ? mask.TextureStreamed : mask.TexturePersistent) : null;
            if (raw != null && (raw.Width <= 0 || raw.Height <= 0 || raw.Content == null || raw.Content.Length < (long)raw.Width * raw.Height))
                raw = null;
            using (Bitmap colour = diffuse?.ToBitmap())
            using (Bitmap separate = raw == null ? mask?.ToBitmap() : null)
            {
                if (mask != null && separate == null && raw == null) _warnings.Add("Could not decode alpha mask " + mask.Name);
                if (colour == null && separate == null && raw == null)
                {
                    if (glass) opacity = pane;
                    return Texture(diffuse);
                }

                float scale = MaterialApplier.GetDiffuseUvScale(material);
                int colourTiles = 1, maskTiles = 1;
                if (separate != null || raw != null)
                {
                    int param = ShaderUtility.GetShaderFunctionalityIndex(shader.Ubershader, ShaderIndexType.PARAMETERS, "SEPARATE_ALPHA_UV_MULT") ?? -1;
                    float maskScale = MaterialApplier.GetRemappedShaderFloat(material, param, 1);
                    if (colour == null) _packedUv[index] = maskScale;
                    else if (scale > 0 && maskScale > 0 && scale != maskScale)
                    {
                        // Find a short common repeating tile. Bound the output size for large maps.
                        for (int n = 1; n <= 16; n++)
                        {
                            float repeats = maskScale / scale * n;
                            int m = (int)Math.Round(repeats);
                            if (m < 1 || m > 16 || Math.Abs(repeats - m) > .0001f) continue;
                            colourTiles = n;
                            maskTiles = m;
                            _packedUv[index] = scale / n;
                            break;
                        }
                        if (!_packedUv.ContainsKey(index)) _warnings.Add("Approximated alpha tiling on " + material.Name);
                    }
                }

                int channel = 3;
                if (Feature(shader, "SEPARATE_ALPHA_MAP_USE_GREEN_CHANNEL"))
                    channel = environment ? 2 : 1; // BGRA. Environment shaders actually sample red.
                string file = "Alpha_" + index + "_" + SafeName(material.Name) + ".png";
                string path = Path.Combine(Directory.CreateDirectory(Path.Combine(_folder, "Textures")).FullName, file);
                using (var combined = CombineAlpha(colour, separate, raw, colourTiles, maskTiles, channel, pane, glass ? Clamp(opacity) : 1))
                    combined.Save(path, ImageFormat.Png);
                if (glass) opacity = 1; // Tint alpha affects the dust coverage, not the clear pane.
                return _format.PrefersPng ? path : "Textures/" + file;
            }
        }

        // Head-on approximation of the viewport's GlassBlock. A static texture cannot
        // reproduce the change in transmission and Fresnel reflection at grazing angles.
        private static float GlassOpacity(Materials.Material material)
        {
            float density = Math.Max(0, MaterialApplier.GetRemappedShaderFloat(material, (int)CA_ENVIRONMENT.PARAMETERS.GLASS_DENSITY, 0));
            float fresnel = Clamp(.04f * MaterialApplier.GetRemappedShaderFloat(material, (int)CA_ENVIRONMENT.PARAMETERS.FRESNEL_INTENSITY, 1));
            int slot = (int)CA_ENVIRONMENT.PARAMETERS.GLASS_TINT;
            var remaps = material.Shader.PixelShaderParameterRemaps;
            int offset = slot < remaps.Count ? remaps[slot] : 255;
            if (offset == 255 || offset + 2 >= material.PixelShaderConstants.Count) return fresnel;
            float Through(int i) => (float)Math.Pow(Math.Max(.001f, material.PixelShaderConstants[offset + i]), density);
            return Clamp(1 - (1 - fresnel) * (.299f * Through(0) + .587f * Through(1) + .114f * Through(2)));
        }

        private static byte[] Pixels(Bitmap bitmap)
        {
            if (bitmap == null) return null;
            var data = bitmap.LockBits(new Rectangle(0, 0, bitmap.Width, bitmap.Height), ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
            try
            {
                int row = bitmap.Width * 4;
                byte[] pixels = new byte[row * bitmap.Height];
                for (int y = 0; y < bitmap.Height; y++)
                    Marshal.Copy(IntPtr.Add(data.Scan0, y * data.Stride), pixels, row * y, row);
                return pixels;
            }
            finally { bitmap.UnlockBits(data); }
        }

        private static Bitmap CombineAlpha(Bitmap colour, Bitmap mask, Textures.TEX4.Texture raw, int colourTiles, int maskTiles, int channel, float pane, float coverage)
        {
            byte[] rgb = Pixels(colour), alpha = Pixels(mask);
            int cw = colour?.Width ?? 1, ch = colour?.Height ?? 1, mw = mask?.Width ?? raw?.Width ?? 1, mh = mask?.Height ?? raw?.Height ?? 1;
            int width = Math.Min(4096, Math.Max(cw * colourTiles, mw * maskTiles));
            int height = Math.Min(4096, Math.Max(ch * colourTiles, mh * maskTiles));
            if (alpha != null && channel == 3)
            {
                // A separate greyscale mask without an alpha channel stores coverage in RGB.
                channel = -1;
                for (int i = 3; i < alpha.Length; i += 4)
                    if (alpha[i] != 255) { channel = 3; break; }
            }
            var linear = new float[256];
            for (int i = 0; i < linear.Length; i++) linear[i] = (float)MathsUtils.sRGBToLinear(i / 255f);
            var result = new Bitmap(width, height, PixelFormat.Format32bppArgb);
            var data = result.LockBits(new Rectangle(0, 0, width, height), ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);
            try
            {
                byte[] row = new byte[width * 4];
                for (int y = 0; y < height; y++)
                {
                    int cy = y * colourTiles * ch / height % ch * cw;
                    int my = y * maskTiles * mh / height % mh * mw;
                    for (int x = 0; x < width; x++)
                    {
                        int c = 4 * (cy + x * colourTiles * cw / width % cw);
                        int m = 4 * (my + x * maskTiles * mw / width % mw);
                        for (int k = 0; k < 3; k++) row[4*x+k] = rgb == null ? (byte)255 : rgb[c+k];
                        float a;
                        if (raw != null) a = raw.Content[m / 4] / 255f;
                        else if (alpha == null) a = rgb[c+3] / 255f;
                        else if (channel == 3) a = alpha[m+3] / 255f;
                        else if (channel >= 0) a = linear[alpha[m+channel]];
                        else a = linear[Math.Max(alpha[m], Math.Max(alpha[m+1], alpha[m+2]))];
                        row[4*x+3] = (byte)Math.Round(255 * Clamp(pane + (1 - pane) * a * coverage));
                    }
                    Marshal.Copy(row, 0, IntPtr.Add(data.Scan0, y * data.Stride), row.Length);
                }
            }
            finally { result.UnlockBits(data); }
            return result;
        }
    }
}
