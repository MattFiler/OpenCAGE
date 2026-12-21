namespace OpenCAGE.ConfigEditors
{
    partial class CharacterAssetEditor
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
            this.assetSetListFrame = new OpenCAGE.Theming.OCInputFrame();
            this.tertiaryColourListFrame = new OpenCAGE.Theming.OCInputFrame();
            this.secondaryColourListFrame = new OpenCAGE.Theming.OCInputFrame();
            this.primaryColourListFrame = new OpenCAGE.Theming.OCInputFrame();
            this.decalListFrame = new OpenCAGE.Theming.OCInputFrame();
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CharacterAssetEditor));
            this.assetSetList = new OpenCAGE.Theming.OCComboBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.removeSelectedTertiary = new OpenCAGE.Theming.OCButton();
            this.addNewTertiary = new OpenCAGE.Theming.OCButton();
            this.tertiaryColourList = new System.Windows.Forms.ListView();
            this.tertiaryColourImageList = new System.Windows.Forms.ImageList(this.components);
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.removeSelectedSecondary = new OpenCAGE.Theming.OCButton();
            this.secondaryColourList = new System.Windows.Forms.ListView();
            this.secondaryColourImageList = new System.Windows.Forms.ImageList(this.components);
            this.addNewSecondary = new OpenCAGE.Theming.OCButton();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.removeSelectedPrimary = new OpenCAGE.Theming.OCButton();
            this.primaryColourList = new System.Windows.Forms.ListView();
            this.primaryColourImageList = new System.Windows.Forms.ImageList(this.components);
            this.addNewPrimary = new OpenCAGE.Theming.OCButton();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.removeSelectedDecal = new OpenCAGE.Theming.OCButton();
            this.addNewDecal = new OpenCAGE.Theming.OCButton();
            this.decalList = new System.Windows.Forms.ListView();
            this.decalImageList = new System.Windows.Forms.ImageList(this.components);
            this.saveBtn = new OpenCAGE.Theming.OCButton();
            this.groupBox1.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.groupBox5.SuspendLayout();
            this.assetSetListFrame.SuspendLayout();
            this.tertiaryColourListFrame.SuspendLayout();
            this.secondaryColourListFrame.SuspendLayout();
            this.primaryColourListFrame.SuspendLayout();
            this.decalListFrame.SuspendLayout();
            this.SuspendLayout();
            // 
            // assetSetList
            // 
            this.assetSetList.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.assetSetList.FormattingEnabled = true;
            this.assetSetList.Name = "assetSetList";
            this.assetSetList.SelectedIndexChanged += new System.EventHandler(this.assetSetList_SelectedIndexChanged);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.groupBox3);
            this.groupBox1.Controls.Add(this.groupBox2);
            this.groupBox1.Controls.Add(this.groupBox4);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(12, 75);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(232, 413);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Colours";
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.removeSelectedTertiary);
            this.groupBox3.Controls.Add(this.addNewTertiary);
            // tertiaryColourListFrame
            this.tertiaryColourListFrame.Name = "tertiaryColourListFrame";
            this.tertiaryColourListFrame.Location = new System.Drawing.Point(6, 19);
            this.tertiaryColourListFrame.Size = new System.Drawing.Size(206, 73);
            this.tertiaryColourListFrame.TabIndex = 10;
            this.tertiaryColourListFrame.Padding = new System.Windows.Forms.Padding(5);
            this.tertiaryColourList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tertiaryColourList.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.tertiaryColourListFrame.Controls.Add(this.tertiaryColourList);
            this.groupBox3.Controls.Add(this.tertiaryColourListFrame);
            this.groupBox3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox3.Location = new System.Drawing.Point(6, 278);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(219, 125);
            this.groupBox3.TabIndex = 10;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Tertiary";
            // 
            // removeSelectedTertiary
            // 
            this.removeSelectedTertiary.Location = new System.Drawing.Point(112, 96);
            this.removeSelectedTertiary.Name = "removeSelectedTertiary";
            this.removeSelectedTertiary.Size = new System.Drawing.Size(100, 23);
            this.removeSelectedTertiary.TabIndex = 8;
            this.removeSelectedTertiary.Text = "Remove Selected";
            this.removeSelectedTertiary.UseVisualStyleBackColor = true;
            this.removeSelectedTertiary.Click += new System.EventHandler(this.removeSelectedTertiary_Click);
            // 
            // addNewTertiary
            // 
            this.addNewTertiary.Location = new System.Drawing.Point(6, 96);
            this.addNewTertiary.Name = "addNewTertiary";
            this.addNewTertiary.Size = new System.Drawing.Size(100, 23);
            this.addNewTertiary.TabIndex = 8;
            this.addNewTertiary.Text = "Add New";
            this.addNewTertiary.UseVisualStyleBackColor = true;
            this.addNewTertiary.Click += new System.EventHandler(this.addNewTertiary_Click);
            // 
            // tertiaryColourList
            // 
            this.tertiaryColourList.HideSelection = false;
            this.tertiaryColourList.LargeImageList = this.tertiaryColourImageList;
            this.tertiaryColourList.Name = "tertiaryColourList";
            this.tertiaryColourList.UseCompatibleStateImageBehavior = false;
            // 
            // tertiaryColourImageList
            // 
            this.tertiaryColourImageList.ColorDepth = System.Windows.Forms.ColorDepth.Depth32Bit;
            this.tertiaryColourImageList.ImageSize = new System.Drawing.Size(24, 24);
            this.tertiaryColourImageList.TransparentColor = System.Drawing.Color.Transparent;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.removeSelectedSecondary);
            // secondaryColourListFrame
            this.secondaryColourListFrame.Name = "secondaryColourListFrame";
            this.secondaryColourListFrame.Location = new System.Drawing.Point(6, 19);
            this.secondaryColourListFrame.Size = new System.Drawing.Size(205, 73);
            this.secondaryColourListFrame.TabIndex = 9;
            this.secondaryColourListFrame.Padding = new System.Windows.Forms.Padding(5);
            this.secondaryColourList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.secondaryColourList.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.secondaryColourListFrame.Controls.Add(this.secondaryColourList);
            this.groupBox2.Controls.Add(this.secondaryColourListFrame);
            this.groupBox2.Controls.Add(this.addNewSecondary);
            this.groupBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.Location = new System.Drawing.Point(6, 147);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(219, 125);
            this.groupBox2.TabIndex = 9;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Secondary";
            // 
            // removeSelectedSecondary
            // 
            this.removeSelectedSecondary.Location = new System.Drawing.Point(112, 96);
            this.removeSelectedSecondary.Name = "removeSelectedSecondary";
            this.removeSelectedSecondary.Size = new System.Drawing.Size(100, 23);
            this.removeSelectedSecondary.TabIndex = 11;
            this.removeSelectedSecondary.Text = "Remove Selected";
            this.removeSelectedSecondary.UseVisualStyleBackColor = true;
            this.removeSelectedSecondary.Click += new System.EventHandler(this.removeSelectedSecondary_Click);
            // 
            // secondaryColourList
            // 
            this.secondaryColourList.HideSelection = false;
            this.secondaryColourList.LargeImageList = this.secondaryColourImageList;
            this.secondaryColourList.Name = "secondaryColourList";
            this.secondaryColourList.UseCompatibleStateImageBehavior = false;
            // 
            // secondaryColourImageList
            // 
            this.secondaryColourImageList.ColorDepth = System.Windows.Forms.ColorDepth.Depth32Bit;
            this.secondaryColourImageList.ImageSize = new System.Drawing.Size(24, 24);
            this.secondaryColourImageList.TransparentColor = System.Drawing.Color.Transparent;
            // 
            // addNewSecondary
            // 
            this.addNewSecondary.Location = new System.Drawing.Point(6, 96);
            this.addNewSecondary.Name = "addNewSecondary";
            this.addNewSecondary.Size = new System.Drawing.Size(100, 23);
            this.addNewSecondary.TabIndex = 12;
            this.addNewSecondary.Text = "Add New";
            this.addNewSecondary.UseVisualStyleBackColor = true;
            this.addNewSecondary.Click += new System.EventHandler(this.addNewSecondary_Click);
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.removeSelectedPrimary);
            // primaryColourListFrame
            this.primaryColourListFrame.Name = "primaryColourListFrame";
            this.primaryColourListFrame.Location = new System.Drawing.Point(6, 19);
            this.primaryColourListFrame.Size = new System.Drawing.Size(204, 73);
            this.primaryColourListFrame.TabIndex = 8;
            this.primaryColourListFrame.Padding = new System.Windows.Forms.Padding(5);
            this.primaryColourList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.primaryColourList.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.primaryColourListFrame.Controls.Add(this.primaryColourList);
            this.groupBox4.Controls.Add(this.primaryColourListFrame);
            this.groupBox4.Controls.Add(this.addNewPrimary);
            this.groupBox4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox4.Location = new System.Drawing.Point(7, 16);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(219, 125);
            this.groupBox4.TabIndex = 3;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "Primary";
            // 
            // removeSelectedPrimary
            // 
            this.removeSelectedPrimary.Location = new System.Drawing.Point(111, 96);
            this.removeSelectedPrimary.Name = "removeSelectedPrimary";
            this.removeSelectedPrimary.Size = new System.Drawing.Size(100, 23);
            this.removeSelectedPrimary.TabIndex = 11;
            this.removeSelectedPrimary.Text = "Remove Selected";
            this.removeSelectedPrimary.UseVisualStyleBackColor = true;
            this.removeSelectedPrimary.Click += new System.EventHandler(this.removeSelectedPrimary_Click);
            // 
            // primaryColourList
            // 
            this.primaryColourList.HideSelection = false;
            this.primaryColourList.LargeImageList = this.primaryColourImageList;
            this.primaryColourList.Name = "primaryColourList";
            this.primaryColourList.UseCompatibleStateImageBehavior = false;
            // 
            // primaryColourImageList
            // 
            this.primaryColourImageList.ColorDepth = System.Windows.Forms.ColorDepth.Depth32Bit;
            this.primaryColourImageList.ImageSize = new System.Drawing.Size(24, 24);
            this.primaryColourImageList.TransparentColor = System.Drawing.Color.Transparent;
            // 
            // addNewPrimary
            // 
            this.addNewPrimary.Location = new System.Drawing.Point(5, 96);
            this.addNewPrimary.Name = "addNewPrimary";
            this.addNewPrimary.Size = new System.Drawing.Size(100, 23);
            this.addNewPrimary.TabIndex = 12;
            this.addNewPrimary.Text = "Add New";
            this.addNewPrimary.UseVisualStyleBackColor = true;
            this.addNewPrimary.Click += new System.EventHandler(this.addNewPrimary_Click);
            // 
            // groupBox5
            // 
            this.groupBox5.Controls.Add(this.removeSelectedDecal);
            this.groupBox5.Controls.Add(this.addNewDecal);
            // decalListFrame
            this.decalListFrame.Name = "decalListFrame";
            this.decalListFrame.Location = new System.Drawing.Point(6, 19);
            this.decalListFrame.Size = new System.Drawing.Size(395, 351);
            this.decalListFrame.TabIndex = 0;
            this.decalListFrame.Padding = new System.Windows.Forms.Padding(5);
            this.decalList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.decalList.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.decalListFrame.Controls.Add(this.decalList);
            this.groupBox5.Controls.Add(this.decalListFrame);
            this.groupBox5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox5.Location = new System.Drawing.Point(250, 75);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Size = new System.Drawing.Size(407, 413);
            this.groupBox5.TabIndex = 4;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "Decals";
            // 
            // removeSelectedDecal
            // 
            this.removeSelectedDecal.Location = new System.Drawing.Point(123, 379);
            this.removeSelectedDecal.Name = "removeSelectedDecal";
            this.removeSelectedDecal.Size = new System.Drawing.Size(111, 23);
            this.removeSelectedDecal.TabIndex = 7;
            this.removeSelectedDecal.Text = "Remove Selected";
            this.removeSelectedDecal.UseVisualStyleBackColor = true;
            this.removeSelectedDecal.Click += new System.EventHandler(this.removeSelectedDecal_Click);
            // 
            // addNewDecal
            // 
            this.addNewDecal.Location = new System.Drawing.Point(6, 379);
            this.addNewDecal.Name = "addNewDecal";
            this.addNewDecal.Size = new System.Drawing.Size(111, 23);
            this.addNewDecal.TabIndex = 6;
            this.addNewDecal.Text = "Add New";
            this.addNewDecal.UseVisualStyleBackColor = true;
            this.addNewDecal.Click += new System.EventHandler(this.addNewDecal_Click);
            // 
            // decalList
            // 
            this.decalList.HideSelection = false;
            this.decalList.LargeImageList = this.decalImageList;
            this.decalList.Name = "decalList";
            this.decalList.UseCompatibleStateImageBehavior = false;
            // 
            // decalImageList
            // 
            this.decalImageList.ColorDepth = System.Windows.Forms.ColorDepth.Depth32Bit;
            this.decalImageList.ImageSize = new System.Drawing.Size(64, 64);
            this.decalImageList.TransparentColor = System.Drawing.Color.Transparent;
            // 
            // saveBtn
            // 
            this.saveBtn.Location = new System.Drawing.Point(521, 494);
            this.saveBtn.Name = "saveBtn";
            this.saveBtn.Size = new System.Drawing.Size(136, 33);
            this.saveBtn.TabIndex = 5;
            this.saveBtn.Text = "Save";
            this.saveBtn.UseVisualStyleBackColor = true;
            this.saveBtn.Click += new System.EventHandler(this.saveBtn_Click);
            // 
            // CharacterAssetEditor
            // 
            // 
            // _titleBar
            // 
            this._titleBar.Dock = System.Windows.Forms.DockStyle.Top;
            this._titleBar.Name = "_titleBar";
            this._titleBar.Size = new System.Drawing.Size(669, 36);
            this._titleBar.TabStop = false;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(669, 537);
            this.Controls.Add(this.saveBtn);
            this.Controls.Add(this.groupBox5);
            this.Controls.Add(this.groupBox1);
            // assetSetListFrame
            this.assetSetListFrame.Name = "assetSetListFrame";
            this.assetSetListFrame.Location = new System.Drawing.Point(12, 46);
            this.assetSetListFrame.Size = new System.Drawing.Size(645, 25);
            this.assetSetListFrame.TabIndex = 0;
            this.assetSetList.Size = new System.Drawing.Size(645, 21);
            this.assetSetListFrame.Controls.Add(this.assetSetList);
            this.Controls.Add(this.assetSetListFrame);
            this.Controls.Add(this._titleBar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = global::OpenCAGE.SharedFormIcon.Icon;
            this.MaximizeBox = false;
            this.Name = "CharacterAssetEditor";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Edit Character Asset Sets";
            this.groupBox1.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.groupBox4.ResumeLayout(false);
            this.groupBox5.ResumeLayout(false);
            this.assetSetListFrame.ResumeLayout(false);
            this.assetSetListFrame.PerformLayout();
            this.tertiaryColourListFrame.ResumeLayout(false);
            this.tertiaryColourListFrame.PerformLayout();
            this.secondaryColourListFrame.ResumeLayout(false);
            this.secondaryColourListFrame.PerformLayout();
            this.primaryColourListFrame.ResumeLayout(false);
            this.primaryColourListFrame.PerformLayout();
            this.decalListFrame.ResumeLayout(false);
            this.decalListFrame.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private OpenCAGE.Theming.OCTitleBar _titleBar;
        private OpenCAGE.Theming.OCInputFrame assetSetListFrame;
        private OpenCAGE.Theming.OCInputFrame tertiaryColourListFrame;
        private OpenCAGE.Theming.OCInputFrame secondaryColourListFrame;
        private OpenCAGE.Theming.OCInputFrame primaryColourListFrame;
        private OpenCAGE.Theming.OCInputFrame decalListFrame;

        private OpenCAGE.Theming.OCComboBox assetSetList;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.GroupBox groupBox5;
        private OpenCAGE.Theming.OCButton saveBtn;
        private System.Windows.Forms.ListView decalList;
        private OpenCAGE.Theming.OCButton removeSelectedDecal;
        private OpenCAGE.Theming.OCButton addNewDecal;
        private System.Windows.Forms.ImageList decalImageList;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.ListView primaryColourList;
        private System.Windows.Forms.ImageList primaryColourImageList;
        private System.Windows.Forms.ListView tertiaryColourList;
        private System.Windows.Forms.ImageList tertiaryColourImageList;
        private System.Windows.Forms.ListView secondaryColourList;
        private System.Windows.Forms.ImageList secondaryColourImageList;
        private OpenCAGE.Theming.OCButton removeSelectedPrimary;
        private OpenCAGE.Theming.OCButton addNewPrimary;
        private OpenCAGE.Theming.OCButton removeSelectedTertiary;
        private OpenCAGE.Theming.OCButton addNewTertiary;
        private OpenCAGE.Theming.OCButton removeSelectedSecondary;
        private OpenCAGE.Theming.OCButton addNewSecondary;
    }
}
