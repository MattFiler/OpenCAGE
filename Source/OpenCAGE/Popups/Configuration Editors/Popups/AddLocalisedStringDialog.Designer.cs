namespace OpenCAGE.ConfigEditors
{
    partial class AddLocalisedStringDialog
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this._titleBar = new OpenCAGE.Theming.OCTitleBar();
            this.comboMissionFrame = new OpenCAGE.Theming.OCInputFrame();
            this.textStringIdFrame = new OpenCAGE.Theming.OCInputFrame();
            this.textLangCzechFrame = new OpenCAGE.Theming.OCInputFrame();
            this.textLangEnglishFrame = new OpenCAGE.Theming.OCInputFrame();
            this.textLangFrenchFrame = new OpenCAGE.Theming.OCInputFrame();
            this.textLangGermanFrame = new OpenCAGE.Theming.OCInputFrame();
            this.textLangItalianFrame = new OpenCAGE.Theming.OCInputFrame();
            this.textLangPolishFrame = new OpenCAGE.Theming.OCInputFrame();
            this.textLangPortugueseFrame = new OpenCAGE.Theming.OCInputFrame();
            this.textLangRussianFrame = new OpenCAGE.Theming.OCInputFrame();
            this.textLangSpanishFrame = new OpenCAGE.Theming.OCInputFrame();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AddLocalisedStringDialog));
            this.tableLayoutRoot = new System.Windows.Forms.TableLayoutPanel();
            this.labelMission = new System.Windows.Forms.Label();
            this.comboMission = new OpenCAGE.Theming.OCComboBox();
            this.labelStringId = new System.Windows.Forms.Label();
            this.textStringId = new System.Windows.Forms.TextBox();
            this.panelLangScroll = new System.Windows.Forms.Panel();
            this.tableLayoutLang = new System.Windows.Forms.TableLayoutPanel();
            this.labelLangCzech = new System.Windows.Forms.Label();
            this.textLangCzech = new System.Windows.Forms.TextBox();
            this.labelLangEnglish = new System.Windows.Forms.Label();
            this.textLangEnglish = new System.Windows.Forms.TextBox();
            this.labelLangFrench = new System.Windows.Forms.Label();
            this.textLangFrench = new System.Windows.Forms.TextBox();
            this.labelLangGerman = new System.Windows.Forms.Label();
            this.textLangGerman = new System.Windows.Forms.TextBox();
            this.labelLangItalian = new System.Windows.Forms.Label();
            this.textLangItalian = new System.Windows.Forms.TextBox();
            this.labelLangPolish = new System.Windows.Forms.Label();
            this.textLangPolish = new System.Windows.Forms.TextBox();
            this.labelLangPortuguese = new System.Windows.Forms.Label();
            this.textLangPortuguese = new System.Windows.Forms.TextBox();
            this.labelLangRussian = new System.Windows.Forms.Label();
            this.textLangRussian = new System.Windows.Forms.TextBox();
            this.labelLangSpanish = new System.Windows.Forms.Label();
            this.textLangSpanish = new System.Windows.Forms.TextBox();
            this.flowLayoutButtons = new System.Windows.Forms.FlowLayoutPanel();
            this.buttonOK = new OpenCAGE.Theming.OCButton();
            this.buttonCancel = new OpenCAGE.Theming.OCButton();
            this.tableLayoutRoot.SuspendLayout();
            this.panelLangScroll.SuspendLayout();
            this.tableLayoutLang.SuspendLayout();
            this.flowLayoutButtons.SuspendLayout();
            this.comboMissionFrame.SuspendLayout();
            this.textStringIdFrame.SuspendLayout();
            this.textLangCzechFrame.SuspendLayout();
            this.textLangEnglishFrame.SuspendLayout();
            this.textLangFrenchFrame.SuspendLayout();
            this.textLangGermanFrame.SuspendLayout();
            this.textLangItalianFrame.SuspendLayout();
            this.textLangPolishFrame.SuspendLayout();
            this.textLangPortugueseFrame.SuspendLayout();
            this.textLangRussianFrame.SuspendLayout();
            this.textLangSpanishFrame.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutRoot
            // 
            this.tableLayoutRoot.ColumnCount = 2;
            this.tableLayoutRoot.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 118F));
            this.tableLayoutRoot.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutRoot.Controls.Add(this.labelMission, 0, 0);
            // comboMissionFrame
            this.comboMissionFrame.Name = "comboMissionFrame";
            this.comboMissionFrame.Dock = System.Windows.Forms.DockStyle.Fill;
            this.comboMissionFrame.Margin = new System.Windows.Forms.Padding(0, 4, 0, 6);
            this.comboMissionFrame.Location = new System.Drawing.Point(128, 14);
            this.comboMissionFrame.Size = new System.Drawing.Size(402, 21);
            this.comboMissionFrame.TabIndex = 0;
            this.comboMissionFrame.Padding = new System.Windows.Forms.Padding(5);
            this.comboMission.Dock = System.Windows.Forms.DockStyle.Fill;
            this.comboMissionFrame.Controls.Add(this.comboMission);
            this.tableLayoutRoot.Controls.Add(this.comboMissionFrame, 1, 0);
            this.tableLayoutRoot.Controls.Add(this.labelStringId, 0, 1);
            // textStringIdFrame
            this.textStringIdFrame.Name = "textStringIdFrame";
            this.textStringIdFrame.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textStringIdFrame.Margin = new System.Windows.Forms.Padding(0, 4, 0, 6);
            this.textStringIdFrame.Location = new System.Drawing.Point(128, 45);
            this.textStringIdFrame.Size = new System.Drawing.Size(402, 20);
            this.textStringIdFrame.TabIndex = 1;
            this.textStringIdFrame.Padding = new System.Windows.Forms.Padding(5);
            this.textStringId.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textStringId.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textStringIdFrame.Controls.Add(this.textStringId);
            this.tableLayoutRoot.Controls.Add(this.textStringIdFrame, 1, 1);
            this.tableLayoutRoot.Controls.Add(this.panelLangScroll, 0, 2);
            this.tableLayoutRoot.Controls.Add(this.flowLayoutButtons, 0, 3);
            this.tableLayoutRoot.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutRoot.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutRoot.Name = "tableLayoutRoot";
            this.tableLayoutRoot.Padding = new System.Windows.Forms.Padding(10);
            this.tableLayoutRoot.RowCount = 4;
            this.tableLayoutRoot.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutRoot.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutRoot.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutRoot.Size = new System.Drawing.Size(540, 520);
            this.tableLayoutRoot.TabIndex = 0;
            // 
            // labelMission
            // 
            this.labelMission.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.labelMission.AutoSize = true;
            this.labelMission.Location = new System.Drawing.Point(13, 19);
            this.labelMission.Margin = new System.Windows.Forms.Padding(3, 6, 8, 6);
            this.labelMission.Name = "labelMission";
            this.labelMission.Size = new System.Drawing.Size(83, 13);
            this.labelMission.TabIndex = 0;
            this.labelMission.Text = "Text file (group):";
            // 
            // comboMission
            // 
            this.comboMission.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboMission.FormattingEnabled = true;
            this.comboMission.Name = "comboMission";
            // 
            // labelStringId
            // 
            this.labelStringId.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.labelStringId.AutoSize = true;
            this.labelStringId.Location = new System.Drawing.Point(13, 49);
            this.labelStringId.Margin = new System.Windows.Forms.Padding(3, 6, 8, 6);
            this.labelStringId.Name = "labelStringId";
            this.labelStringId.Size = new System.Drawing.Size(51, 13);
            this.labelStringId.TabIndex = 0;
            this.labelStringId.Text = "String ID:";
            // 
            // textStringId
            // 
            this.textStringId.Name = "textStringId";
            // 
            // panelLangScroll
            // 
            this.panelLangScroll.AutoScroll = true;
            this.tableLayoutRoot.SetColumnSpan(this.panelLangScroll, 2);
            this.panelLangScroll.Controls.Add(this.tableLayoutLang);
            this.panelLangScroll.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelLangScroll.Location = new System.Drawing.Point(10, 75);
            this.panelLangScroll.Margin = new System.Windows.Forms.Padding(0, 4, 0, 8);
            this.panelLangScroll.Name = "panelLangScroll";
            this.panelLangScroll.Size = new System.Drawing.Size(520, 390);
            this.panelLangScroll.TabIndex = 0;
            this.panelLangScroll.Resize += new System.EventHandler(this.panelLangScroll_Resize);
            // 
            // tableLayoutLang
            // 
            this.tableLayoutLang.AutoSize = true;
            this.tableLayoutLang.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.tableLayoutLang.ColumnCount = 1;
            this.tableLayoutLang.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutLang.Controls.Add(this.labelLangCzech, 0, 0);
            // textLangCzechFrame
            this.textLangCzechFrame.Name = "textLangCzechFrame";
            this.textLangCzechFrame.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textLangCzechFrame.Margin = new System.Windows.Forms.Padding(3, 0, 3, 6);
            this.textLangCzechFrame.Location = new System.Drawing.Point(3, 23);
            this.textLangCzechFrame.Size = new System.Drawing.Size(497, 66);
            this.textLangCzechFrame.TabIndex = 2;
            this.textLangCzechFrame.Padding = new System.Windows.Forms.Padding(5);
            this.textLangCzech.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textLangCzech.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textLangCzechFrame.Controls.Add(this.textLangCzech);
            this.tableLayoutLang.Controls.Add(this.textLangCzechFrame, 0, 1);
            this.tableLayoutLang.Controls.Add(this.labelLangEnglish, 0, 2);
            // textLangEnglishFrame
            this.textLangEnglishFrame.Name = "textLangEnglishFrame";
            this.textLangEnglishFrame.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textLangEnglishFrame.Margin = new System.Windows.Forms.Padding(3, 0, 3, 6);
            this.textLangEnglishFrame.Location = new System.Drawing.Point(3, 118);
            this.textLangEnglishFrame.Size = new System.Drawing.Size(497, 66);
            this.textLangEnglishFrame.TabIndex = 3;
            this.textLangEnglishFrame.Padding = new System.Windows.Forms.Padding(5);
            this.textLangEnglish.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textLangEnglish.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textLangEnglishFrame.Controls.Add(this.textLangEnglish);
            this.tableLayoutLang.Controls.Add(this.textLangEnglishFrame, 0, 3);
            this.tableLayoutLang.Controls.Add(this.labelLangFrench, 0, 4);
            // textLangFrenchFrame
            this.textLangFrenchFrame.Name = "textLangFrenchFrame";
            this.textLangFrenchFrame.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textLangFrenchFrame.Margin = new System.Windows.Forms.Padding(3, 0, 3, 6);
            this.textLangFrenchFrame.Location = new System.Drawing.Point(3, 213);
            this.textLangFrenchFrame.Size = new System.Drawing.Size(497, 66);
            this.textLangFrenchFrame.TabIndex = 4;
            this.textLangFrenchFrame.Padding = new System.Windows.Forms.Padding(5);
            this.textLangFrench.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textLangFrench.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textLangFrenchFrame.Controls.Add(this.textLangFrench);
            this.tableLayoutLang.Controls.Add(this.textLangFrenchFrame, 0, 5);
            this.tableLayoutLang.Controls.Add(this.labelLangGerman, 0, 6);
            // textLangGermanFrame
            this.textLangGermanFrame.Name = "textLangGermanFrame";
            this.textLangGermanFrame.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textLangGermanFrame.Margin = new System.Windows.Forms.Padding(3, 0, 3, 6);
            this.textLangGermanFrame.Location = new System.Drawing.Point(3, 308);
            this.textLangGermanFrame.Size = new System.Drawing.Size(497, 66);
            this.textLangGermanFrame.TabIndex = 5;
            this.textLangGermanFrame.Padding = new System.Windows.Forms.Padding(5);
            this.textLangGerman.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textLangGerman.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textLangGermanFrame.Controls.Add(this.textLangGerman);
            this.tableLayoutLang.Controls.Add(this.textLangGermanFrame, 0, 7);
            this.tableLayoutLang.Controls.Add(this.labelLangItalian, 0, 8);
            // textLangItalianFrame
            this.textLangItalianFrame.Name = "textLangItalianFrame";
            this.textLangItalianFrame.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textLangItalianFrame.Margin = new System.Windows.Forms.Padding(3, 0, 3, 6);
            this.textLangItalianFrame.Location = new System.Drawing.Point(3, 403);
            this.textLangItalianFrame.Size = new System.Drawing.Size(497, 66);
            this.textLangItalianFrame.TabIndex = 6;
            this.textLangItalianFrame.Padding = new System.Windows.Forms.Padding(5);
            this.textLangItalian.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textLangItalian.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textLangItalianFrame.Controls.Add(this.textLangItalian);
            this.tableLayoutLang.Controls.Add(this.textLangItalianFrame, 0, 9);
            this.tableLayoutLang.Controls.Add(this.labelLangPolish, 0, 10);
            // textLangPolishFrame
            this.textLangPolishFrame.Name = "textLangPolishFrame";
            this.textLangPolishFrame.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textLangPolishFrame.Margin = new System.Windows.Forms.Padding(3, 0, 3, 6);
            this.textLangPolishFrame.Location = new System.Drawing.Point(3, 498);
            this.textLangPolishFrame.Size = new System.Drawing.Size(497, 66);
            this.textLangPolishFrame.TabIndex = 7;
            this.textLangPolishFrame.Padding = new System.Windows.Forms.Padding(5);
            this.textLangPolish.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textLangPolish.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textLangPolishFrame.Controls.Add(this.textLangPolish);
            this.tableLayoutLang.Controls.Add(this.textLangPolishFrame, 0, 11);
            this.tableLayoutLang.Controls.Add(this.labelLangPortuguese, 0, 12);
            // textLangPortugueseFrame
            this.textLangPortugueseFrame.Name = "textLangPortugueseFrame";
            this.textLangPortugueseFrame.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textLangPortugueseFrame.Margin = new System.Windows.Forms.Padding(3, 0, 3, 6);
            this.textLangPortugueseFrame.Location = new System.Drawing.Point(3, 593);
            this.textLangPortugueseFrame.Size = new System.Drawing.Size(497, 66);
            this.textLangPortugueseFrame.TabIndex = 8;
            this.textLangPortugueseFrame.Padding = new System.Windows.Forms.Padding(5);
            this.textLangPortuguese.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textLangPortuguese.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textLangPortugueseFrame.Controls.Add(this.textLangPortuguese);
            this.tableLayoutLang.Controls.Add(this.textLangPortugueseFrame, 0, 13);
            this.tableLayoutLang.Controls.Add(this.labelLangRussian, 0, 14);
            // textLangRussianFrame
            this.textLangRussianFrame.Name = "textLangRussianFrame";
            this.textLangRussianFrame.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textLangRussianFrame.Margin = new System.Windows.Forms.Padding(3, 0, 3, 6);
            this.textLangRussianFrame.Location = new System.Drawing.Point(3, 688);
            this.textLangRussianFrame.Size = new System.Drawing.Size(497, 66);
            this.textLangRussianFrame.TabIndex = 9;
            this.textLangRussianFrame.Padding = new System.Windows.Forms.Padding(5);
            this.textLangRussian.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textLangRussian.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textLangRussianFrame.Controls.Add(this.textLangRussian);
            this.tableLayoutLang.Controls.Add(this.textLangRussianFrame, 0, 15);
            this.tableLayoutLang.Controls.Add(this.labelLangSpanish, 0, 16);
            // textLangSpanishFrame
            this.textLangSpanishFrame.Name = "textLangSpanishFrame";
            this.textLangSpanishFrame.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textLangSpanishFrame.Margin = new System.Windows.Forms.Padding(3, 0, 3, 6);
            this.textLangSpanishFrame.Location = new System.Drawing.Point(3, 783);
            this.textLangSpanishFrame.Size = new System.Drawing.Size(497, 66);
            this.textLangSpanishFrame.TabIndex = 10;
            this.textLangSpanishFrame.Padding = new System.Windows.Forms.Padding(5);
            this.textLangSpanish.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textLangSpanish.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textLangSpanishFrame.Controls.Add(this.textLangSpanish);
            this.tableLayoutLang.Controls.Add(this.textLangSpanishFrame, 0, 17);
            this.tableLayoutLang.Dock = System.Windows.Forms.DockStyle.Top;
            this.tableLayoutLang.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutLang.Name = "tableLayoutLang";
            this.tableLayoutLang.RowCount = 18;
            this.tableLayoutLang.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutLang.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 72F));
            this.tableLayoutLang.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutLang.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 72F));
            this.tableLayoutLang.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutLang.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 72F));
            this.tableLayoutLang.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutLang.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 72F));
            this.tableLayoutLang.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutLang.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 72F));
            this.tableLayoutLang.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutLang.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 72F));
            this.tableLayoutLang.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutLang.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 72F));
            this.tableLayoutLang.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutLang.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 72F));
            this.tableLayoutLang.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutLang.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 72F));
            this.tableLayoutLang.Size = new System.Drawing.Size(503, 855);
            this.tableLayoutLang.TabIndex = 0;
            // 
            // labelLangCzech
            // 
            this.labelLangCzech.AutoSize = true;
            this.labelLangCzech.Location = new System.Drawing.Point(3, 8);
            this.labelLangCzech.Margin = new System.Windows.Forms.Padding(3, 8, 3, 2);
            this.labelLangCzech.Name = "labelLangCzech";
            this.labelLangCzech.Size = new System.Drawing.Size(43, 13);
            this.labelLangCzech.TabIndex = 0;
            this.labelLangCzech.Text = "CZECH";
            // 
            // textLangCzech
            // 
            this.textLangCzech.Multiline = true;
            this.textLangCzech.Name = "textLangCzech";
            this.textLangCzech.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            // 
            // labelLangEnglish
            // 
            this.labelLangEnglish.AutoSize = true;
            this.labelLangEnglish.Location = new System.Drawing.Point(3, 103);
            this.labelLangEnglish.Margin = new System.Windows.Forms.Padding(3, 8, 3, 2);
            this.labelLangEnglish.Name = "labelLangEnglish";
            this.labelLangEnglish.Size = new System.Drawing.Size(54, 13);
            this.labelLangEnglish.TabIndex = 0;
            this.labelLangEnglish.Text = "ENGLISH";
            // 
            // textLangEnglish
            // 
            this.textLangEnglish.Multiline = true;
            this.textLangEnglish.Name = "textLangEnglish";
            this.textLangEnglish.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            // 
            // labelLangFrench
            // 
            this.labelLangFrench.AutoSize = true;
            this.labelLangFrench.Location = new System.Drawing.Point(3, 198);
            this.labelLangFrench.Margin = new System.Windows.Forms.Padding(3, 8, 3, 2);
            this.labelLangFrench.Name = "labelLangFrench";
            this.labelLangFrench.Size = new System.Drawing.Size(51, 13);
            this.labelLangFrench.TabIndex = 0;
            this.labelLangFrench.Text = "FRENCH";
            // 
            // textLangFrench
            // 
            this.textLangFrench.Multiline = true;
            this.textLangFrench.Name = "textLangFrench";
            this.textLangFrench.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            // 
            // labelLangGerman
            // 
            this.labelLangGerman.AutoSize = true;
            this.labelLangGerman.Location = new System.Drawing.Point(3, 293);
            this.labelLangGerman.Margin = new System.Windows.Forms.Padding(3, 8, 3, 2);
            this.labelLangGerman.Name = "labelLangGerman";
            this.labelLangGerman.Size = new System.Drawing.Size(54, 13);
            this.labelLangGerman.TabIndex = 0;
            this.labelLangGerman.Text = "GERMAN";
            // 
            // textLangGerman
            // 
            this.textLangGerman.Multiline = true;
            this.textLangGerman.Name = "textLangGerman";
            this.textLangGerman.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            // 
            // labelLangItalian
            // 
            this.labelLangItalian.AutoSize = true;
            this.labelLangItalian.Location = new System.Drawing.Point(3, 388);
            this.labelLangItalian.Margin = new System.Windows.Forms.Padding(3, 8, 3, 2);
            this.labelLangItalian.Name = "labelLangItalian";
            this.labelLangItalian.Size = new System.Drawing.Size(48, 13);
            this.labelLangItalian.TabIndex = 0;
            this.labelLangItalian.Text = "ITALIAN";
            // 
            // textLangItalian
            // 
            this.textLangItalian.Multiline = true;
            this.textLangItalian.Name = "textLangItalian";
            this.textLangItalian.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            // 
            // labelLangPolish
            // 
            this.labelLangPolish.AutoSize = true;
            this.labelLangPolish.Location = new System.Drawing.Point(3, 483);
            this.labelLangPolish.Margin = new System.Windows.Forms.Padding(3, 8, 3, 2);
            this.labelLangPolish.Name = "labelLangPolish";
            this.labelLangPolish.Size = new System.Drawing.Size(46, 13);
            this.labelLangPolish.TabIndex = 0;
            this.labelLangPolish.Text = "POLISH";
            // 
            // textLangPolish
            // 
            this.textLangPolish.Multiline = true;
            this.textLangPolish.Name = "textLangPolish";
            this.textLangPolish.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            // 
            // labelLangPortuguese
            // 
            this.labelLangPortuguese.AutoSize = true;
            this.labelLangPortuguese.Location = new System.Drawing.Point(3, 578);
            this.labelLangPortuguese.Margin = new System.Windows.Forms.Padding(3, 8, 3, 2);
            this.labelLangPortuguese.Name = "labelLangPortuguese";
            this.labelLangPortuguese.Size = new System.Drawing.Size(82, 13);
            this.labelLangPortuguese.TabIndex = 0;
            this.labelLangPortuguese.Text = "PORTUGUESE";
            // 
            // textLangPortuguese
            // 
            this.textLangPortuguese.Multiline = true;
            this.textLangPortuguese.Name = "textLangPortuguese";
            this.textLangPortuguese.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            // 
            // labelLangRussian
            // 
            this.labelLangRussian.AutoSize = true;
            this.labelLangRussian.Location = new System.Drawing.Point(3, 673);
            this.labelLangRussian.Margin = new System.Windows.Forms.Padding(3, 8, 3, 2);
            this.labelLangRussian.Name = "labelLangRussian";
            this.labelLangRussian.Size = new System.Drawing.Size(55, 13);
            this.labelLangRussian.TabIndex = 0;
            this.labelLangRussian.Text = "RUSSIAN";
            // 
            // textLangRussian
            // 
            this.textLangRussian.Multiline = true;
            this.textLangRussian.Name = "textLangRussian";
            this.textLangRussian.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            // 
            // labelLangSpanish
            // 
            this.labelLangSpanish.AutoSize = true;
            this.labelLangSpanish.Location = new System.Drawing.Point(3, 768);
            this.labelLangSpanish.Margin = new System.Windows.Forms.Padding(3, 8, 3, 2);
            this.labelLangSpanish.Name = "labelLangSpanish";
            this.labelLangSpanish.Size = new System.Drawing.Size(54, 13);
            this.labelLangSpanish.TabIndex = 0;
            this.labelLangSpanish.Text = "SPANISH";
            // 
            // textLangSpanish
            // 
            this.textLangSpanish.Multiline = true;
            this.textLangSpanish.Name = "textLangSpanish";
            this.textLangSpanish.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            // 
            // flowLayoutButtons
            // 
            this.flowLayoutButtons.AutoSize = true;
            this.tableLayoutRoot.SetColumnSpan(this.flowLayoutButtons, 2);
            this.flowLayoutButtons.Controls.Add(this.buttonOK);
            this.flowLayoutButtons.Controls.Add(this.buttonCancel);
            this.flowLayoutButtons.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowLayoutButtons.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.flowLayoutButtons.Location = new System.Drawing.Point(10, 477);
            this.flowLayoutButtons.Margin = new System.Windows.Forms.Padding(0, 4, 0, 0);
            this.flowLayoutButtons.Name = "flowLayoutButtons";
            this.flowLayoutButtons.Padding = new System.Windows.Forms.Padding(0, 4, 0, 0);
            this.flowLayoutButtons.Size = new System.Drawing.Size(520, 33);
            this.flowLayoutButtons.TabIndex = 0;
            this.flowLayoutButtons.WrapContents = false;
            // 
            // buttonOK
            // 
            this.buttonOK.AutoSize = true;
            this.buttonOK.Location = new System.Drawing.Point(442, 7);
            this.buttonOK.Margin = new System.Windows.Forms.Padding(8, 3, 3, 3);
            this.buttonOK.Name = "buttonOK";
            this.buttonOK.Size = new System.Drawing.Size(75, 23);
            this.buttonOK.TabIndex = 11;
            this.buttonOK.Text = "OK";
            this.buttonOK.UseVisualStyleBackColor = true;
            this.buttonOK.Click += new System.EventHandler(this.buttonOK_Click);
            // 
            // buttonCancel
            // 
            this.buttonCancel.AutoSize = true;
            this.buttonCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.buttonCancel.Location = new System.Drawing.Point(356, 7);
            this.buttonCancel.Name = "buttonCancel";
            this.buttonCancel.Size = new System.Drawing.Size(75, 23);
            this.buttonCancel.TabIndex = 12;
            this.buttonCancel.Text = "Cancel";
            this.buttonCancel.UseVisualStyleBackColor = true;
            // 
            // AddLocalisedStringDialog
            // 
            this.AcceptButton = this.buttonOK;
            // 
            // _titleBar
            // 
            this._titleBar.Dock = System.Windows.Forms.DockStyle.Top;
            this._titleBar.Name = "_titleBar";
            this._titleBar.Size = new System.Drawing.Size(540, 36);
            this._titleBar.TabStop = false;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.buttonCancel;
            this.ClientSize = new System.Drawing.Size(540, 556);
            this.Controls.Add(this.tableLayoutRoot);
            this.Controls.Add(this._titleBar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Icon = global::OpenCAGE.SharedFormIcon.Icon;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "AddLocalisedStringDialog";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Add new localised string";
            this.Shown += new System.EventHandler(this.AddLocalisedStringDialog_Shown);
            this.tableLayoutRoot.ResumeLayout(false);
            this.tableLayoutRoot.PerformLayout();
            this.panelLangScroll.ResumeLayout(false);
            this.panelLangScroll.PerformLayout();
            this.tableLayoutLang.ResumeLayout(false);
            this.tableLayoutLang.PerformLayout();
            this.flowLayoutButtons.ResumeLayout(false);
            this.flowLayoutButtons.PerformLayout();
            this.comboMissionFrame.ResumeLayout(false);
            this.comboMissionFrame.PerformLayout();
            this.textStringIdFrame.ResumeLayout(false);
            this.textStringIdFrame.PerformLayout();
            this.textLangCzechFrame.ResumeLayout(false);
            this.textLangCzechFrame.PerformLayout();
            this.textLangEnglishFrame.ResumeLayout(false);
            this.textLangEnglishFrame.PerformLayout();
            this.textLangFrenchFrame.ResumeLayout(false);
            this.textLangFrenchFrame.PerformLayout();
            this.textLangGermanFrame.ResumeLayout(false);
            this.textLangGermanFrame.PerformLayout();
            this.textLangItalianFrame.ResumeLayout(false);
            this.textLangItalianFrame.PerformLayout();
            this.textLangPolishFrame.ResumeLayout(false);
            this.textLangPolishFrame.PerformLayout();
            this.textLangPortugueseFrame.ResumeLayout(false);
            this.textLangPortugueseFrame.PerformLayout();
            this.textLangRussianFrame.ResumeLayout(false);
            this.textLangRussianFrame.PerformLayout();
            this.textLangSpanishFrame.ResumeLayout(false);
            this.textLangSpanishFrame.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private OpenCAGE.Theming.OCTitleBar _titleBar;
        private OpenCAGE.Theming.OCInputFrame comboMissionFrame;
        private OpenCAGE.Theming.OCInputFrame textStringIdFrame;
        private OpenCAGE.Theming.OCInputFrame textLangCzechFrame;
        private OpenCAGE.Theming.OCInputFrame textLangEnglishFrame;
        private OpenCAGE.Theming.OCInputFrame textLangFrenchFrame;
        private OpenCAGE.Theming.OCInputFrame textLangGermanFrame;
        private OpenCAGE.Theming.OCInputFrame textLangItalianFrame;
        private OpenCAGE.Theming.OCInputFrame textLangPolishFrame;
        private OpenCAGE.Theming.OCInputFrame textLangPortugueseFrame;
        private OpenCAGE.Theming.OCInputFrame textLangRussianFrame;
        private OpenCAGE.Theming.OCInputFrame textLangSpanishFrame;

        private System.Windows.Forms.TableLayoutPanel tableLayoutRoot;
        private System.Windows.Forms.Label labelMission;
        private OpenCAGE.Theming.OCComboBox comboMission;
        private System.Windows.Forms.Label labelStringId;
        private System.Windows.Forms.TextBox textStringId;
        private System.Windows.Forms.Panel panelLangScroll;
        private System.Windows.Forms.TableLayoutPanel tableLayoutLang;
        private System.Windows.Forms.Label labelLangCzech;
        private System.Windows.Forms.TextBox textLangCzech;
        private System.Windows.Forms.Label labelLangEnglish;
        private System.Windows.Forms.TextBox textLangEnglish;
        private System.Windows.Forms.Label labelLangFrench;
        private System.Windows.Forms.TextBox textLangFrench;
        private System.Windows.Forms.Label labelLangGerman;
        private System.Windows.Forms.TextBox textLangGerman;
        private System.Windows.Forms.Label labelLangItalian;
        private System.Windows.Forms.TextBox textLangItalian;
        private System.Windows.Forms.Label labelLangPolish;
        private System.Windows.Forms.TextBox textLangPolish;
        private System.Windows.Forms.Label labelLangPortuguese;
        private System.Windows.Forms.TextBox textLangPortuguese;
        private System.Windows.Forms.Label labelLangRussian;
        private System.Windows.Forms.TextBox textLangRussian;
        private System.Windows.Forms.Label labelLangSpanish;
        private System.Windows.Forms.TextBox textLangSpanish;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutButtons;
        private OpenCAGE.Theming.OCButton buttonOK;
        private OpenCAGE.Theming.OCButton buttonCancel;
    }
}

