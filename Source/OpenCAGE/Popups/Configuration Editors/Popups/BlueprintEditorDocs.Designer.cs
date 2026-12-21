namespace OpenCAGE.ConfigEditors
{
    partial class BlueprintEditorDocs
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this._titleBar = new OpenCAGE.Theming.OCTitleBar();
            this.listBox1Frame = new OpenCAGE.Theming.OCInputFrame();
            this.listBox2Frame = new OpenCAGE.Theming.OCInputFrame();
            this.listBox3Frame = new OpenCAGE.Theming.OCInputFrame();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(BlueprintEditorDocs));
            this.listBox1 = new OpenCAGE.Theming.OCListBox();
            this.listBox2 = new OpenCAGE.Theming.OCListBox();
            this.listBox3 = new OpenCAGE.Theming.OCListBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.listBox1Frame.SuspendLayout();
            this.listBox2Frame.SuspendLayout();
            this.listBox3Frame.SuspendLayout();
            this.SuspendLayout();
            // 
            // listBox1
            // 
            this.listBox1.FormattingEnabled = true;
            this.listBox1.Items.AddRange(new object[] {
            "gasoline",
            "high_voltage_battery",
            "explosive",
            "pipe",
            "sharp_blade",
            "gel",
            "adhesive",
            "scrap",
            "",
            "pipe_bomb",
            "molotov_cocktail",
            "emp_mine",
            "smoke_bomb",
            "flashbang",
            "noisemaker",
            "wide_area_chem_light",
            "explosive_mine",
            "incendiary_mine",
            "chem_light",
            "small_medikit"});
            this.listBox1.Name = "listBox1";
            this.listBox1.SelectionMode = System.Windows.Forms.SelectionMode.None;
            // 
            // listBox2
            // 
            this.listBox2.FormattingEnabled = true;
            this.listBox2.Items.AddRange(new object[] {
            "Ethanol",
            "Charge Pack",
            "Blasting Cap",
            "Sensor",
            "SCJ Injector",
            "Compound B",
            "Bonding Agent",
            "Scrap",
            "",
            "Pipe Bomb",
            "Molotov",
            "EMP Mine",
            "Smoke Bomb",
            "Flashbang",
            "Noisemaker",
            "Wide Area Chem Light",
            "Explosive Mine",
            "Incendiary Mine",
            "Chem Light",
            "Medikit"});
            this.listBox2.Name = "listBox2";
            this.listBox2.SelectionMode = System.Windows.Forms.SelectionMode.None;
            // 
            // listBox3
            // 
            this.listBox3.FormattingEnabled = true;
            this.listBox3.Items.AddRange(new object[] {
            "Rare Component",
            "Rare Component",
            "Rare Component",
            "Common Component",
            "Common Component",
            "Common Component",
            "Common Component",
            "Generic Resource",
            "",
            "Craftable Item",
            "Craftable Item",
            "Craftable Item",
            "Craftable Item",
            "Craftable Item",
            "Craftable Item",
            "Unknown Item",
            "Unknown Item",
            "Unknown Item",
            "Unknown Item",
            "Craftable Item"});
            this.listBox3.Name = "listBox3";
            this.listBox3.SelectionMode = System.Windows.Forms.SelectionMode.None;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 45);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(81, 13);
            this.label1.TabIndex = 333;
            this.label1.Text = "Item Codename";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(160, 45);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(101, 13);
            this.label2.TabIndex = 334;
            this.label2.Text = "Item In-Game Name";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(308, 45);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(83, 13);
            this.label3.TabIndex = 335;
            this.label3.Text = "Item Description";
            // 
            // BlueprintEditorDocs
            // 
            // 
            // _titleBar
            // 
            this._titleBar.Dock = System.Windows.Forms.DockStyle.Top;
            this._titleBar.Name = "_titleBar";
            this._titleBar.Size = new System.Drawing.Size(466, 36);
            this._titleBar.TabStop = false;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(466, 339);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            // listBox3Frame
            this.listBox3Frame.Name = "listBox3Frame";
            this.listBox3Frame.Location = new System.Drawing.Point(311, 61);
            this.listBox3Frame.Size = new System.Drawing.Size(142, 264);
            this.listBox3Frame.TabIndex = 332;
            this.listBox3Frame.Padding = new System.Windows.Forms.Padding(5);
            this.listBox3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listBox3.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.listBox3Frame.Controls.Add(this.listBox3);
            this.Controls.Add(this.listBox3Frame);
            // listBox2Frame
            this.listBox2Frame.Name = "listBox2Frame";
            this.listBox2Frame.Location = new System.Drawing.Point(163, 61);
            this.listBox2Frame.Size = new System.Drawing.Size(142, 264);
            this.listBox2Frame.TabIndex = 331;
            this.listBox2Frame.Padding = new System.Windows.Forms.Padding(5);
            this.listBox2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listBox2.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.listBox2Frame.Controls.Add(this.listBox2);
            this.Controls.Add(this.listBox2Frame);
            // listBox1Frame
            this.listBox1Frame.Name = "listBox1Frame";
            this.listBox1Frame.Location = new System.Drawing.Point(15, 61);
            this.listBox1Frame.Size = new System.Drawing.Size(142, 264);
            this.listBox1Frame.TabIndex = 330;
            this.listBox1Frame.Padding = new System.Windows.Forms.Padding(5);
            this.listBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listBox1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.listBox1Frame.Controls.Add(this.listBox1);
            this.Controls.Add(this.listBox1Frame);
            this.Controls.Add(this._titleBar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = global::OpenCAGE.SharedFormIcon.Icon;
            this.MaximizeBox = false;
            this.Name = "BlueprintEditorDocs";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Item Info";
            this.listBox1Frame.ResumeLayout(false);
            this.listBox1Frame.PerformLayout();
            this.listBox2Frame.ResumeLayout(false);
            this.listBox2Frame.PerformLayout();
            this.listBox3Frame.ResumeLayout(false);
            this.listBox3Frame.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private OpenCAGE.Theming.OCTitleBar _titleBar;
        private OpenCAGE.Theming.OCInputFrame listBox1Frame;
        private OpenCAGE.Theming.OCInputFrame listBox2Frame;
        private OpenCAGE.Theming.OCInputFrame listBox3Frame;
        private OpenCAGE.Theming.OCListBox listBox1;
        private OpenCAGE.Theming.OCListBox listBox2;
        private OpenCAGE.Theming.OCListBox listBox3;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
    }
}
