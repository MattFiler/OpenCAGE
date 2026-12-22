namespace OpenCAGE.DockPanels
{
    partial class EntityList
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(EntityList));
            this.compositeEntityList1 = new Popups.UserControls.CompositeEntityList();
            this.EntityListContextMenu = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.createToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.createParameterToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.createFunctionToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.createInstanceOfCompositeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.createProxyToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.createAliasToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.deleteToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.copyToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.pasteToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.findReferencesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.treatAsColourToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.refactorSeparator = new System.Windows.Forms.ToolStripSeparator();
            this.deinstanceToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.createVariantToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.createCompositeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.triggerSequenceSeparator = new System.Windows.Forms.ToolStripSeparator();
            this.addSelectedToTriggerSequenceToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.removeSelectedFromTriggerSequenceToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.autoAddToTriggerSequenceToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.EntityListContextMenu.SuspendLayout();
            this.SuspendLayout();
            // 
            // compositeEntityList1
            // 
            this.compositeEntityList1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.compositeEntityList1.Location = new System.Drawing.Point(0, 0);
            this.compositeEntityList1.Name = "compositeEntityList1";
            this.compositeEntityList1.Size = new System.Drawing.Size(479, 780);
            this.compositeEntityList1.TabIndex = 1;
            // 
            // EntityListContextMenu
            // 
            this.EntityListContextMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.createToolStripMenuItem,
            this.toolStripSeparator1,
            this.deleteToolStripMenuItem,
            this.toolStripSeparator2,
            this.copyToolStripMenuItem,
            this.pasteToolStripMenuItem,
            this.toolStripSeparator3,
            this.findReferencesToolStripMenuItem,
            this.treatAsColourToolStripMenuItem,
            this.refactorSeparator,
            this.deinstanceToolStripMenuItem,
            this.createVariantToolStripMenuItem,
            this.createCompositeToolStripMenuItem,
            this.triggerSequenceSeparator,
            this.addSelectedToTriggerSequenceToolStripMenuItem,
            this.removeSelectedFromTriggerSequenceToolStripMenuItem,
            this.autoAddToTriggerSequenceToolStripMenuItem});
            this.EntityListContextMenu.Name = "EntityListContextMenu";
            this.EntityListContextMenu.Size = new System.Drawing.Size(181, 198);
            this.EntityListContextMenu.Opening += new System.ComponentModel.CancelEventHandler(this.EntityListContextMenu_Opening);
            // 
            // createToolStripMenuItem
            // 
            this.createToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.createParameterToolStripMenuItem,
            this.createFunctionToolStripMenuItem,
            this.createInstanceOfCompositeToolStripMenuItem,
            this.createProxyToolStripMenuItem,
            this.createAliasToolStripMenuItem1});
            this.createToolStripMenuItem.Name = "createToolStripMenuItem";
            this.createToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.createToolStripMenuItem.Text = "Create Entity";
            // 
            // createParameterToolStripMenuItem
            // 
            this.createParameterToolStripMenuItem.Name = "createParameterToolStripMenuItem";
            this.createParameterToolStripMenuItem.Size = new System.Drawing.Size(220, 22);
            this.createParameterToolStripMenuItem.Text = "New Parameter";
            this.createParameterToolStripMenuItem.Click += new System.EventHandler(this.createParameterToolStripMenuItem_Click);
            // 
            // createFunctionToolStripMenuItem
            // 
            this.createFunctionToolStripMenuItem.Name = "createFunctionToolStripMenuItem";
            this.createFunctionToolStripMenuItem.Size = new System.Drawing.Size(220, 22);
            this.createFunctionToolStripMenuItem.Text = "New Function";
            this.createFunctionToolStripMenuItem.Click += new System.EventHandler(this.createFunctionToolStripMenuItem_Click);
            // 
            // createInstanceOfCompositeToolStripMenuItem
            // 
            this.createInstanceOfCompositeToolStripMenuItem.Name = "createInstanceOfCompositeToolStripMenuItem";
            this.createInstanceOfCompositeToolStripMenuItem.Size = new System.Drawing.Size(220, 22);
            this.createInstanceOfCompositeToolStripMenuItem.Text = "New Instance of Composite";
            this.createInstanceOfCompositeToolStripMenuItem.Click += new System.EventHandler(this.createInstanceOfCompositeToolStripMenuItem_Click);
            // 
            // createProxyToolStripMenuItem
            // 
            this.createProxyToolStripMenuItem.Name = "createProxyToolStripMenuItem";
            this.createProxyToolStripMenuItem.Size = new System.Drawing.Size(220, 22);
            this.createProxyToolStripMenuItem.Text = "New Proxy";
            this.createProxyToolStripMenuItem.Click += new System.EventHandler(this.createProxyToolStripMenuItem_Click);
            // 
            // createAliasToolStripMenuItem1
            // 
            this.createAliasToolStripMenuItem1.Name = "createAliasToolStripMenuItem1";
            this.createAliasToolStripMenuItem1.Size = new System.Drawing.Size(220, 22);
            this.createAliasToolStripMenuItem1.Text = "New Alias";
            this.createAliasToolStripMenuItem1.Click += new System.EventHandler(this.createAliasToolStripMenuItem1_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(177, 6);
            // 
            // deleteToolStripMenuItem
            // 
            this.deleteToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("deleteToolStripMenuItem.Image")));
            this.deleteToolStripMenuItem.Name = "deleteToolStripMenuItem";
            this.deleteToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.deleteToolStripMenuItem.Text = "Delete";
            this.deleteToolStripMenuItem.Click += new System.EventHandler(this.deleteToolStripMenuItem_Click);
            //
            // toolStripSeparator2
            //
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(177, 6);
            //
            // copyToolStripMenuItem
            //
            this.copyToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("duplicateToolStripMenuItem.Image")));
            this.copyToolStripMenuItem.Name = "copyToolStripMenuItem";
            this.copyToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.copyToolStripMenuItem.Text = "Copy";
            this.copyToolStripMenuItem.Click += new System.EventHandler(this.copyToolStripMenuItem_Click);
            //
            // pasteToolStripMenuItem
            //
            this.pasteToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("duplicateToolStripMenuItem.Image")));
            this.pasteToolStripMenuItem.Name = "pasteToolStripMenuItem";
            this.pasteToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.pasteToolStripMenuItem.Text = "Paste";
            this.pasteToolStripMenuItem.Click += new System.EventHandler(this.pasteToolStripMenuItem_Click);
            //
            // toolStripSeparator3
            // 
            this.toolStripSeparator3.Name = "toolStripSeparator3";
            this.toolStripSeparator3.Size = new System.Drawing.Size(177, 6);
            // 
            // findReferencesToolStripMenuItem
            // 
            this.findReferencesToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("findReferencesToolStripMenuItem.Image")));
            this.findReferencesToolStripMenuItem.Name = "findReferencesToolStripMenuItem";
            this.findReferencesToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.findReferencesToolStripMenuItem.Text = "Find References";
            this.findReferencesToolStripMenuItem.Click += new System.EventHandler(this.findReferencesToolStripMenuItem_Click);
            //
            // treatAsColourToolStripMenuItem
            //
            this.treatAsColourToolStripMenuItem.Name = "treatAsColourToolStripMenuItem";
            this.treatAsColourToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.treatAsColourToolStripMenuItem.Text = "Treat As Colour";
            this.treatAsColourToolStripMenuItem.Click += new System.EventHandler(this.treatAsColourToolStripMenuItem_Click);
            //
            // refactorSeparator
            // 
            this.refactorSeparator.Name = "refactorSeparator";
            this.refactorSeparator.Size = new System.Drawing.Size(177, 6);
            // 
            // deinstanceToolStripMenuItem
            // 
            this.deinstanceToolStripMenuItem.Name = "deinstanceToolStripMenuItem";
            this.deinstanceToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.deinstanceToolStripMenuItem.Text = "De-instance Composite Instance";
            this.deinstanceToolStripMenuItem.ToolTipText = "Pulls this instance's contents out into the composite you're editing, and removes the instance.";
            this.deinstanceToolStripMenuItem.Click += new System.EventHandler(this.deinstanceToolStripMenuItem_Click);
            //
            // createVariantToolStripMenuItem
            //
            this.createVariantToolStripMenuItem.Name = "createVariantToolStripMenuItem";
            this.createVariantToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.createVariantToolStripMenuItem.Text = "Create Composite Variant...";
            this.createVariantToolStripMenuItem.ToolTipText = "Copies the composite this instance places and switches the instance to the copy, so changes to it affect only this instance.";
            this.createVariantToolStripMenuItem.Click += new System.EventHandler(this.createVariantToolStripMenuItem_Click);
            //
            // createCompositeToolStripMenuItem
            // 
            this.createCompositeToolStripMenuItem.Name = "createCompositeToolStripMenuItem";
            this.createCompositeToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.createCompositeToolStripMenuItem.Text = "Create Composite From Selected...";
            this.createCompositeToolStripMenuItem.ToolTipText = "Moves the selected entities into a new composite, and puts an instance of it where they were.";
            this.createCompositeToolStripMenuItem.Click += new System.EventHandler(this.createCompositeToolStripMenuItem_Click);
            // 
            // triggerSequenceSeparator
            // 
            this.triggerSequenceSeparator.Name = "triggerSequenceSeparator";
            this.triggerSequenceSeparator.Size = new System.Drawing.Size(177, 6);
            // 
            // addSelectedToTriggerSequenceToolStripMenuItem
            // 
            this.addSelectedToTriggerSequenceToolStripMenuItem.Name = "addSelectedToTriggerSequenceToolStripMenuItem";
            this.addSelectedToTriggerSequenceToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.addSelectedToTriggerSequenceToolStripMenuItem.Text = "Add Selected To TriggerSequence";
            this.addSelectedToTriggerSequenceToolStripMenuItem.Click += new System.EventHandler(this.addSelectedToTriggerSequenceToolStripMenuItem_Click);
            // 
            // removeSelectedFromTriggerSequenceToolStripMenuItem
            // 
            this.removeSelectedFromTriggerSequenceToolStripMenuItem.Name = "removeSelectedFromTriggerSequenceToolStripMenuItem";
            this.removeSelectedFromTriggerSequenceToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.removeSelectedFromTriggerSequenceToolStripMenuItem.Text = "Remove Selected From TriggerSequence";
            this.removeSelectedFromTriggerSequenceToolStripMenuItem.Click += new System.EventHandler(this.removeSelectedFromTriggerSequenceToolStripMenuItem_Click);
            // 
            // autoAddToTriggerSequenceToolStripMenuItem
            // 
            this.autoAddToTriggerSequenceToolStripMenuItem.Name = "autoAddToTriggerSequenceToolStripMenuItem";
            this.autoAddToTriggerSequenceToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.autoAddToTriggerSequenceToolStripMenuItem.Text = "Auto-add New Entities To TriggerSequence";
            this.autoAddToTriggerSequenceToolStripMenuItem.ToolTipText = "Add every composite instance, model, light and other placeable entity created from" +
    " now on - here, or in a composite stepped into from here - to this TriggerSequence." +
    " Click again to stop.";
            this.autoAddToTriggerSequenceToolStripMenuItem.Click += new System.EventHandler(this.autoAddToTriggerSequenceToolStripMenuItem_Click);
            //
            // EntityList
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(479, 780);
            this.CloseButton = false;
            this.CloseButtonVisible = false;
            this.Controls.Add(this.compositeEntityList1);
            this.Icon = global::OpenCAGE.SharedFormIcon.Icon;
            this.DockAreas = WeifenLuo.WinFormsUI.Docking.DockAreas.Float | WeifenLuo.WinFormsUI.Docking.DockAreas.DockLeft | WeifenLuo.WinFormsUI.Docking.DockAreas.DockRight | WeifenLuo.WinFormsUI.Docking.DockAreas.DockTop | WeifenLuo.WinFormsUI.Docking.DockAreas.DockBottom;
            this.Name = "EntityList";
            this.ShowHint = WeifenLuo.WinFormsUI.Docking.DockState.DockLeft;
            this.Text = "Entities";
            this.EntityListContextMenu.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private Popups.UserControls.CompositeEntityList compositeEntityList1;
        private System.Windows.Forms.ContextMenuStrip EntityListContextMenu;
        private System.Windows.Forms.ToolStripMenuItem createToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem createParameterToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem createFunctionToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem createInstanceOfCompositeToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem createProxyToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem createAliasToolStripMenuItem1;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem deleteToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripMenuItem copyToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem pasteToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
        private System.Windows.Forms.ToolStripMenuItem findReferencesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem treatAsColourToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator refactorSeparator;
        private System.Windows.Forms.ToolStripMenuItem deinstanceToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem createVariantToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem createCompositeToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator triggerSequenceSeparator;
        private System.Windows.Forms.ToolStripMenuItem addSelectedToTriggerSequenceToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem removeSelectedFromTriggerSequenceToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem autoAddToTriggerSequenceToolStripMenuItem;
    }
}

