namespace ezx6tools
{
    partial class Updater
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Updater));
            TheLabel = new Label();
            InstallBtn = new Button();
            StatusLbl = new Label();
            DownloadProgressBar = new ProgressBar();
            UninsBtn = new Button();
            SiBu = new Label();
            LaunchButt = new Button();
            SuspendLayout();
            // 
            // TheLabel
            // 
            TheLabel.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            TheLabel.Location = new Point(12, 9);
            TheLabel.Name = "TheLabel";
            TheLabel.Size = new Size(418, 21);
            TheLabel.TabIndex = 0;
            TheLabel.Text = "Ezx6tools Installer";
            TheLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // InstallBtn
            // 
            InstallBtn.Location = new Point(181, 42);
            InstallBtn.Name = "InstallBtn";
            InstallBtn.Size = new Size(75, 23);
            InstallBtn.TabIndex = 1;
            InstallBtn.Text = "Install";
            InstallBtn.UseVisualStyleBackColor = true;
            InstallBtn.Click += InstallBtn_Click;
            // 
            // StatusLbl
            // 
            StatusLbl.Location = new Point(12, 68);
            StatusLbl.Name = "StatusLbl";
            StatusLbl.Size = new Size(418, 23);
            StatusLbl.TabIndex = 2;
            StatusLbl.Text = "Click \"Install\" to continue.";
            StatusLbl.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // DownloadProgressBar
            // 
            DownloadProgressBar.Location = new Point(12, 42);
            DownloadProgressBar.Name = "DownloadProgressBar";
            DownloadProgressBar.Size = new Size(418, 23);
            DownloadProgressBar.TabIndex = 3;
            DownloadProgressBar.Visible = false;
            // 
            // UninsBtn
            // 
            UninsBtn.Location = new Point(248, 107);
            UninsBtn.Name = "UninsBtn";
            UninsBtn.Size = new Size(75, 23);
            UninsBtn.TabIndex = 4;
            UninsBtn.Text = "Uninstall";
            UninsBtn.UseVisualStyleBackColor = true;
            UninsBtn.Visible = false;
            UninsBtn.Click += UninsBtn_Click;
            // 
            // SiBu
            // 
            SiBu.Location = new Point(12, 111);
            SiBu.Name = "SiBu";
            SiBu.Size = new Size(230, 23);
            SiBu.TabIndex = 5;
            SiBu.Text = "Or if you want to uninstall the program";
            SiBu.Visible = false;
            // 
            // LaunchButt
            // 
            LaunchButt.Location = new Point(346, 107);
            LaunchButt.Name = "LaunchButt";
            LaunchButt.Size = new Size(75, 23);
            LaunchButt.TabIndex = 6;
            LaunchButt.Text = "Launch";
            LaunchButt.UseVisualStyleBackColor = true;
            LaunchButt.Visible = false;
            LaunchButt.Click += LaunchButt_Click;
            // 
            // Updater
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(442, 142);
            Controls.Add(LaunchButt);
            Controls.Add(SiBu);
            Controls.Add(UninsBtn);
            Controls.Add(DownloadProgressBar);
            Controls.Add(StatusLbl);
            Controls.Add(InstallBtn);
            Controls.Add(TheLabel);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            MaximumSize = new Size(458, 181);
            MinimumSize = new Size(458, 181);
            Name = "Updater";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "ezx6tools Installer";
            TopMost = true;
            FormClosing += Updater_FormClosing;
            Load += Updater_Load;
            ResumeLayout(false);
        }

        #endregion

        private Label TheLabel;
        private Button InstallBtn;
        private Label StatusLbl;
        private ProgressBar DownloadProgressBar;
        private Button UninsBtn;
        private Label SiBu;
        private Button LaunchButt;
    }
}