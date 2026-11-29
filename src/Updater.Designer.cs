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
            TheLabel = new Label();
            InstallBtn = new Button();
            StatusLbl = new Label();
            SuspendLayout();
            // 
            // TheLabel
            // 
            TheLabel.AutoSize = true;
            TheLabel.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            TheLabel.Location = new Point(116, 9);
            TheLabel.Name = "TheLabel";
            TheLabel.Size = new Size(218, 21);
            TheLabel.TabIndex = 0;
            TheLabel.Text = "Ezx6tools Installer/Updater";
            // 
            // InstallBtn
            // 
            InstallBtn.Location = new Point(182, 42);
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
            // Updater
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(442, 142);
            Controls.Add(StatusLbl);
            Controls.Add(InstallBtn);
            Controls.Add(TheLabel);
            Name = "Updater";
            Text = "ezx6tools Installer/Updater";
            Load += Updater_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label TheLabel;
        private Button InstallBtn;
        private Label StatusLbl;
    }
}