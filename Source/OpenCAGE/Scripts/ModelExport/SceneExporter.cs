using AlienPAK;
using Assimp;
using CathodeLib;
using CATHODE;
using CATHODE.ShaderTypes;
using CATHODE.Enums;
using CATHODE.Scripting;
using CATHODE.Scripting.Internal;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using Vector3 = System.Numerics.Vector3;
using Matrix = System.Numerics.Matrix4x4;
using Submesh = CATHODE.Models.CS2.Component.LOD.Submesh;

namespace OpenCAGE.ModelExport
{
    internal sealed partial class SceneExporter
    {
        private readonly Level _level;
        private readonly ModelExporter.Format _format;
        private readonly string _folder;
        private readonly string _levelName;
        private readonly Scene _models = NewScene("Models");
        private readonly Scene _collision = NewScene("Collision");
        private readonly Scene _occluders = NewScene("Occluders");
        private readonly Dictionary<(Scene, Submesh, int), int> _meshes = new Dictionary<(Scene, Submesh, int), int>();
        private readonly Dictionary<(Materials.Material, Vector3, float), int> _materials = new Dictionary<(Materials.Material, Vector3, float), int>();
        private readonly Dictionary<Textures.TEX4, string> _textures = new Dictionary<Textures.TEX4, string>();
        private readonly Dictionary<HavokPackfile.StaticCompoundShape, int> _proxies = new Dictionary<HavokPackfile.StaticCompoundShape, int>();
        private readonly JArray _lights = new JArray(), _lightNodes = new JArray();
        private readonly List<string> _warnings = new List<string>();
        private readonly Dictionary<int, float> _normalScales = new Dictionary<int, float>();
        private int _barrier = -1;
        private int _instances;

        private static Scene NewScene(string name) => new Scene { RootNode = new Node(name) };

        public SceneExporter(Level level, ModelExporter.Format format, string destination)
        {
            _level = level;
            _format = format;
            _levelName = SafeName(Path.GetFileName(level.Name.TrimEnd('/', '\\')));
            string stem = Path.Combine(destination, _levelName);
            _folder = stem;
            for (int i = 2; Directory.Exists(_folder) || File.Exists(_folder); i++)
                _folder = stem + "_" + i;
        }

        private static string SafeName(string name)
        {
            string clean = new string((name ?? "").Select(c => char.IsLetterOrDigit(c) || c == '-' ? c : '_').Take(72).ToArray());
            return clean.Length == 0 ? "Scene" : clean;
        }

        public string Write(bool lights, bool collision, bool occluders, bool volumetrics, bool decals, IProgress<string> progress)
        {
            Directory.CreateDirectory(_folder);
            _collision.Materials.Add(new Material { Name = "Collision", ColorDiffuse = new Color4D(0.1f, 0.8f, 1, 1) });
            _occluders.Materials.Add(new Material { Name = "Occluders", ColorDiffuse = new Color4D(1, 0.15f, 0.1f, 1) });
            progress?.Report("Resolving level instances...");
            Instancing.VisitScene(_level, (entity, run, proxy) =>
            {
                var function = (FunctionEntity)entity.Entity;
                var type = function.function.AsFunctionType;
                if (type == FunctionType.LightReference && !lights || type == FunctionType.CollisionBarrier && !collision) return;
                string name = SafeName(_level.Commands.Utils.GetEntityName(entity.Composite, function)) + "_" + (++_instances);
                var world = entity.CalculateWorldTransformMatrix();
                if (type == FunctionType.LightReference)
                {
                    AddLight(entity, name, world);
                    return;
                }
                if (type == FunctionType.CollisionBarrier)
                {
                    if (entity.Bools.Get(ShortGuids.static_collision)) AddBarrier(entity, name, world);
                    return;
                }
                if (collision && proxy != null) AddCollision(proxy, name, world);
                if (_instances % 100 == 0) progress?.Report($"Processing instance {_instances:N0}...");
                if (run == null) return;
                int part = 0;
                foreach (var element in run)
                {
                    var model = element?.Model;
                    if (model == null) continue;
                    var material = element.Material ?? model.Material;
                    var shader = material?.Shader?.Ubershader;
                    // CA_DECAL projects through a box. CA_DECAL_ENVIRONMENT is a surface material.
                    if (!decals && shader == SHADER_LIST.CA_DECAL) continue;
                    bool occlusion = shader == SHADER_LIST.CA_OCCLUSION_CULLING || shader == SHADER_LIST.CA_OCCLUSION_TEST;
                    // These model parts simulate beams of light. The viewport skips their
                    // shaders. Classify each resolved material so the fixture itself stays.
                    bool volume = shader == SHADER_LIST.CA_FOGPLANE || shader == SHADER_LIST.CA_VOLUME_LIGHT;
                    if ((occlusion && !occluders) || (volume && !volumetrics)) continue;
                    Scene scene = occlusion ? _occluders : _models;
                    int index = occlusion ? -1 : MaterialIndex(material, entity);
                    if (!_meshes.TryGetValue((scene, model, index), out int mesh))
                    {
                        mesh = scene.MeshCount;
                        var geometry = ModelIO.ToAssimpMesh(model, "Mesh_" + mesh, Math.Max(index, 0), _format.FlipUVs, out _, _format.UnitScale);
                        if (geometry.FaceCount == 0) continue;
                        if (scene == _models) ApplySurface(geometry, material);
                        scene.Meshes.Add(geometry);
                        _meshes.Add((scene, model, index), mesh);
                    }
                    Place(scene, mesh, name + "_" + part++, world);
                }
            });

            foreach (Scene scene in new[] { _models, _collision, _occluders })
            {
                if (scene.MeshCount == 0) continue;
                string name = scene.RootNode.Name;
                progress?.Report("Writing " + name.ToLowerInvariant() + "...");
                string suffix = scene == _models ? "" : " " + name;
                string path = Path.Combine(_folder, _levelName + suffix + _format.Extension);
                if (scene == _models && (_format.Extension == ".gltf" || _format.Extension == ".glb"))
                    GltfExporter.Export(scene, path, _format.Extension == ".glb", _normalScales, _cutoffs);
                else
                    ModelExporter.Write(scene, path);
                if (!File.Exists(path) || new FileInfo(path).Length == 0) throw new IOException("Could not write " + path);
            }
            if (_lights.Count > 0) WriteLights();
            if (_warnings.Count > 0) File.WriteAllLines(Path.Combine(_folder, "Warnings.txt"), _warnings);
            return $"{_models.RootNode.ChildCount:N0} model parts, {_lightNodes.Count:N0} lights, {_collision.RootNode.ChildCount:N0} colliders and {_occluders.RootNode.ChildCount:N0} occluders.\n\n{_folder}"
                + (_warnings.Count == 0 ? "" : "\n\nSee Warnings.txt for texture warnings.");
        }

        private void Place(Scene scene, int index, string name, Matrix world)
        {
            Matrix transform = ModelIO.ToFileSpace(world);
            transform.Translation *= _format.UnitScale;
            Node node = new Node(name) { Transform = ModelIO.ToAssimp(transform) };
            node.MeshIndices.Add(index);
            scene.RootNode.Children.Add(node);
        }

        // Match ModelReferenceMaterialOverrides.TintsWithVertexColour in the viewport.
        // glTF multiplies COLOR_0 into the base colour even when the game uses it as a mask.
        private static bool TintsWithVertexColour(Shaders.Shader shader)
        {
            if (shader?.Ubershader != SHADER_LIST.CA_ENVIRONMENT) return false;
            bool Has(CA_ENVIRONMENT.FEATURES feature) => (shader.UbershaderFeatureFlags & (1L << (int)feature)) != 0;
            return Has(CA_ENVIRONMENT.FEATURES.VERTEX_COLOUR)
                && !Has(CA_ENVIRONMENT.FEATURES.VERTEX_AMBIENT_OCCLUSION)
                && !Has(CA_ENVIRONMENT.FEATURES.ALPHABLEND_NOISE)
                && !Has(CA_ENVIRONMENT.FEATURES.DIRT_MAPPING)
                && !Has(CA_ENVIRONMENT.FEATURES.AMBIENT_OCCLUSION_MAPPING);
        }

        private void ApplySurface(Mesh mesh, Materials.Material material)
        {
            if (!TintsWithVertexColour(material?.Shader))
                mesh.VertexColorChannels[0].Clear();
            if (material?.Shader == null || !mesh.HasTextureCoords(0)) return;

            // Only the scene bakes the shader's tiling. Standalone model exports need
            // the original UVs for reimport. Scale before the format's V flip.
            float scale = _packedUv.TryGetValue(mesh.MaterialIndex, out float packed) ? packed : MaterialApplier.GetDiffuseUvScale(material);
            if (MaterialApplier.GetNormalMapTexture(material) != null)
            {
                float normal = MaterialApplier.GetNormalUvScale(material, scale);
                if (MaterialApplier.GetDiffuseTexture(material) == null && !_packedUv.ContainsKey(mesh.MaterialIndex)) scale = normal;
                if (scale != 0 && normal != scale) _normalScales[mesh.MaterialIndex] = normal / scale;
            }
            if (scale == 1) return;
            var uv = mesh.TextureCoordinateChannels[0];
            for (int i = 0; i < uv.Count; i++)
            {
                var p = uv[i];
                uv[i] = new Vector3D(p.X * scale, _format.FlipUVs ? 1 - (1 - p.Y) * scale : p.Y * scale, p.Z);
            }
        }

        private int MaterialIndex(Materials.Material source, InstancedEntity entity)
        {
            Vector3 tint = Vector3.One;
            float opacity = 1;
            if (source?.Shader?.Ubershader == SHADER_LIST.CA_ENVIRONMENT)
            {
                tint = entity.Vectors.Get(ShortGuids.diffuse_colour_scale) / 255f;
                opacity = entity.Floats.Get(ShortGuids.diffuse_opacity_scale);
                if (TintsWithVertexColour(source.Shader))
                    tint *= Vector3.Clamp(entity.Vectors.Get(ShortGuids.vertex_colour_scale), Vector3.Zero, Vector3.One);
                if ((source.Shader.UbershaderFeatureFlags & (1L << (int)CA_ENVIRONMENT.FEATURES.VERTEX_COLOUR)) != 0)
                    opacity *= Clamp(entity.Floats.Get(ShortGuids.vertex_opacity_scale));
            }
            var key = (source, tint, opacity);
            if (_materials.TryGetValue(key, out int index)) return index;
            index = _models.MaterialCount;
            bool alpha = false;
            string diffuse = source == null ? null : DiffuseTexture(source, index, ref opacity, out alpha);
            Material mat = source == null ? new Material() : source.ToAssimpMaterial(index,
                diffuse, Texture(MaterialApplier.GetNormalMapTexture(source)),
                Texture(MaterialApplier.GetSpecularMapTexture(source)), Texture(MaterialApplier.GetDirtMapTexture(source)),
                Texture(MaterialApplier.GetSecondarySpecularMapTexture(source)));
            mat.Name = SafeName(source?.Name) + "_" + index;
            Color4D c = mat.HasColorDiffuse ? mat.ColorDiffuse : new Color4D(1, 1, 1, 1);
            mat.ColorDiffuse = new Color4D(Clamp(c.R * tint.X), Clamp(c.G * tint.Y), Clamp(c.B * tint.Z), Clamp(opacity));
            if (alpha || opacity < 1) mat.Opacity = Clamp(opacity);
            _models.Materials.Add(mat);
            _materials.Add(key, index);
            return index;
        }

        private static float Clamp(float value) => Math.Min(1, Math.Max(0, value));

        private string Texture(Textures.TEX4 texture)
        {
            if (texture == null) return null;
            if (_textures.TryGetValue(texture, out string path)) return path;
            string file = _textures.Count + "_" + SafeName(Path.GetFileNameWithoutExtension(texture.Name)) + (_format.PrefersPng ? ".png" : ".dds");
            string directory = Directory.CreateDirectory(Path.Combine(_folder, "Textures")).FullName;
            string full = Path.Combine(directory, file);
            if (_format.PrefersPng)
            {
                using (var bitmap = texture.ToBitmap())
                    if (bitmap != null) bitmap.Save(full, ImageFormat.Png);
            }
            else
            {
                byte[] bytes = texture.ToDDS();
                if (bytes?.Length > 0) File.WriteAllBytes(full, bytes);
            }
            if (File.Exists(full)) path = _format.PrefersPng ? full : "Textures/" + file;
            else _warnings.Add("Could not decode " + texture.Name);
            _textures.Add(texture, path);
            return path;
        }

        private void AddCollision(HavokPackfile.StaticCompoundShape proxy, string name, Matrix world)
        {
            if (_level.Collision == null) return;
            if (!_proxies.TryGetValue(proxy, out int mesh))
            {
                var shape = _level.Collision.BuildBakeMesh(proxy);
                mesh = shape == null || shape.TriangleCount == 0 ? -1 : CollisionMesh(shape.Positions, shape.Indices);
                _proxies.Add(proxy, mesh);
            }
            if (mesh >= 0) Place(_collision, mesh, name, world);
        }

        private void AddBarrier(InstancedEntity entity, string name, Matrix world)
        {
            if (_barrier < 0)
            {
                var corners = new List<Vector3>();
                for (int i = 0; i < 8; i++)
                    corners.Add(new Vector3((i & 1) * 2 - 1, i & 2, (i & 4) / 2 - 1));
                _barrier = CollisionMesh(corners, new[] { 0,2,1, 1,2,3, 4,5,6, 5,7,6, 0,1,4, 1,5,4,
                    2,6,3, 3,6,7, 0,4,2, 2,4,6, 1,3,5, 3,7,5 });
            }
            var half = entity.Vectors.Has(ShortGuids.half_dimensions) ? entity.Vectors.Get(ShortGuids.half_dimensions) : new Vector3(.5f, 1, .5f);
            Place(_collision, _barrier, name, Matrix.CreateScale(half) * world);
        }

        private int CollisionMesh(IEnumerable<Vector3> vertices, IList<int> indices)
        {
            int index = _collision.MeshCount;
            Mesh mesh = new Mesh("Collision_" + index, PrimitiveType.Triangle) { MaterialIndex = 0 };
            foreach (var p in vertices)
                mesh.Vertices.Add(new Vector3D(p.X * _format.UnitScale, p.Y * _format.UnitScale, -p.Z * _format.UnitScale));
            for (int i = 0; i < indices.Count; i += 3)
            {
                Face face = new Face();
                face.Indices.Add(indices[i]);
                face.Indices.Add(indices[i + 2]);
                face.Indices.Add(indices[i + 1]);
                mesh.Faces.Add(face);
            }
            _collision.Meshes.Add(mesh);
            return index;
        }

        private void AddLight(InstancedEntity entity, string name, Matrix world)
        {
            var type = (LIGHT_TYPE)entity.EnumIndexes.Get(ShortGuids.type);
            var colour = entity.Vectors.Get(ShortGuids.colour) / 255f;
            var light = new JObject
            {
                ["name"] = name, ["type"] = type == LIGHT_TYPE.SPOT ? "spot" : "point",
                ["color"] = new JArray(MathsUtils.sRGBToLinear(Clamp(colour.X)), MathsUtils.sRGBToLinear(Clamp(colour.Y)), MathsUtils.sRGBToLinear(Clamp(colour.Z))),
                ["intensity"] = Instancing.ResolveLightIntensityMultiplier(entity),
                ["range"] = Math.Max(.001f, entity.Floats.Get(ShortGuids.end_attenuation))
            };
            if (type == LIGHT_TYPE.SPOT)
            {
                double outer = Math.Max(.001, Math.Min(Math.PI / 2, entity.Floats.Get(ShortGuids.outer_cone_angle) * Math.PI / 360));
                double inner = Math.Max(0, Math.Min(outer - .0001, entity.Floats.Get(ShortGuids.inner_cone_angle) * Math.PI / 360));
                light["spot"] = new JObject { ["innerConeAngle"] = inner, ["outerConeAngle"] = outer };
            }
            if (type == LIGHT_TYPE.STRIP)
                light["extras"] = new JObject { ["stripLength"] = entity.Floats.Get(ShortGuids.strip_length) };
            Matrix m = ModelIO.ToFileSpace(world);
            _lightNodes.Add(new JObject
            {
                ["name"] = name,
                ["matrix"] = new JArray(m.M11,m.M12,m.M13,m.M14, m.M21,m.M22,m.M23,m.M24, m.M31,m.M32,m.M33,m.M34, m.M41,m.M42,m.M43,m.M44),
                ["extensions"] = new JObject { ["KHR_lights_punctual"] = new JObject { ["light"] = _lights.Count } }
            });
            _lights.Add(light);
        }

        private void WriteLights()
        {
            var doc = new JObject
            {
                ["asset"] = new JObject { ["version"] = "2.0", ["generator"] = "OpenCAGE" },
                ["extensionsUsed"] = new JArray("KHR_lights_punctual"),
                ["extensions"] = new JObject { ["KHR_lights_punctual"] = new JObject { ["lights"] = _lights } },
                ["scene"] = 0, ["nodes"] = _lightNodes,
                ["scenes"] = new JArray(new JObject { ["nodes"] = new JArray(Enumerable.Range(0, _lights.Count)) })
            };
            File.WriteAllText(Path.Combine(_folder, _levelName + " Lights.gltf"), doc.ToString());
        }
    }
}
