namespace OpenCAGE
{
    partial class SelectEnumString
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
            this.stringsFrame = new OpenCAGE.Theming.OCInputFrame();
            this.search_boxFrame = new OpenCAGE.Theming.OCInputFrame();
            this.enumStringTypeSelectFrame = new OpenCAGE.Theming.OCInputFrame();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SelectEnumString));
            this.clearSearchBtn = new OpenCAGE.Theming.OCButton();
            this.strings = new System.Windows.Forms.ListView();
            this.ID = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.EntityType = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.search_box = new System.Windows.Forms.TextBox();
            this.selectBtn = new OpenCAGE.Theming.OCButton();
            this.enumStringTypeSelect = new OpenCAGE.Theming.OCComboBox();
            this.stringsFrame.SuspendLayout();
            this.search_boxFrame.SuspendLayout();
            this.enumStringTypeSelectFrame.SuspendLayout();
            this.SuspendLayout();
            // 
            // clearSearchBtn
            // 
            this.clearSearchBtn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.clearSearchBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.clearSearchBtn.Image = ((System.Drawing.Image)(resources.GetObject("clearSearchBtn.Image")));
            this.clearSearchBtn.Location = new System.Drawing.Point(737, 39);
            this.clearSearchBtn.Name = "clearSearchBtn";
            this.clearSearchBtn.Size = new System.Drawing.Size(20, 20);
            this.clearSearchBtn.TabIndex = 180;
            this.clearSearchBtn.UseVisualStyleBackColor = true;
            this.clearSearchBtn.Click += new System.EventHandler(this.clearSearchBtn_Click);
            // 
            // strings
            // 
            this.strings.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.ID,
            this.EntityType});
            this.strings.FullRowSelect = true;
            this.strings.HideSelection = false;
            this.strings.LabelWrap = false;
            this.strings.MultiSelect = false;
            this.strings.Name = "strings";
            this.strings.UseCompatibleStateImageBehavior = false;
            this.strings.View = System.Windows.Forms.View.Details;
            this.strings.ColumnClick += new System.Windows.Forms.ColumnClickEventHandler(this.ColumnClick);
            // 
            // ID
            // 
            this.ID.Text = "ID";
            this.ID.Width = 268;
            // 
            // EntityType
            // 
            this.EntityType.Text = "Content";
            this.EntityType.Width = 469;
            // 
            // search_box
            // 
            this.search_box.Name = "search_box";
            this.search_box.TextChanged += new System.EventHandler(this.search_box_TextChanged);
            // 
            // selectBtn
            // 
            this.selectBtn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.selectBtn.Location = new System.Drawing.Point(598, 670);
            this.selectBtn.Name = "selectBtn";
            this.selectBtn.Size = new System.Drawing.Size(151, 26);
            this.selectBtn.TabIndex = 181;
            this.selectBtn.Text = "Select";
            this.selectBtn.UseVisualStyleBackColor = true;
            this.selectBtn.Click += new System.EventHandler(this.selectBtn_Click);
            // 
            // enumStringTypeSelect
            // 
            this.enumStringTypeSelect.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.enumStringTypeSelect.FormattingEnabled = true;
            this.enumStringTypeSelect.MaximumSize = new System.Drawing.Size(280, 0);
            this.enumStringTypeSelect.Name = "enumStringTypeSelect";
            this.enumStringTypeSelect.SelectedIndexChanged += new System.EventHandler(this.enumStringTypeSelect_SelectedIndexChanged);
            // 
            // SelectEnumString
            // 
            // 
            // _titleBar
            // 
            this._titleBar.Dock = System.Windows.Forms.DockStyle.Top;
            this._titleBar.Name = "_titleBar";
            this._titleBar.Size = new System.Drawing.Size(759, 36);
            this._titleBar.TabStop = false;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(759, 706);
            // enumStringTypeSelectFrame
            this.enumStringTypeSelectFrame.Name = "enumStringTypeSelectFrame";
            this.enumStringTypeSelectFrame.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.enumStringTypeSelectFrame.Location = new System.Drawing.Point(12, 671);
            this.enumStringTypeSelectFrame.Size = new System.Drawing.Size(280, 25);
            this.enumStringTypeSelectFrame.TabIndex = 183;
            this.enumStringTypeSelect.Size = new System.Drawing.Size(280, 21);
            this.enumStringTypeSelectFrame.Controls.Add(this.enumStringTypeSelect);
            this.Controls.Add(this.enumStringTypeSelectFrame);
            this.Controls.Add(this.selectBtn);
            this.Controls.Add(this.clearSearchBtn);
            // stringsFrame
            this.stringsFrame.Name = "stringsFrame";
            this.stringsFrame.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.stringsFrame.Location = new System.Drawing.Point(2, 65);
            this.stringsFrame.Size = new System.Drawing.Size(755, 597);
            this.stringsFrame.TabIndex = 179;
            this.stringsFrame.Padding = new System.Windows.Forms.Padding(5);
            this.strings.Dock = System.Windows.Forms.DockStyle.Fill;
            this.strings.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.stringsFrame.Controls.Add(this.strings);
            this.Controls.Add(this.stringsFrame);
            // search_boxFrame
            this.search_boxFrame.Name = "search_boxFrame";
            this.search_boxFrame.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.search_boxFrame.Location = new System.Drawing.Point(2, 39);
            this.search_boxFrame.Size = new System.Drawing.Size(755, 20);
            this.search_boxFrame.TabIndex = 178;
            this.search_box.Size = new System.Drawing.Size(755, 20);
            this.search_box.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.search_boxFrame.Controls.Add(this.search_box);
            this.Controls.Add(this.search_boxFrame);
            this.Controls.Add(this._titleBar);
            this.Icon = global::OpenCAGE.SharedFormIcon.Icon;
            this.Name = "SelectEnumString";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "";
            this.Load += new System.EventHandler(this.SelectSpecialString_Load);
            this.stringsFrame.ResumeLayout(false);
            this.stringsFrame.PerformLayout();
            this.search_boxFrame.ResumeLayout(false);
            this.search_boxFrame.PerformLayout();
            this.enumStringTypeSelectFrame.ResumeLayout(false);
            this.enumStringTypeSelectFrame.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private OpenCAGE.Theming.OCTitleBar _titleBar;
        private OpenCAGE.Theming.OCInputFrame stringsFrame;
        private OpenCAGE.Theming.OCInputFrame search_boxFrame;
        private OpenCAGE.Theming.OCInputFrame enumStringTypeSelectFrame;

        private OpenCAGE.Theming.OCButton clearSearchBtn;
        private System.Windows.Forms.ListView strings;
        private System.Windows.Forms.ColumnHeader ID;
        private System.Windows.Forms.ColumnHeader EntityType;
        private System.Windows.Forms.TextBox search_box;
        private OpenCAGE.Theming.OCButton selectBtn;
        private OpenCAGE.Theming.OCComboBox enumStringTypeSelect;
    }
}
