namespace ezx6tools
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            Lbl0 = new Label();
            BvProCfgBtn = new Button();
            VersionLabel = new Label();
            UpdateBtn = new Button();
            UpdateStat = new Label();
            UninsBtn = new Button();
            CleanBtn = new Button();
            Lbl2 = new LinkLabel();
            Lbl1 = new Label();
            ExeRedirCfgBtn = new Button();
            DesktopShortcutToggle = new CheckBox();
            SuspendLayout();
            // 
            // Lbl0
            // 
            Lbl0.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            Lbl0.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Lbl0.Location = new Point(12, 22);
            Lbl0.Name = "Lbl0";
            Lbl0.Size = new Size(760, 30);
            Lbl0.TabIndex = 0;
            Lbl0.Text = "ezx6tools";
            Lbl0.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // BvProCfgBtn
            // 
            BvProCfgBtn.Location = new Point(238, 86);
            BvProCfgBtn.Name = "BvProCfgBtn";
            BvProCfgBtn.Size = new Size(103, 23);
            BvProCfgBtn.TabIndex = 1;
            BvProCfgBtn.Text = "BvPro Config";
            BvProCfgBtn.UseVisualStyleBackColor = true;
            BvProCfgBtn.Click += BvProCfgBtn_Click;
            // 
            // VersionLabel
            // 
            VersionLabel.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            VersionLabel.Location = new Point(503, 543);
            VersionLabel.Name = "VersionLabel";
            VersionLabel.RightToLeft = RightToLeft.No;
            VersionLabel.Size = new Size(278, 15);
            VersionLabel.TabIndex = 2;
            VersionLabel.TextAlign = ContentAlignment.MiddleRight;
            VersionLabel.Click += VersionLabel_Click;
            // 
            // UpdateBtn
            // 
            UpdateBtn.Enabled = false;
            UpdateBtn.Location = new Point(12, 526);
            UpdateBtn.Name = "UpdateBtn";
            UpdateBtn.Size = new Size(75, 23);
            UpdateBtn.TabIndex = 3;
            UpdateBtn.Text = "Update";
            UpdateBtn.UseVisualStyleBackColor = true;
            UpdateBtn.Click += UpdateBtn_Click;
            // 
            // UpdateStat
            // 
            UpdateStat.AutoSize = true;
            UpdateStat.Location = new Point(93, 530);
            UpdateStat.Name = "UpdateStat";
            UpdateStat.Size = new Size(0, 15);
            UpdateStat.TabIndex = 4;
            // 
            // UninsBtn
            // 
            UninsBtn.Location = new Point(12, 497);
            UninsBtn.Name = "UninsBtn";
            UninsBtn.Size = new Size(75, 23);
            UninsBtn.TabIndex = 5;
            UninsBtn.Text = "Uninstall";
            UninsBtn.UseVisualStyleBackColor = true;
            UninsBtn.Click += UninsBtn_Click;
            // 
            // CleanBtn
            // 
            CleanBtn.Location = new Point(439, 86);
            CleanBtn.Name = "CleanBtn";
            CleanBtn.Size = new Size(104, 23);
            CleanBtn.TabIndex = 6;
            CleanBtn.Text = "Clean PC";
            CleanBtn.UseVisualStyleBackColor = true;
            CleanBtn.Click += CleanBtn_Click;
            // 
            // Lbl2
            // 
            Lbl2.AutoSize = true;
            Lbl2.Location = new Point(401, 52);
            Lbl2.Name = "Lbl2";
            Lbl2.Size = new Size(34, 15);
            Lbl2.TabIndex = 7;
            Lbl2.TabStop = true;
            Lbl2.Text = "ezx6t";
            Lbl2.LinkClicked += Lbl2_LinkClicked;
            // 
            // Lbl1
            // 
            Lbl1.AutoSize = true;
            Lbl1.Location = new Point(342, 52);
            Lbl1.Name = "Lbl1";
            Lbl1.Size = new Size(53, 15);
            Lbl1.TabIndex = 8;
            Lbl1.Text = "made by";
            // 
            // ExeRedirCfgBtn
            // 
            ExeRedirCfgBtn.Location = new Point(238, 130);
            ExeRedirCfgBtn.Name = "ExeRedirCfgBtn";
            ExeRedirCfgBtn.Size = new Size(103, 23);
            ExeRedirCfgBtn.TabIndex = 9;
            ExeRedirCfgBtn.Text = "ExeRedir Config";
            ExeRedirCfgBtn.UseVisualStyleBackColor = true;
            ExeRedirCfgBtn.Click += ExeRedirCfgBtn_Click;
            // 
            // DesktopShortcutToggle
            // 
            DesktopShortcutToggle.AutoSize = true;
            DesktopShortcutToggle.Location = new Point(108, 500);
            DesktopShortcutToggle.Name = "DesktopShortcutToggle";
            DesktopShortcutToggle.Size = new Size(130, 19);
            DesktopShortcutToggle.TabIndex = 10;
            DesktopShortcutToggle.Text = "Shortcut in Desktop";
            DesktopShortcutToggle.UseVisualStyleBackColor = true;
            DesktopShortcutToggle.CheckedChanged += DesktopShortcutToggle_CheckedChanged;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            ClientSize = new Size(784, 561);
            Controls.Add(DesktopShortcutToggle);
            Controls.Add(Lbl0);
            Controls.Add(Lbl1);
            Controls.Add(Lbl2);
            Controls.Add(BvProCfgBtn);
            Controls.Add(CleanBtn);
            Controls.Add(ExeRedirCfgBtn);
            Controls.Add(UninsBtn);
            Controls.Add(UpdateStat);
            Controls.Add(UpdateBtn);
            Controls.Add(VersionLabel);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            MaximumSize = new Size(800, 600);
            MinimumSize = new Size(800, 600);
            Name = "MainForm";
            Text = "ezx6tools";
            FormClosed += MainForm_FormClosed;
            Load += MainForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label Lbl0;
        private Button BvProCfgBtn;
        private Label VersionLabel;
        private Button UpdateBtn;
        private Label UpdateStat;
        private Button UninsBtn;
        private Button CleanBtn;
        private LinkLabel Lbl2;
        private Label Lbl1;
        private Button ExeRedirCfgBtn;
        private CheckBox DesktopShortcutToggle;
    }
}
