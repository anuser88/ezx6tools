using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ezx6tools
{
    public partial class Updater : Form
    {
        public Updater(bool update)
        {
            InitializeComponent();
            update_ = update;
        }

        private static bool update_;

        private static bool done = false;

        private static readonly HttpClient client = new();

        private void Updater_Load(object sender, EventArgs e)
        {
            if (update_)
            {
                InstallBtn_Click(sender, e);
            }
        }

        private async Task UpdateApp()
        {
            StatusLbl.Text = "Downloading the program...";
            await DownloadUpdate();
            StatusLbl.Text = "Installing/Updating the program...";
            Program.KillInstances();
            string dir = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "ezx6tools"
            );
            Directory.CreateDirectory(dir);
            string src = Path.Combine(dir, "ezx6tools_new.exe");
            string dest = Path.Combine(dir, "ezx6tools.exe");
            File.Move(src, dest, true);
            done = true;
            InstallBtn.Visible = true;
            StatusLbl.Text = "The program is installed/updated.";
            InstallBtn.Text = "Launch";
            string path = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "ezx6tools",
                "ezx6tools.exe"
            );
            if (update_)
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = path,
                    Arguments = "cleanup",
                    UseShellExecute = true
                });
                Application.Exit();
            }
        }

        private void InstallBtn_Click(object sender, EventArgs e)
        {
            if (done)
            {
                string path = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "ezx6tools",
                    "ezx6tools.exe"
                );
                Process.Start(new ProcessStartInfo
                {
                    FileName = path,
                    UseShellExecute = true
                });
                Application.Exit();
            }
            else
            {
                InstallBtn.Visible = false;
                _ = UpdateApp();
            }
        }
        private static async Task DownloadUpdate()
        {
            string path = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "ezx6tools",
                "ezx6tools_new.exe"
            );
            using var downloadStream = await client.GetStreamAsync("https://github.com/anuser88/ezx6tools/releases/latest/download/ezx6tools.exe");
            using var fileStream = new FileStream(path, FileMode.Create, FileAccess.Write, FileShare.None, 4096, true);
            await downloadStream.CopyToAsync(fileStream);
        }
    }
}
