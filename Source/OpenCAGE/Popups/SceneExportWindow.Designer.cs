namespace OpenCAGE.Popups
{
    partial class SceneExportWindow
    {
        private OpenCAGE.Theming.OCTitleBar _titleBar;
        private System.Windows.Forms.Label _info;
        private System.Windows.Forms.Label _label;
        private OpenCAGE.Theming.OCComboBox _format;
        private OpenCAGE.Theming.OCCheckBox _lights;
        private OpenCAGE.Theming.OCCheckBox _collision;
        private OpenCAGE.Theming.OCCheckBox _occluders;
        private OpenCAGE.Theming.OCCheckBox _volumetrics;
        private OpenCAGE.Theming.OCCheckBox _decals;
        private System.Windows.Forms.Label _status;
        private OpenCAGE.Theming.OCButton _cancel;
        private OpenCAGE.Theming.OCButton _export;

        private void InitializeComponent()
        {
            this._titleBar = new OpenCAGE.Theming.OCTitleBar();
            this._info = new System.Windows.Forms.Label();
            this._label = new System.Windows.Forms.Label();
            this._format = new OpenCAGE.Theming.OCComboBox();
            this._lights = new OpenCAGE.Theming.OCCheckBox();
            this._collision = new OpenCAGE.Theming.OCCheckBox();
            this._occluders = new OpenCAGE.Theming.OCCheckBox();
            this._volumetrics = new OpenCAGE.Theming.OCCheckBox();
            this._decals = new OpenCAGE.Theming.OCCheckBox();
            this._status = new System.Windows.Forms.Label();
            this._cancel = new OpenCAGE.Theming.OCButton();
            this._export = new OpenCAGE.Theming.OCButton();
            this.SuspendLayout();
            // _titleBar
            this._titleBar.Name = "_titleBar";
            this._titleBar.Location = new System.Drawing.Point(0, 0);
            this._titleBar.Size = new System.Drawing.Size(450, 36);
            this._titleBar.TabIndex = 0;
            // _info
            this._info.Name = "_info";
            this._info.Location = new System.Drawing.Point(18, 51);
            this._info.Size = new System.Drawing.Size(412, 37);
            this._info.TabIndex = 1;
            this._info.Text = "Export the whole level with its placed models, materials and textures. Each export creates a new level folder.";
            // _label
            this._label.Name = "_label";
            this._label.Location = new System.Drawing.Point(18, 99);
            this._label.Size = new System.Drawing.Size(102, 22);
            this._label.TabIndex = 2;
            this._label.Text = "Mesh format";
            // _format
            this._format.Name = "_format";
            this._format.Location = new System.Drawing.Point(123, 95);
            this._format.Size = new System.Drawing.Size(305, 28);
            this._format.TabIndex = 3;
            // _lights
            this._lights.Name = "_lights";
            this._lights.Location = new System.Drawing.Point(18, 140);
            this._lights.Size = new System.Drawing.Size(410, 24);
            this._lights.TabIndex = 4;
            this._lights.Text = "Lights (separate glTF file)";
            this._lights.Checked = true;
            // _collision
            this._collision.Name = "_collision";
            this._collision.Location = new System.Drawing.Point(18, 169);
            this._collision.Size = new System.Drawing.Size(410, 24);
            this._collision.TabIndex = 5;
            this._collision.Text = "Collision meshes and static barriers";
            this._collision.Checked = true;
            // _occluders
            this._occluders.Name = "_occluders";
            this._occluders.Location = new System.Drawing.Point(18, 198);
            this._occluders.Size = new System.Drawing.Size(410, 24);
            this._occluders.TabIndex = 6;
            this._occluders.Text = "Occlusion meshes";
            this._occluders.Checked = true;
            // _volumetrics
            this._volumetrics.Name = "_volumetrics";
            this._volumetrics.Location = new System.Drawing.Point(18, 227);
            this._volumetrics.Size = new System.Drawing.Size(410, 24);
            this._volumetrics.TabIndex = 7;
            this._volumetrics.Text = "Volumetric light meshes";
            // _decals
            this._decals.Name = "_decals";
            this._decals.Location = new System.Drawing.Point(18, 256);
            this._decals.Size = new System.Drawing.Size(410, 24);
            this._decals.TabIndex = 8;
            this._decals.Text = "Decal projection cubes";
            // _status
            this._status.Name = "_status";
            this._status.Location = new System.Drawing.Point(18, 293);
            this._status.Size = new System.Drawing.Size(412, 39);
            this._status.TabIndex = 9;
            this._status.Text = "Collision and occlusion meshes are saved separately in the selected format.";
            // _cancel
            this._cancel.Name = "_cancel";
            this._cancel.Location = new System.Drawing.Point(182, 343);
            this._cancel.Size = new System.Drawing.Size(88, 30);
            this._cancel.TabIndex = 10;
            this._cancel.Text = "Cancel";
            // _export
            this._export.Name = "_export";
            this._export.Location = new System.Drawing.Point(279, 343);
            this._export.Size = new System.Drawing.Size(150, 30);
            this._export.TabIndex = 11;
            this._export.Text = "Choose Folder...";
            this._titleBar.Dock = System.Windows.Forms.DockStyle.Top;
            this._titleBar.TabStop = false;
            this._cancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this._export.Click += new System.EventHandler(this.Export_Click);
            this.AcceptButton = this._export;
            this.CancelButton = this._cancel;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ClientSize = new System.Drawing.Size(450, 390);
            this.Controls.Add(this._titleBar);
            this.Controls.Add(this._info);
            this.Controls.Add(this._label);
            this.Controls.Add(this._format);
            this.Controls.Add(this._lights);
            this.Controls.Add(this._collision);
            this.Controls.Add(this._occluders);
            this.Controls.Add(this._volumetrics);
            this.Controls.Add(this._decals);
            this.Controls.Add(this._status);
            this.Controls.Add(this._cancel);
            this.Controls.Add(this._export);
            this.Name = "SceneExportWindow";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Export Scene";
            this.ResumeLayout(false);
        }
    }
}
