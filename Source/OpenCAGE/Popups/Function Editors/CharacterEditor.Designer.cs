namespace OpenCAGE
{
    partial class CharacterEditor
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
            this.shirtCompositeFrame = new OpenCAGE.Theming.OCInputFrame();
            this.trousersCompositeFrame = new OpenCAGE.Theming.OCInputFrame();
            this.shoesCompositeFrame = new OpenCAGE.Theming.OCInputFrame();
            this.headCompositeFrame = new OpenCAGE.Theming.OCInputFrame();
            this.armsCompositeFrame = new OpenCAGE.Theming.OCInputFrame();
            this.collisionCompositeFrame = new OpenCAGE.Theming.OCInputFrame();
            this.foleyFootwearFrame = new OpenCAGE.Theming.OCInputFrame();
            this.foleyLegFrame = new OpenCAGE.Theming.OCInputFrame();
            this.buildAttrFrame = new OpenCAGE.Theming.OCInputFrame();
            this.foleyTorsoFrame = new OpenCAGE.Theming.OCInputFrame();
            this.ethnicityAttrFrame = new OpenCAGE.Theming.OCInputFrame();
            this.genderAttrFrame = new OpenCAGE.Theming.OCInputFrame();
            this.voiceActorFrame = new OpenCAGE.Theming.OCInputFrame();
            this.genderFrame = new OpenCAGE.Theming.OCInputFrame();
            this.assetTypeFrame = new OpenCAGE.Theming.OCInputFrame();
            this.bodyTypesFrame = new OpenCAGE.Theming.OCInputFrame();
            this.characterInstancesFrame = new OpenCAGE.Theming.OCInputFrame();
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CharacterEditor));
            this.shirtComposite = new System.Windows.Forms.TextBox();
            this.selectNewShirt = new OpenCAGE.Theming.OCButton();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.selectNewTrousers = new OpenCAGE.Theming.OCButton();
            this.trousersComposite = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.selectNewShoes = new OpenCAGE.Theming.OCButton();
            this.shoesComposite = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.selectNewHead = new OpenCAGE.Theming.OCButton();
            this.headComposite = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.selectNewArms = new OpenCAGE.Theming.OCButton();
            this.armsComposite = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.selectNewCollision = new OpenCAGE.Theming.OCButton();
            this.collisionComposite = new System.Windows.Forms.TextBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.label15 = new System.Windows.Forms.Label();
            this.foleyFootwear = new OpenCAGE.Theming.OCComboBox();
            this.label14 = new System.Windows.Forms.Label();
            this.foleyLeg = new OpenCAGE.Theming.OCComboBox();
            this.label13 = new System.Windows.Forms.Label();
            this.buildAttr = new OpenCAGE.Theming.OCComboBox();
            this.label12 = new System.Windows.Forms.Label();
            this.foleyTorso = new OpenCAGE.Theming.OCComboBox();
            this.label11 = new System.Windows.Forms.Label();
            this.ethnicityAttr = new OpenCAGE.Theming.OCComboBox();
            this.label10 = new System.Windows.Forms.Label();
            this.genderAttr = new OpenCAGE.Theming.OCComboBox();
            this.label9 = new System.Windows.Forms.Label();
            this.voiceActor = new OpenCAGE.Theming.OCComboBox();
            this.gender = new OpenCAGE.Theming.OCComboBox();
            this.label8 = new System.Windows.Forms.Label();
            this.assetType = new OpenCAGE.Theming.OCComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.bodyTypes = new OpenCAGE.Theming.OCComboBox();
            this.characterInstances = new OpenCAGE.Theming.OCComboBox();
            this.addNewCharacter = new OpenCAGE.Theming.OCButton();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.editAssetTypes = new OpenCAGE.Theming.OCButton();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.shirtCompositeFrame.SuspendLayout();
            this.trousersCompositeFrame.SuspendLayout();
            this.shoesCompositeFrame.SuspendLayout();
            this.headCompositeFrame.SuspendLayout();
            this.armsCompositeFrame.SuspendLayout();
            this.collisionCompositeFrame.SuspendLayout();
            this.foleyFootwearFrame.SuspendLayout();
            this.foleyLegFrame.SuspendLayout();
            this.buildAttrFrame.SuspendLayout();
            this.foleyTorsoFrame.SuspendLayout();
            this.ethnicityAttrFrame.SuspendLayout();
            this.genderAttrFrame.SuspendLayout();
            this.voiceActorFrame.SuspendLayout();
            this.genderFrame.SuspendLayout();
            this.assetTypeFrame.SuspendLayout();
            this.bodyTypesFrame.SuspendLayout();
            this.characterInstancesFrame.SuspendLayout();
            this.SuspendLayout();
            // 
            // shirtComposite
            // 
            this.shirtComposite.Name = "shirtComposite";
            this.shirtComposite.ReadOnly = true;
            // 
            // selectNewShirt
            // 
            this.selectNewShirt.Location = new System.Drawing.Point(539, 80);
            this.selectNewShirt.Name = "selectNewShirt";
            this.selectNewShirt.Size = new System.Drawing.Size(94, 23);
            this.selectNewShirt.TabIndex = 1;
            this.selectNewShirt.Text = "Change";
            this.selectNewShirt.UseVisualStyleBackColor = true;
            this.selectNewShirt.Click += new System.EventHandler(this.selectNewShirt_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(19, 66);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(34, 13);
            this.label1.TabIndex = 2;
            this.label1.Text = "Torso";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(19, 144);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(30, 13);
            this.label2.TabIndex = 5;
            this.label2.Text = "Legs";
            // 
            // selectNewTrousers
            // 
            this.selectNewTrousers.Location = new System.Drawing.Point(539, 158);
            this.selectNewTrousers.Name = "selectNewTrousers";
            this.selectNewTrousers.Size = new System.Drawing.Size(94, 23);
            this.selectNewTrousers.TabIndex = 4;
            this.selectNewTrousers.Text = "Change";
            this.selectNewTrousers.UseVisualStyleBackColor = true;
            this.selectNewTrousers.Click += new System.EventHandler(this.selectNewTrousers_Click);
            // 
            // trousersComposite
            // 
            this.trousersComposite.Name = "trousersComposite";
            this.trousersComposite.ReadOnly = true;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(19, 183);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(37, 13);
            this.label3.TabIndex = 8;
            this.label3.Text = "Shoes";
            // 
            // selectNewShoes
            // 
            this.selectNewShoes.Location = new System.Drawing.Point(539, 197);
            this.selectNewShoes.Name = "selectNewShoes";
            this.selectNewShoes.Size = new System.Drawing.Size(94, 23);
            this.selectNewShoes.TabIndex = 7;
            this.selectNewShoes.Text = "Change";
            this.selectNewShoes.UseVisualStyleBackColor = true;
            this.selectNewShoes.Click += new System.EventHandler(this.selectNewShoes_Click);
            // 
            // shoesComposite
            // 
            this.shoesComposite.Name = "shoesComposite";
            this.shoesComposite.ReadOnly = true;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(19, 27);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(33, 13);
            this.label4.TabIndex = 11;
            this.label4.Text = "Head";
            // 
            // selectNewHead
            // 
            this.selectNewHead.Location = new System.Drawing.Point(539, 41);
            this.selectNewHead.Name = "selectNewHead";
            this.selectNewHead.Size = new System.Drawing.Size(94, 23);
            this.selectNewHead.TabIndex = 10;
            this.selectNewHead.Text = "Change";
            this.selectNewHead.UseVisualStyleBackColor = true;
            this.selectNewHead.Click += new System.EventHandler(this.selectNewHead_Click);
            // 
            // headComposite
            // 
            this.headComposite.Name = "headComposite";
            this.headComposite.ReadOnly = true;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(19, 105);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(30, 13);
            this.label5.TabIndex = 14;
            this.label5.Text = "Arms";
            // 
            // selectNewArms
            // 
            this.selectNewArms.Location = new System.Drawing.Point(539, 119);
            this.selectNewArms.Name = "selectNewArms";
            this.selectNewArms.Size = new System.Drawing.Size(94, 23);
            this.selectNewArms.TabIndex = 13;
            this.selectNewArms.Text = "Change";
            this.selectNewArms.UseVisualStyleBackColor = true;
            this.selectNewArms.Click += new System.EventHandler(this.selectNewArms_Click);
            // 
            // armsComposite
            // 
            this.armsComposite.Name = "armsComposite";
            this.armsComposite.ReadOnly = true;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(19, 222);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(45, 13);
            this.label6.TabIndex = 17;
            this.label6.Text = "Collision";
            // 
            // selectNewCollision
            // 
            this.selectNewCollision.Location = new System.Drawing.Point(539, 236);
            this.selectNewCollision.Name = "selectNewCollision";
            this.selectNewCollision.Size = new System.Drawing.Size(94, 23);
            this.selectNewCollision.TabIndex = 16;
            this.selectNewCollision.Text = "Change";
            this.selectNewCollision.UseVisualStyleBackColor = true;
            this.selectNewCollision.Click += new System.EventHandler(this.selectNewCollision_Click);
            // 
            // collisionComposite
            // 
            this.collisionComposite.Name = "collisionComposite";
            this.collisionComposite.ReadOnly = true;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label6);
            // shirtCompositeFrame
            this.shirtCompositeFrame.Name = "shirtCompositeFrame";
            this.shirtCompositeFrame.Location = new System.Drawing.Point(19, 80);
            this.shirtCompositeFrame.Size = new System.Drawing.Size(514, 24);
            this.shirtCompositeFrame.TabIndex = 0;
            this.shirtComposite.Size = new System.Drawing.Size(514, 20);
            this.shirtComposite.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.shirtCompositeFrame.Controls.Add(this.shirtComposite);
            this.groupBox1.Controls.Add(this.shirtCompositeFrame);
            this.groupBox1.Controls.Add(this.selectNewCollision);
            this.groupBox1.Controls.Add(this.selectNewShirt);
            // collisionCompositeFrame
            this.collisionCompositeFrame.Name = "collisionCompositeFrame";
            this.collisionCompositeFrame.Location = new System.Drawing.Point(19, 236);
            this.collisionCompositeFrame.Size = new System.Drawing.Size(514, 24);
            this.collisionCompositeFrame.TabIndex = 15;
            this.collisionComposite.Size = new System.Drawing.Size(514, 20);
            this.collisionComposite.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.collisionCompositeFrame.Controls.Add(this.collisionComposite);
            this.groupBox1.Controls.Add(this.collisionCompositeFrame);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.label5);
            // trousersCompositeFrame
            this.trousersCompositeFrame.Name = "trousersCompositeFrame";
            this.trousersCompositeFrame.Location = new System.Drawing.Point(19, 158);
            this.trousersCompositeFrame.Size = new System.Drawing.Size(514, 24);
            this.trousersCompositeFrame.TabIndex = 3;
            this.trousersComposite.Size = new System.Drawing.Size(514, 20);
            this.trousersComposite.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.trousersCompositeFrame.Controls.Add(this.trousersComposite);
            this.groupBox1.Controls.Add(this.trousersCompositeFrame);
            this.groupBox1.Controls.Add(this.selectNewArms);
            this.groupBox1.Controls.Add(this.selectNewTrousers);
            // armsCompositeFrame
            this.armsCompositeFrame.Name = "armsCompositeFrame";
            this.armsCompositeFrame.Location = new System.Drawing.Point(19, 119);
            this.armsCompositeFrame.Size = new System.Drawing.Size(514, 24);
            this.armsCompositeFrame.TabIndex = 12;
            this.armsComposite.Size = new System.Drawing.Size(514, 20);
            this.armsComposite.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.armsCompositeFrame.Controls.Add(this.armsComposite);
            this.groupBox1.Controls.Add(this.armsCompositeFrame);
            this.groupBox1.Controls.Add(this.label2);
            // shoesCompositeFrame
            this.shoesCompositeFrame.Name = "shoesCompositeFrame";
            this.shoesCompositeFrame.Location = new System.Drawing.Point(19, 197);
            this.shoesCompositeFrame.Size = new System.Drawing.Size(514, 24);
            this.shoesCompositeFrame.TabIndex = 6;
            this.shoesComposite.Size = new System.Drawing.Size(514, 20);
            this.shoesComposite.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.shoesCompositeFrame.Controls.Add(this.shoesComposite);
            this.groupBox1.Controls.Add(this.shoesCompositeFrame);
            this.groupBox1.Controls.Add(this.selectNewHead);
            this.groupBox1.Controls.Add(this.selectNewShoes);
            // headCompositeFrame
            this.headCompositeFrame.Name = "headCompositeFrame";
            this.headCompositeFrame.Location = new System.Drawing.Point(19, 41);
            this.headCompositeFrame.Size = new System.Drawing.Size(514, 24);
            this.headCompositeFrame.TabIndex = 9;
            this.headComposite.Size = new System.Drawing.Size(514, 20);
            this.headComposite.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.headCompositeFrame.Controls.Add(this.headComposite);
            this.groupBox1.Controls.Add(this.headCompositeFrame);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Location = new System.Drawing.Point(12, 75);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(654, 280);
            this.groupBox1.TabIndex = 18;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Composites";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.editAssetTypes);
            this.groupBox2.Controls.Add(this.label15);
            // foleyFootwearFrame
            this.foleyFootwearFrame.Name = "foleyFootwearFrame";
            this.foleyFootwearFrame.Location = new System.Drawing.Point(331, 200);
            this.foleyFootwearFrame.Size = new System.Drawing.Size(302, 25);
            this.foleyFootwearFrame.TabIndex = 34;
            this.foleyFootwear.Size = new System.Drawing.Size(302, 21);
            this.foleyFootwearFrame.Controls.Add(this.foleyFootwear);
            this.groupBox2.Controls.Add(this.foleyFootwearFrame);
            this.groupBox2.Controls.Add(this.label14);
            // foleyLegFrame
            this.foleyLegFrame.Name = "foleyLegFrame";
            this.foleyLegFrame.Location = new System.Drawing.Point(19, 200);
            this.foleyLegFrame.Size = new System.Drawing.Size(302, 25);
            this.foleyLegFrame.TabIndex = 32;
            this.foleyLeg.Size = new System.Drawing.Size(302, 21);
            this.foleyLegFrame.Controls.Add(this.foleyLeg);
            this.groupBox2.Controls.Add(this.foleyLegFrame);
            this.groupBox2.Controls.Add(this.label13);
            // buildAttrFrame
            this.buildAttrFrame.Name = "buildAttrFrame";
            this.buildAttrFrame.Location = new System.Drawing.Point(19, 160);
            this.buildAttrFrame.Size = new System.Drawing.Size(302, 25);
            this.buildAttrFrame.TabIndex = 30;
            this.buildAttr.Size = new System.Drawing.Size(302, 21);
            this.buildAttrFrame.Controls.Add(this.buildAttr);
            this.groupBox2.Controls.Add(this.buildAttrFrame);
            this.groupBox2.Controls.Add(this.label12);
            // foleyTorsoFrame
            this.foleyTorsoFrame.Name = "foleyTorsoFrame";
            this.foleyTorsoFrame.Location = new System.Drawing.Point(331, 160);
            this.foleyTorsoFrame.Size = new System.Drawing.Size(302, 25);
            this.foleyTorsoFrame.TabIndex = 28;
            this.foleyTorso.Size = new System.Drawing.Size(302, 21);
            this.foleyTorsoFrame.Controls.Add(this.foleyTorso);
            this.groupBox2.Controls.Add(this.foleyTorsoFrame);
            this.groupBox2.Controls.Add(this.label11);
            // ethnicityAttrFrame
            this.ethnicityAttrFrame.Name = "ethnicityAttrFrame";
            this.ethnicityAttrFrame.Location = new System.Drawing.Point(331, 120);
            this.ethnicityAttrFrame.Size = new System.Drawing.Size(302, 25);
            this.ethnicityAttrFrame.TabIndex = 26;
            this.ethnicityAttr.Size = new System.Drawing.Size(302, 21);
            this.ethnicityAttrFrame.Controls.Add(this.ethnicityAttr);
            this.groupBox2.Controls.Add(this.ethnicityAttrFrame);
            this.groupBox2.Controls.Add(this.label10);
            // genderAttrFrame
            this.genderAttrFrame.Name = "genderAttrFrame";
            this.genderAttrFrame.Location = new System.Drawing.Point(19, 120);
            this.genderAttrFrame.Size = new System.Drawing.Size(302, 25);
            this.genderAttrFrame.TabIndex = 24;
            this.genderAttr.Size = new System.Drawing.Size(302, 21);
            this.genderAttrFrame.Controls.Add(this.genderAttr);
            this.groupBox2.Controls.Add(this.genderAttrFrame);
            this.groupBox2.Controls.Add(this.label9);
            // voiceActorFrame
            this.voiceActorFrame.Name = "voiceActorFrame";
            this.voiceActorFrame.Location = new System.Drawing.Point(331, 80);
            this.voiceActorFrame.Size = new System.Drawing.Size(302, 25);
            this.voiceActorFrame.TabIndex = 22;
            this.voiceActor.Size = new System.Drawing.Size(302, 21);
            this.voiceActorFrame.Controls.Add(this.voiceActor);
            this.groupBox2.Controls.Add(this.voiceActorFrame);
            // genderFrame
            this.genderFrame.Name = "genderFrame";
            this.genderFrame.Location = new System.Drawing.Point(481, 40);
            this.genderFrame.Size = new System.Drawing.Size(152, 25);
            this.genderFrame.TabIndex = 21;
            this.gender.Size = new System.Drawing.Size(152, 21);
            this.genderFrame.Controls.Add(this.gender);
            this.groupBox2.Controls.Add(this.genderFrame);
            this.groupBox2.Controls.Add(this.label8);
            // assetTypeFrame
            this.assetTypeFrame.Name = "assetTypeFrame";
            this.assetTypeFrame.Location = new System.Drawing.Point(19, 80);
            this.assetTypeFrame.Size = new System.Drawing.Size(223, 25);
            this.assetTypeFrame.TabIndex = 19;
            this.assetType.Size = new System.Drawing.Size(223, 21);
            this.assetTypeFrame.Controls.Add(this.assetType);
            this.groupBox2.Controls.Add(this.assetTypeFrame);
            this.groupBox2.Controls.Add(this.label7);
            // bodyTypesFrame
            this.bodyTypesFrame.Name = "bodyTypesFrame";
            this.bodyTypesFrame.Location = new System.Drawing.Point(19, 40);
            this.bodyTypesFrame.Size = new System.Drawing.Size(456, 25);
            this.bodyTypesFrame.TabIndex = 12;
            this.bodyTypes.Size = new System.Drawing.Size(456, 21);
            this.bodyTypesFrame.Controls.Add(this.bodyTypes);
            this.groupBox2.Controls.Add(this.bodyTypesFrame);
            this.groupBox2.Location = new System.Drawing.Point(12, 361);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(654, 240);
            this.groupBox2.TabIndex = 19;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Metadata";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(331, 186);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(82, 13);
            this.label15.TabIndex = 35;
            this.label15.Text = "Foley: Footwear";
            // 
            // foleyFootwear
            // 
            this.foleyFootwear.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.foleyFootwear.FormattingEnabled = true;
            this.foleyFootwear.Name = "foleyFootwear";
            this.foleyFootwear.SelectedIndexChanged += new System.EventHandler(this.foleyFootwear_SelectedIndexChanged);
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(19, 186);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(56, 13);
            this.label14.TabIndex = 33;
            this.label14.Text = "Foley: Leg";
            // 
            // foleyLeg
            // 
            this.foleyLeg.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.foleyLeg.FormattingEnabled = true;
            this.foleyLeg.Name = "foleyLeg";
            this.foleyLeg.SelectedIndexChanged += new System.EventHandler(this.foleyLeg_SelectedIndexChanged);
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(19, 146);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(30, 13);
            this.label13.TabIndex = 31;
            this.label13.Text = "Build";
            // 
            // buildAttr
            // 
            this.buildAttr.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.buildAttr.FormattingEnabled = true;
            this.buildAttr.Name = "buildAttr";
            this.buildAttr.SelectedIndexChanged += new System.EventHandler(this.buildAttr_SelectedIndexChanged);
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(331, 146);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(65, 13);
            this.label12.TabIndex = 29;
            this.label12.Text = "Foley: Torso";
            // 
            // foleyTorso
            // 
            this.foleyTorso.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.foleyTorso.FormattingEnabled = true;
            this.foleyTorso.Name = "foleyTorso";
            this.foleyTorso.SelectedIndexChanged += new System.EventHandler(this.foleyTorso_SelectedIndexChanged);
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(331, 106);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(47, 13);
            this.label11.TabIndex = 27;
            this.label11.Text = "Ethnicity";
            // 
            // ethnicityAttr
            // 
            this.ethnicityAttr.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.ethnicityAttr.FormattingEnabled = true;
            this.ethnicityAttr.Name = "ethnicityAttr";
            this.ethnicityAttr.SelectedIndexChanged += new System.EventHandler(this.ethnicityAttr_SelectedIndexChanged);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(19, 106);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(42, 13);
            this.label10.TabIndex = 25;
            this.label10.Text = "Gender";
            // 
            // genderAttr
            // 
            this.genderAttr.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.genderAttr.FormattingEnabled = true;
            this.genderAttr.Name = "genderAttr";
            this.genderAttr.SelectedIndexChanged += new System.EventHandler(this.genderAttr_SelectedIndexChanged);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(331, 66);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(62, 13);
            this.label9.TabIndex = 23;
            this.label9.Text = "Voice Actor";
            // 
            // voiceActor
            // 
            this.voiceActor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.voiceActor.FormattingEnabled = true;
            this.voiceActor.Name = "voiceActor";
            this.voiceActor.SelectedIndexChanged += new System.EventHandler(this.voiceActor_SelectedIndexChanged);
            // 
            // gender
            // 
            this.gender.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.gender.FormattingEnabled = true;
            this.gender.Name = "gender";
            this.gender.SelectedIndexChanged += new System.EventHandler(this.gender_SelectedIndexChanged);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(19, 66);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(60, 13);
            this.label8.TabIndex = 20;
            this.label8.Text = "Asset Type";
            // 
            // assetType
            // 
            this.assetType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.assetType.FormattingEnabled = true;
            this.assetType.Name = "assetType";
            this.assetType.SelectedIndexChanged += new System.EventHandler(this.shirtDecal_SelectedIndexChanged);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(19, 26);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(49, 13);
            this.label7.TabIndex = 18;
            this.label7.Text = "Skeleton";
            // 
            // bodyTypes
            // 
            this.bodyTypes.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.bodyTypes.FormattingEnabled = true;
            this.bodyTypes.Name = "bodyTypes";
            this.bodyTypes.SelectedIndexChanged += new System.EventHandler(this.bodyTypes_SelectedIndexChanged);
            // 
            // characterInstances
            // 
            this.characterInstances.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.characterInstances.FormattingEnabled = true;
            this.characterInstances.Name = "characterInstances";
            this.characterInstances.SelectedIndexChanged += new System.EventHandler(this.characterInstances_SelectedIndexChanged);
            // 
            // addNewCharacter
            // 
            this.addNewCharacter.Location = new System.Drawing.Point(539, 46);
            this.addNewCharacter.Name = "addNewCharacter";
            this.addNewCharacter.Size = new System.Drawing.Size(127, 23);
            this.addNewCharacter.TabIndex = 23;
            this.addNewCharacter.Text = "Add New";
            this.toolTip1.SetToolTip(this.addNewCharacter, "Add a new Character instance to define NPC components for. Please note: this only" +
        " applies to human NPCs, not story characters or the Alien, which are configured " +
        "differently.");
            this.addNewCharacter.UseVisualStyleBackColor = true;
            this.addNewCharacter.Click += new System.EventHandler(this.addNewCharacter_Click);
            // 
            // editAssetTypes
            // 
            this.editAssetTypes.Location = new System.Drawing.Point(248, 81);
            this.editAssetTypes.Name = "editAssetTypes";
            this.editAssetTypes.Size = new System.Drawing.Size(77, 23);
            this.editAssetTypes.TabIndex = 18;
            this.editAssetTypes.Text = "Edit";
            this.editAssetTypes.UseVisualStyleBackColor = true;
            this.editAssetTypes.Click += new System.EventHandler(this.editAssetTypes_Click);
            // 
            // CharacterEditor
            // 
            // 
            // _titleBar
            // 
            this._titleBar.Dock = System.Windows.Forms.DockStyle.Top;
            this._titleBar.Name = "_titleBar";
            this._titleBar.Size = new System.Drawing.Size(678, 36);
            this._titleBar.TabStop = false;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(678, 611);
            this.Controls.Add(this.addNewCharacter);
            // characterInstancesFrame
            this.characterInstancesFrame.Name = "characterInstancesFrame";
            this.characterInstancesFrame.Location = new System.Drawing.Point(12, 46);
            this.characterInstancesFrame.Size = new System.Drawing.Size(521, 25);
            this.characterInstancesFrame.TabIndex = 15;
            this.characterInstances.Size = new System.Drawing.Size(521, 21);
            this.characterInstancesFrame.Controls.Add(this.characterInstances);
            this.Controls.Add(this.characterInstancesFrame);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this._titleBar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = global::OpenCAGE.SharedFormIcon.Icon;
            this.MaximizeBox = false;
            this.Name = "CharacterEditor";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Character Editor";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.shirtCompositeFrame.ResumeLayout(false);
            this.shirtCompositeFrame.PerformLayout();
            this.trousersCompositeFrame.ResumeLayout(false);
            this.trousersCompositeFrame.PerformLayout();
            this.shoesCompositeFrame.ResumeLayout(false);
            this.shoesCompositeFrame.PerformLayout();
            this.headCompositeFrame.ResumeLayout(false);
            this.headCompositeFrame.PerformLayout();
            this.armsCompositeFrame.ResumeLayout(false);
            this.armsCompositeFrame.PerformLayout();
            this.collisionCompositeFrame.ResumeLayout(false);
            this.collisionCompositeFrame.PerformLayout();
            this.foleyFootwearFrame.ResumeLayout(false);
            this.foleyFootwearFrame.PerformLayout();
            this.foleyLegFrame.ResumeLayout(false);
            this.foleyLegFrame.PerformLayout();
            this.buildAttrFrame.ResumeLayout(false);
            this.buildAttrFrame.PerformLayout();
            this.foleyTorsoFrame.ResumeLayout(false);
            this.foleyTorsoFrame.PerformLayout();
            this.ethnicityAttrFrame.ResumeLayout(false);
            this.ethnicityAttrFrame.PerformLayout();
            this.genderAttrFrame.ResumeLayout(false);
            this.genderAttrFrame.PerformLayout();
            this.voiceActorFrame.ResumeLayout(false);
            this.voiceActorFrame.PerformLayout();
            this.genderFrame.ResumeLayout(false);
            this.genderFrame.PerformLayout();
            this.assetTypeFrame.ResumeLayout(false);
            this.assetTypeFrame.PerformLayout();
            this.bodyTypesFrame.ResumeLayout(false);
            this.bodyTypesFrame.PerformLayout();
            this.characterInstancesFrame.ResumeLayout(false);
            this.characterInstancesFrame.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private OpenCAGE.Theming.OCTitleBar _titleBar;
        private OpenCAGE.Theming.OCInputFrame shirtCompositeFrame;
        private OpenCAGE.Theming.OCInputFrame trousersCompositeFrame;
        private OpenCAGE.Theming.OCInputFrame shoesCompositeFrame;
        private OpenCAGE.Theming.OCInputFrame headCompositeFrame;
        private OpenCAGE.Theming.OCInputFrame armsCompositeFrame;
        private OpenCAGE.Theming.OCInputFrame collisionCompositeFrame;
        private OpenCAGE.Theming.OCInputFrame foleyFootwearFrame;
        private OpenCAGE.Theming.OCInputFrame foleyLegFrame;
        private OpenCAGE.Theming.OCInputFrame buildAttrFrame;
        private OpenCAGE.Theming.OCInputFrame foleyTorsoFrame;
        private OpenCAGE.Theming.OCInputFrame ethnicityAttrFrame;
        private OpenCAGE.Theming.OCInputFrame genderAttrFrame;
        private OpenCAGE.Theming.OCInputFrame voiceActorFrame;
        private OpenCAGE.Theming.OCInputFrame genderFrame;
        private OpenCAGE.Theming.OCInputFrame assetTypeFrame;
        private OpenCAGE.Theming.OCInputFrame bodyTypesFrame;
        private OpenCAGE.Theming.OCInputFrame characterInstancesFrame;

        private System.Windows.Forms.TextBox shirtComposite;
        private OpenCAGE.Theming.OCButton selectNewShirt;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private OpenCAGE.Theming.OCButton selectNewTrousers;
        private System.Windows.Forms.TextBox trousersComposite;
        private System.Windows.Forms.Label label3;
        private OpenCAGE.Theming.OCButton selectNewShoes;
        private System.Windows.Forms.TextBox shoesComposite;
        private System.Windows.Forms.Label label4;
        private OpenCAGE.Theming.OCButton selectNewHead;
        private System.Windows.Forms.TextBox headComposite;
        private System.Windows.Forms.Label label5;
        private OpenCAGE.Theming.OCButton selectNewArms;
        private System.Windows.Forms.TextBox armsComposite;
        private System.Windows.Forms.Label label6;
        private OpenCAGE.Theming.OCButton selectNewCollision;
        private System.Windows.Forms.TextBox collisionComposite;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private OpenCAGE.Theming.OCComboBox bodyTypes;
        private OpenCAGE.Theming.OCComboBox characterInstances;
        private OpenCAGE.Theming.OCButton addNewCharacter;
        private System.Windows.Forms.ToolTip toolTip1;
        private System.Windows.Forms.Label label8;
        private OpenCAGE.Theming.OCComboBox assetType;
        private System.Windows.Forms.Label label7;
        private OpenCAGE.Theming.OCComboBox gender;
        private System.Windows.Forms.Label label14;
        private OpenCAGE.Theming.OCComboBox foleyLeg;
        private System.Windows.Forms.Label label13;
        private OpenCAGE.Theming.OCComboBox buildAttr;
        private System.Windows.Forms.Label label12;
        private OpenCAGE.Theming.OCComboBox foleyTorso;
        private System.Windows.Forms.Label label11;
        private OpenCAGE.Theming.OCComboBox ethnicityAttr;
        private System.Windows.Forms.Label label10;
        private OpenCAGE.Theming.OCComboBox genderAttr;
        private System.Windows.Forms.Label label9;
        private OpenCAGE.Theming.OCComboBox voiceActor;
        private System.Windows.Forms.Label label15;
        private OpenCAGE.Theming.OCComboBox foleyFootwear;
        private OpenCAGE.Theming.OCButton editAssetTypes;
    }
}
