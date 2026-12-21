namespace OpenCAGE
{
    partial class CreateLevel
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
            this.levelNameFrame = new OpenCAGE.Theming.OCInputFrame();
            this.importSummaryFrame = new OpenCAGE.Theming.OCInputFrame();
            this.roomWidthFrame = new OpenCAGE.Theming.OCInputFrame();
            this.roomLengthFrame = new OpenCAGE.Theming.OCInputFrame();
            this.roomHeightFrame = new OpenCAGE.Theming.OCInputFrame();
            this.components = new System.ComponentModel.Container();
            this.createLevel = new OpenCAGE.Theming.OCButton();
            this.levelName = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.importSummary = new OpenCAGE.Theming.OCListBox();
            this.chooseImports = new OpenCAGE.Theming.OCButton();
            this.clearImports = new OpenCAGE.Theming.OCButton();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.testRoom = new OpenCAGE.Theming.OCCheckBox();
            this.roomLights = new OpenCAGE.Theming.OCCheckBox();
            this.roomSizeLabel = new System.Windows.Forms.Label();
            this.roomWidth = new System.Windows.Forms.NumericUpDown();
            this.roomTimes1 = new System.Windows.Forms.Label();
            this.roomLength = new System.Windows.Forms.NumericUpDown();
            this.roomTimes2 = new System.Windows.Forms.Label();
            this.roomHeight = new System.Windows.Forms.NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)(this.roomWidth)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.roomLength)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.roomHeight)).BeginInit();
            this.levelNameFrame.SuspendLayout();
            this.importSummaryFrame.SuspendLayout();
            this.roomWidthFrame.SuspendLayout();
            this.roomLengthFrame.SuspendLayout();
            this.roomHeightFrame.SuspendLayout();
            this.SuspendLayout();
            //
            // createLevel
            //
            this.createLevel.Location = new System.Drawing.Point(324, 268);
            this.createLevel.Name = "createLevel";
            this.createLevel.Size = new System.Drawing.Size(113, 42);
            this.createLevel.TabIndex = 5;
            this.createLevel.Text = "Create Level";
            this.toolTip1.SetToolTip(this.createLevel, "Create the level, import any chosen composites, and open it in the editor.");
            this.createLevel.UseVisualStyleBackColor = true;
            this.createLevel.Click += new System.EventHandler(this.createLevel_Click);
            //
            // levelName
            //
            this.levelName.Name = "levelName";
            this.toolTip1.SetToolTip(this.levelName, "Letters, digits and underscores. The level is created at DATA\\ENV\\<name>, starting from the s" +
        "hared data every level carries.");
            //
            // label1
            //
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 49);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(64, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Level name:";
            //
            // label3
            //
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(12, 94);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(180, 13);
            this.label3.TabIndex = 2;
            this.label3.Text = "Composites to import (optional):";
            //
            // importSummary
            //
            this.importSummary.FormattingEnabled = true;
            this.importSummary.IntegralHeight = false;
            this.importSummary.Name = "importSummary";
            this.importSummary.SelectionMode = System.Windows.Forms.SelectionMode.None;
            this.toolTip1.SetToolTip(this.importSummary, "Composites (and the models, materials, textures, collision and physics they use) that will be por" +
        "ted into the new level. Nothing is placed in the world - the content is there to build with. GLOB" +
        "AL, PAUSEMENU and the required assets always come along.");
            //
            // chooseImports
            //
            this.chooseImports.Location = new System.Drawing.Point(15, 236);
            this.chooseImports.Name = "chooseImports";
            this.chooseImports.Size = new System.Drawing.Size(120, 23);
            this.chooseImports.TabIndex = 4;
            this.chooseImports.Text = "Choose...";
            this.toolTip1.SetToolTip(this.chooseImports, "Browse every level and tick the composites to bring into the new level.");
            this.chooseImports.UseVisualStyleBackColor = true;
            this.chooseImports.Click += new System.EventHandler(this.chooseImports_Click);
            //
            // clearImports
            //
            this.clearImports.Location = new System.Drawing.Point(141, 236);
            this.clearImports.Name = "clearImports";
            this.clearImports.Size = new System.Drawing.Size(80, 23);
            this.clearImports.TabIndex = 6;
            this.clearImports.Text = "Clear";
            this.clearImports.UseVisualStyleBackColor = true;
            this.clearImports.Click += new System.EventHandler(this.clearImports_Click);
            //
            // testRoom
            //
            this.testRoom.AutoSize = true;
            this.testRoom.Location = new System.Drawing.Point(15, 270);
            this.testRoom.Name = "testRoom";
            this.testRoom.Size = new System.Drawing.Size(148, 17);
            this.testRoom.TabIndex = 7;
            this.testRoom.Text = "Make playable test room";
            this.toolTip1.SetToolTip(this.testRoom, "Start the level as a room you can walk around in: the player (DisplayModel:RIPLEY_FP from FRONTEND) and the " +
        "spawn logic (SpawnPositionSelect from SCI_HUB) are added to the imports, then a room of editable brushes, " +
        "ceiling lights and a player start in its centre are built, and the level is saved and built ready to play.");
            this.testRoom.UseVisualStyleBackColor = true;
            this.testRoom.CheckedChanged += new System.EventHandler(this.testRoom_CheckedChanged);
            //
            // roomLights
            //
            this.roomLights.AutoSize = true;
            this.roomLights.Checked = true;
            this.roomLights.CheckState = System.Windows.Forms.CheckState.Checked;
            this.roomLights.Enabled = false;
            this.roomLights.Location = new System.Drawing.Point(180, 270);
            this.roomLights.Name = "roomLights";
            this.roomLights.Size = new System.Drawing.Size(88, 17);
            this.roomLights.TabIndex = 8;
            this.roomLights.Text = "Ceiling lights";
            this.toolTip1.SetToolTip(this.roomLights, "Light the room: a grid of lights just under the ceiling, about 8 m apart.");
            this.roomLights.UseVisualStyleBackColor = true;
            //
            // roomSizeLabel
            //
            this.roomSizeLabel.AutoSize = true;
            this.roomSizeLabel.Enabled = false;
            this.roomSizeLabel.Location = new System.Drawing.Point(30, 296);
            this.roomSizeLabel.Name = "roomSizeLabel";
            this.roomSizeLabel.Size = new System.Drawing.Size(77, 13);
            this.roomSizeLabel.TabIndex = 9;
            this.roomSizeLabel.Text = "Room size (m):";
            //
            // roomWidth
            //
            this.roomWidth.DecimalPlaces = 1;
            this.roomWidth.Enabled = false;
            this.roomWidth.Maximum = new decimal(new int[] { 128, 0, 0, 0 });
            this.roomWidth.Minimum = new decimal(new int[] { 2, 0, 0, 0 });
            this.roomWidth.Name = "roomWidth";
            this.toolTip1.SetToolTip(this.roomWidth, "Width inside the walls (X), in metres.");
            this.roomWidth.Value = new decimal(new int[] { 16, 0, 0, 0 });
            //
            // roomTimes1
            //
            this.roomTimes1.AutoSize = true;
            this.roomTimes1.Enabled = false;
            this.roomTimes1.Location = new System.Drawing.Point(162, 296);
            this.roomTimes1.Name = "roomTimes1";
            this.roomTimes1.Size = new System.Drawing.Size(12, 13);
            this.roomTimes1.TabIndex = 11;
            this.roomTimes1.Text = "x";
            //
            // roomLength
            //
            this.roomLength.DecimalPlaces = 1;
            this.roomLength.Enabled = false;
            this.roomLength.Maximum = new decimal(new int[] { 128, 0, 0, 0 });
            this.roomLength.Minimum = new decimal(new int[] { 2, 0, 0, 0 });
            this.roomLength.Name = "roomLength";
            this.toolTip1.SetToolTip(this.roomLength, "Length inside the walls (Z), in metres. The player starts in the middle facing the +Z wall.");
            this.roomLength.Value = new decimal(new int[] { 16, 0, 0, 0 });
            //
            // roomTimes2
            //
            this.roomTimes2.AutoSize = true;
            this.roomTimes2.Enabled = false;
            this.roomTimes2.Location = new System.Drawing.Point(228, 296);
            this.roomTimes2.Name = "roomTimes2";
            this.roomTimes2.Size = new System.Drawing.Size(12, 13);
            this.roomTimes2.TabIndex = 13;
            this.roomTimes2.Text = "x";
            //
            // roomHeight
            //
            this.roomHeight.DecimalPlaces = 1;
            this.roomHeight.Enabled = false;
            this.roomHeight.Maximum = new decimal(new int[] { 32, 0, 0, 0 });
            this.roomHeight.Minimum = new decimal(new int[] { 25, 0, 0, 65536 });
            this.roomHeight.Name = "roomHeight";
            this.toolTip1.SetToolTip(this.roomHeight, "Floor to ceiling, in metres.");
            this.roomHeight.Value = new decimal(new int[] { 5, 0, 0, 0 });
            //
            // CreateLevel
            //
            // 
            // _titleBar
            // 
            this._titleBar.Dock = System.Windows.Forms.DockStyle.Top;
            this._titleBar.Name = "_titleBar";
            this._titleBar.Size = new System.Drawing.Size(449, 36);
            this._titleBar.TabStop = false;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(449, 322);
            // roomHeightFrame
            this.roomHeightFrame.Name = "roomHeightFrame";
            this.roomHeightFrame.Location = new System.Drawing.Point(242, 291);
            this.roomHeightFrame.Size = new System.Drawing.Size(50, 24);
            this.roomHeightFrame.TabIndex = 14;
            this.roomHeight.Size = new System.Drawing.Size(50, 20);
            this.roomHeight.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.roomHeightFrame.Controls.Add(this.roomHeight);
            this.Controls.Add(this.roomHeightFrame);
            this.Controls.Add(this.roomTimes2);
            // roomLengthFrame
            this.roomLengthFrame.Name = "roomLengthFrame";
            this.roomLengthFrame.Location = new System.Drawing.Point(176, 291);
            this.roomLengthFrame.Size = new System.Drawing.Size(50, 24);
            this.roomLengthFrame.TabIndex = 12;
            this.roomLength.Size = new System.Drawing.Size(50, 20);
            this.roomLength.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.roomLengthFrame.Controls.Add(this.roomLength);
            this.Controls.Add(this.roomLengthFrame);
            this.Controls.Add(this.roomTimes1);
            // roomWidthFrame
            this.roomWidthFrame.Name = "roomWidthFrame";
            this.roomWidthFrame.Location = new System.Drawing.Point(110, 291);
            this.roomWidthFrame.Size = new System.Drawing.Size(50, 24);
            this.roomWidthFrame.TabIndex = 10;
            this.roomWidth.Size = new System.Drawing.Size(50, 20);
            this.roomWidth.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.roomWidthFrame.Controls.Add(this.roomWidth);
            this.Controls.Add(this.roomWidthFrame);
            this.Controls.Add(this.roomSizeLabel);
            this.Controls.Add(this.roomLights);
            this.Controls.Add(this.testRoom);
            this.Controls.Add(this.clearImports);
            this.Controls.Add(this.chooseImports);
            // importSummaryFrame
            this.importSummaryFrame.Name = "importSummaryFrame";
            this.importSummaryFrame.Location = new System.Drawing.Point(15, 110);
            this.importSummaryFrame.Size = new System.Drawing.Size(422, 120);
            this.importSummaryFrame.TabIndex = 3;
            this.importSummaryFrame.Padding = new System.Windows.Forms.Padding(5);
            this.importSummary.Dock = System.Windows.Forms.DockStyle.Fill;
            this.importSummary.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.importSummaryFrame.Controls.Add(this.importSummary);
            this.Controls.Add(this.importSummaryFrame);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label1);
            // levelNameFrame
            this.levelNameFrame.Name = "levelNameFrame";
            this.levelNameFrame.Location = new System.Drawing.Point(15, 63);
            this.levelNameFrame.Size = new System.Drawing.Size(422, 24);
            this.levelNameFrame.TabIndex = 1;
            this.levelName.Size = new System.Drawing.Size(422, 20);
            this.levelName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.levelNameFrame.Controls.Add(this.levelName);
            this.Controls.Add(this.levelNameFrame);
            this.Controls.Add(this.createLevel);
            this.Controls.Add(this._titleBar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = global::OpenCAGE.SharedFormIcon.Icon;
            this.MaximizeBox = false;
            this.Name = "CreateLevel";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Create Level";
            ((System.ComponentModel.ISupportInitialize)(this.roomWidth)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.roomLength)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.roomHeight)).EndInit();
            this.levelNameFrame.ResumeLayout(false);
            this.levelNameFrame.PerformLayout();
            this.importSummaryFrame.ResumeLayout(false);
            this.importSummaryFrame.PerformLayout();
            this.roomWidthFrame.ResumeLayout(false);
            this.roomWidthFrame.PerformLayout();
            this.roomLengthFrame.ResumeLayout(false);
            this.roomLengthFrame.PerformLayout();
            this.roomHeightFrame.ResumeLayout(false);
            this.roomHeightFrame.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private OpenCAGE.Theming.OCTitleBar _titleBar;
        private OpenCAGE.Theming.OCInputFrame levelNameFrame;
        private OpenCAGE.Theming.OCInputFrame importSummaryFrame;
        private OpenCAGE.Theming.OCInputFrame roomWidthFrame;
        private OpenCAGE.Theming.OCInputFrame roomLengthFrame;
        private OpenCAGE.Theming.OCInputFrame roomHeightFrame;

        private OpenCAGE.Theming.OCButton createLevel;
        private System.Windows.Forms.TextBox levelName;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label3;
        private OpenCAGE.Theming.OCListBox importSummary;
        private OpenCAGE.Theming.OCButton chooseImports;
        private OpenCAGE.Theming.OCButton clearImports;
        private System.Windows.Forms.ToolTip toolTip1;
        private OpenCAGE.Theming.OCCheckBox testRoom;
        private OpenCAGE.Theming.OCCheckBox roomLights;
        private System.Windows.Forms.Label roomSizeLabel;
        private System.Windows.Forms.NumericUpDown roomWidth;
        private System.Windows.Forms.Label roomTimes1;
        private System.Windows.Forms.NumericUpDown roomLength;
        private System.Windows.Forms.Label roomTimes2;
        private System.Windows.Forms.NumericUpDown roomHeight;
    }
}
