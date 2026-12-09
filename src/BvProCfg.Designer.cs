namespace ezx6tools
{
    partial class BvProCfg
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(BvProCfg));
            TargetList = new ListView();
            columnHeader1 = new ColumnHeader();
            columnHeader2 = new ColumnHeader();
            Save = new Button();
            Discard = new Button();
            TheLabel = new Label();
            ProjectId = new TextBox();
            LblSi = new Label();
            AddTarget = new Button();
            RemoveTarget = new Button();
            LblSlct = new Label();
            EnableOrDisable = new Button();
            SuspendLayout();
            // 
            // TargetList
            // 
            resources.ApplyResources(TargetList, "TargetList");
            TargetList.Columns.AddRange(new ColumnHeader[] { columnHeader1, columnHeader2 });
            TargetList.Name = "TargetList";
            TargetList.UseCompatibleStateImageBehavior = false;
            TargetList.View = View.Details;
            TargetList.SelectedIndexChanged += TargetList_SelectedIndexChanged;
            // 
            // columnHeader1
            // 
            resources.ApplyResources(columnHeader1, "columnHeader1");
            // 
            // columnHeader2
            // 
            resources.ApplyResources(columnHeader2, "columnHeader2");
            // 
            // Save
            // 
            resources.ApplyResources(Save, "Save");
            Save.Name = "Save";
            Save.UseVisualStyleBackColor = true;
            Save.Click += Save_Click;
            // 
            // Discard
            // 
            resources.ApplyResources(Discard, "Discard");
            Discard.Name = "Discard";
            Discard.UseVisualStyleBackColor = true;
            Discard.Click += Discard_Click;
            // 
            // TheLabel
            // 
            resources.ApplyResources(TheLabel, "TheLabel");
            TheLabel.Name = "TheLabel";
            // 
            // ProjectId
            // 
            resources.ApplyResources(ProjectId, "ProjectId");
            ProjectId.BackColor = SystemColors.Control;
            ProjectId.Name = "ProjectId";
            // 
            // LblSi
            // 
            resources.ApplyResources(LblSi, "LblSi");
            LblSi.Name = "LblSi";
            // 
            // AddTarget
            // 
            resources.ApplyResources(AddTarget, "AddTarget");
            AddTarget.Name = "AddTarget";
            AddTarget.UseVisualStyleBackColor = true;
            AddTarget.Click += AddTarget_Click;
            // 
            // RemoveTarget
            // 
            resources.ApplyResources(RemoveTarget, "RemoveTarget");
            RemoveTarget.Name = "RemoveTarget";
            RemoveTarget.UseVisualStyleBackColor = true;
            RemoveTarget.Click += RemoveTarget_Click;
            // 
            // LblSlct
            // 
            resources.ApplyResources(LblSlct, "LblSlct");
            LblSlct.Name = "LblSlct";
            // 
            // EnableOrDisable
            // 
            resources.ApplyResources(EnableOrDisable, "EnableOrDisable");
            EnableOrDisable.Name = "EnableOrDisable";
            EnableOrDisable.UseVisualStyleBackColor = true;
            EnableOrDisable.Click += EnableOrDisable_Click;
            // 
            // BvProCfg
            // 
            resources.ApplyResources(this, "$this");
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(EnableOrDisable);
            Controls.Add(LblSlct);
            Controls.Add(RemoveTarget);
            Controls.Add(AddTarget);
            Controls.Add(LblSi);
            Controls.Add(ProjectId);
            Controls.Add(TheLabel);
            Controls.Add(Discard);
            Controls.Add(Save);
            Controls.Add(TargetList);
            MaximizeBox = false;
            Name = "BvProCfg";
            FormClosing += BvProCfg_FormClosing;
            FormClosed += BvProCfg_FormClosed;
            Load += BvProCfg_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListView TargetList;
        private ColumnHeader columnHeader1;
        private ColumnHeader columnHeader2;
        private Button Save;
        private Button Discard;
        private Label TheLabel;
        private TextBox ProjectId;
        private Label LblSi;
        private Button AddTarget;
        private Button RemoveTarget;
        private Label LblSlct;
        private Button EnableOrDisable;
    }
}