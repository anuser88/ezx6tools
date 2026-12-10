namespace ezx6tools
{
    partial class ExeRedirCfg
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ExeRedirCfg));
            ExeList = new ListView();
            ColumnIndex = new ColumnHeader();
            ColumnTarget = new ColumnHeader();
            ColumnExecute = new ColumnHeader();
            Lbl1 = new Label();
            CreateNewBtn = new Button();
            TargetBox = new TextBox();
            Lbl2 = new Label();
            ExecuteBox = new TextBox();
            SelectedLbl = new Label();
            RmTargetBtn = new Button();
            SetBtn = new Button();
            SaveChanges = new Button();
            DiscardChanges = new Button();
            SuspendLayout();
            // 
            // ExeList
            // 
            ExeList.Columns.AddRange(new ColumnHeader[] { ColumnIndex, ColumnTarget, ColumnExecute });
            ExeList.Dock = DockStyle.Bottom;
            ExeList.Location = new Point(0, 146);
            ExeList.Name = "ExeList";
            ExeList.Size = new Size(800, 304);
            ExeList.TabIndex = 0;
            ExeList.UseCompatibleStateImageBehavior = false;
            ExeList.View = View.Details;
            ExeList.Click += ExeList_Click;
            // 
            // ColumnIndex
            // 
            ColumnIndex.Text = "Index";
            ColumnIndex.Width = 41;
            // 
            // ColumnTarget
            // 
            ColumnTarget.Text = "Target";
            ColumnTarget.Width = 250;
            // 
            // ColumnExecute
            // 
            ColumnExecute.Text = "Execute";
            ColumnExecute.Width = 369;
            // 
            // Lbl1
            // 
            Lbl1.AutoSize = true;
            Lbl1.Location = new Point(12, 47);
            Lbl1.Name = "Lbl1";
            Lbl1.Size = new Size(167, 15);
            Lbl1.TabIndex = 1;
            Lbl1.Text = "Target (filename without .exe):";
            // 
            // CreateNewBtn
            // 
            CreateNewBtn.Location = new Point(12, 12);
            CreateNewBtn.Name = "CreateNewBtn";
            CreateNewBtn.Size = new Size(90, 23);
            CreateNewBtn.TabIndex = 2;
            CreateNewBtn.Text = "Create new";
            CreateNewBtn.UseVisualStyleBackColor = true;
            CreateNewBtn.Click += CreateNewBtn_Click;
            // 
            // TargetBox
            // 
            TargetBox.Location = new Point(185, 44);
            TargetBox.Name = "TargetBox";
            TargetBox.Size = new Size(193, 23);
            TargetBox.TabIndex = 3;
            // 
            // Lbl2
            // 
            Lbl2.AutoSize = true;
            Lbl2.Location = new Point(12, 81);
            Lbl2.Name = "Lbl2";
            Lbl2.Size = new Size(51, 15);
            Lbl2.TabIndex = 4;
            Lbl2.Text = "Execute:";
            // 
            // ExecuteBox
            // 
            ExecuteBox.Location = new Point(69, 78);
            ExecuteBox.Name = "ExecuteBox";
            ExecuteBox.Size = new Size(309, 23);
            ExecuteBox.TabIndex = 5;
            // 
            // SelectedLbl
            // 
            SelectedLbl.AutoSize = true;
            SelectedLbl.Location = new Point(12, 114);
            SelectedLbl.Name = "SelectedLbl";
            SelectedLbl.Size = new Size(106, 15);
            SelectedLbl.TabIndex = 6;
            SelectedLbl.Text = "No target selected.";
            // 
            // RmTargetBtn
            // 
            RmTargetBtn.Enabled = false;
            RmTargetBtn.Location = new Point(118, 12);
            RmTargetBtn.Name = "RmTargetBtn";
            RmTargetBtn.Size = new Size(79, 23);
            RmTargetBtn.TabIndex = 7;
            RmTargetBtn.Text = "Remove";
            RmTargetBtn.UseVisualStyleBackColor = true;
            RmTargetBtn.Click += RmTargetBtn_Click;
            // 
            // SetBtn
            // 
            SetBtn.Location = new Point(393, 62);
            SetBtn.Name = "SetBtn";
            SetBtn.Size = new Size(39, 23);
            SetBtn.TabIndex = 8;
            SetBtn.Text = "Set";
            SetBtn.UseVisualStyleBackColor = true;
            SetBtn.Click += SetBtn_Click;
            // 
            // SaveChanges
            // 
            SaveChanges.Enabled = false;
            SaveChanges.Location = new Point(497, 44);
            SaveChanges.Name = "SaveChanges";
            SaveChanges.Size = new Size(117, 23);
            SaveChanges.TabIndex = 9;
            SaveChanges.Text = "Save Changes";
            SaveChanges.UseVisualStyleBackColor = true;
            SaveChanges.Click += SaveChanges_Click;
            // 
            // DiscardChanges
            // 
            DiscardChanges.Enabled = false;
            DiscardChanges.Location = new Point(497, 78);
            DiscardChanges.Name = "DiscardChanges";
            DiscardChanges.Size = new Size(117, 23);
            DiscardChanges.TabIndex = 10;
            DiscardChanges.Text = "Discard Changes";
            DiscardChanges.UseVisualStyleBackColor = true;
            DiscardChanges.Click += DiscardChanges_Click;
            // 
            // ExeRedirCfg
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(DiscardChanges);
            Controls.Add(SaveChanges);
            Controls.Add(SetBtn);
            Controls.Add(RmTargetBtn);
            Controls.Add(SelectedLbl);
            Controls.Add(ExecuteBox);
            Controls.Add(Lbl2);
            Controls.Add(TargetBox);
            Controls.Add(CreateNewBtn);
            Controls.Add(Lbl1);
            Controls.Add(ExeList);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            MaximumSize = new Size(816, 489);
            MinimumSize = new Size(816, 489);
            Name = "ExeRedirCfg";
            Text = "ExeRedir Config";
            FormClosing += ExeRedirCfg_FormClosing;
            FormClosed += ExeRedirCfg_FormClosed;
            Load += ExeRedirCfg_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListView ExeList;
        private ColumnHeader ColumnIndex;
        private ColumnHeader ColumnTarget;
        private ColumnHeader ColumnExecute;
        private Label Lbl1;
        private Button CreateNewBtn;
        private TextBox TargetBox;
        private Label Lbl2;
        private TextBox ExecuteBox;
        private Label SelectedLbl;
        private Button RmTargetBtn;
        private Button SetBtn;
        private Button SaveChanges;
        private Button DiscardChanges;
    }
}