using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Security.Principal;
using System.Text;
using System.Windows.Forms;

namespace ezx6tools
{
    public partial class Updater : Form
    {
        public Updater(bool update, bool uninstall = false)
        {
            InitializeComponent();
            SiBuLe();
            update_ = update;
            uninstall_ = uninstall;
        }

        private void SiBuLe()
        {
            _ = new Mutex(
                initiallyOwned: true,
                name: "Ezx6t.Tools.Installer.SingleInstance",
                createdNew: out bool createdNew
            );
            if (!createdNew)
            {
                TopMost = false;
                MessageBox.Show(
                    "Another instance of the installer is already running.",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                Environment.Exit(1);
            }
        }

        public static readonly string appDataPath = Path.Combine(
            ActiveUserInfo.GetActiveUserProfilePath(),
            "AppData\\Local"
        );

        private static bool exit_ = false;

        private static bool update_;

        private static bool uninstall_;

        private static readonly bool repair_ = Directory.Exists(Path.Combine(
            appDataPath,
            "ezx6tools"
        ));

        private static bool done = false;

        private static readonly HttpClient client = new();

        private void Updater_Load(object sender, EventArgs e)
        {
            if (update_)
            {
                InstallBtn_Click(sender, e);
                Text = "ezx6tools Updater";
            }
            else if (repair_)
            {
                Text = "ezx6tools Repair";
                TheLabel.Text = "Ezx6tools Repair";
                StatusLbl.Text = "An installation was found. Click \"Repair\" to repair.";
                InstallBtn.Text = "Repair";
            }
            if (uninstall_)
            {
                Text = "ezx6tools Uninstall";
                TheLabel.Text = "Ezx6tools Uninstall";
                StatusLbl.Text = "Click \"Uninstall\" to remove the program from your computer.";
                InstallBtn.Text = "Uninstall";
            }
            else if (update_ || repair_)
            {
                SiBu.Visible = true;
                UninsBtn.Visible = true;
            }
            if (repair_ && !update_)
            {
                LaunchButt.Visible = true;
            }
        }

        private async Task UpdateApp()
        {
            Opacity = 0.7;
            StatusLbl.Text = "Downloading the program...";
            await Program.KillInstances();
            string dir = Path.Combine(
                appDataPath,
                "ezx6tools"
            );
            Directory.CreateDirectory(dir);
            await DownloadUpdate();
            if (update_) StatusLbl.Text = "Updating the program...";
            else if (repair_) StatusLbl.Text = "Repairing the program...";
            else StatusLbl.Text = "Installing the program...";
            string src = Path.Combine(dir, "ezx6tools_new.exe");
            string dest = Path.Combine(dir, "ezx6tools.exe");
            File.Move(src, dest, true);
            ProcessStartInfo psi = new()
            {
                FileName = Environment.ProcessPath,
                Arguments = "schedule",
                UseShellExecute = true,
                WindowStyle = ProcessWindowStyle.Hidden,
                Verb = "runas"
            };
            Process.Start(psi);
            done = true;
            InstallBtn.Visible = true;
            if (repair_)
            {
                StatusLbl.Text = "The program has been repaired.";
            }
            else
            {
                StatusLbl.Text = "The program is installed. Feel free to delete the installer.";
            }
            InstallBtn.Text = "Launch";
            string path = Path.Combine(
                dir,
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
            Opacity = 1;
        }

        private void InstallBtn_Click(object sender, EventArgs e)
        {
            UninsBtn.Visible = false;
            SiBu.Visible = false;
            if (done)
            {
                if (!uninstall_)
                {
                    string path = Path.Combine(
                        appDataPath,
                        "ezx6tools",
                        "ezx6tools.exe"
                    );
                    Process.Start(new ProcessStartInfo
                    {
                        FileName = path,
                        UseShellExecute = true
                    });
                }
                Application.Exit();
            }
            else
            {
                InstallBtn.Visible = false;
                LaunchButt.Visible = false;
                if (uninstall_) _ = Uninstall();
                else _ = UpdateApp();
            }
        }
        private async Task DownloadUpdate()
        {
            string path = Path.Combine(
                appDataPath,
                "ezx6tools",
                "ezx6tools_new.exe"
            );
            string path2 = Path.Combine(
                appDataPath,
                "ezx6tools",
                "ezx6tools.exe"
            );
            await DownloadFile("https://github.com/anuser88/ezx6tools/releases/latest/download/ezx6tools.exe", path, DownloadProgressBar);
            CreateDesktopShortcut(path2);
        }
        private void Updater_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (exit_)
            {
                Application.Exit();
                return;
            }
            if (done && !uninstall_)
            {
                File.Delete(Path.Combine(
                    appDataPath,
                    "ezx6tools",
                    "ezx6tools_new.exe"
                ));
                Application.Exit();
            }
            else
            {
                if (MessageBox.Show(
                    "Exit the installer?",
                    "Confirm",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                ) == DialogResult.Yes)
                {
                    exit_ = true;
                    Application.Exit();
                }
                else e.Cancel = true;
            }
            if (uninstall_)
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = "cmd.exe",
                    Arguments = $"/c taskkill /f /im ezx6tools_unins.exe && timeout /t 2 /nobreak > NUL && del /f /q \"{Environment.ProcessPath}\"",
                    WindowStyle = ProcessWindowStyle.Hidden,
                    CreateNoWindow = true
                });
            }
        }

        public static async Task DownloadFile(string url, string path, ProgressBar? progress = null)
        {
            progress?.Visible = true;
            using var response = await client.GetAsync(
                url,
                HttpCompletionOption.ResponseHeadersRead
            );
            response.EnsureSuccessStatusCode();
            long total = response.Content.Headers.ContentLength ?? -1;
            await using var input = await response.Content.ReadAsStreamAsync();
            await using var output = File.Create(path);
            byte[] buffer = new byte[81920];
            long downloaded = 0;
            int read;
            progress?.Value = 0;
            progress?.Style = total > 0
                ? ProgressBarStyle.Continuous
                : ProgressBarStyle.Marquee;
            while ((read = await input.ReadAsync(buffer)) > 0)
            {
                await output.WriteAsync(buffer.AsMemory(0, read));
                downloaded += read;
                if (total > 0)
                {
                    progress?.Value = (int)(downloaded * 100 / total);
                }
            }
            progress?.Visible = false;
        }

        public async Task Uninstall()
        {
            Opacity = 0.7;
            StatusLbl.Text = "Uninstalling the program...";
            await Program.KillInstances();
            Process.Start(new ProcessStartInfo
            {
                FileName = "schtasks.exe",
                Arguments = $"/delete /tn ezx6tools-svc /f",
                UseShellExecute = false,
                WindowStyle = ProcessWindowStyle.Hidden,
                CreateNoWindow = true
            });
            Directory.Delete(Path.Combine(appDataPath, "ezx6tools"), true);
            File.Delete(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), "ezx6tools.lnk"));
            StatusLbl.Text = "The program has been uninstalled.";
            InstallBtn.Visible = true;
            InstallBtn.Text = "Close";
            done = true;
            exit_ = true;
            Opacity = 1;
        }

        private async void UninsBtn_Click(object sender, EventArgs e)
        {
            done = true;
            Program.Uninstall();
        }

        public static void CreateDesktopShortcut(string path)
        {
            string d = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
            string s = Path.Combine(d, "ezx6tools.lnk");
            IWshRuntimeLibrary.WshShell sh = new();
            IWshRuntimeLibrary.IWshShortcut shortcut = (IWshRuntimeLibrary.IWshShortcut)sh.CreateShortcut(s);
            shortcut.TargetPath = path;
            shortcut.WorkingDirectory = Path.GetDirectoryName(path);
            shortcut.Description = "Tools made by ezx6t.";
            shortcut.Save();
        }

        private void LaunchButt_Click(object sender, EventArgs e)
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = Path.Combine(
                    appDataPath,
                    "ezx6tools",
                    "ezx6tools.exe"
                ),
                UseShellExecute = true
            });
            exit_ = true;
            Application.Exit();
        }
    }
    public static class ActiveUserInfo
    {
        [DllImport("kernel32.dll")]
        private static extern uint WTSGetActiveConsoleSessionId();

        [DllImport("wtsapi32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
        private static extern bool WTSQuerySessionInformation(
            IntPtr hServer,
            uint sessionId,
            WTS_INFO_CLASS wtsInfoClass,
            out IntPtr ppBuffer,
            out uint pBytesReturned);

        [DllImport("wtsapi32.dll")]
        private static extern void WTSFreeMemory(IntPtr pMemory);

        private enum WTS_INFO_CLASS
        {
            WTSUserName = 5,
            WTSDomainName = 7
        }

        public static string GetActiveUserProfilePath()
        {
            uint sessionId = WTSGetActiveConsoleSessionId();
            if (sessionId == 0xFFFFFFFF) return "";

            string username = GetSessionInfo(sessionId, WTS_INFO_CLASS.WTSUserName);
            string domain = GetSessionInfo(sessionId, WTS_INFO_CLASS.WTSDomainName);
            if (string.IsNullOrEmpty(username)) return "";
            try
            {
                var account = new NTAccount(domain, username);
                var sid = (SecurityIdentifier)account.Translate(typeof(SecurityIdentifier));
                string regPath = $@"SOFTWARE\Microsoft\Windows NT\CurrentVersion\ProfileList\{sid.Value}";
                using RegistryKey key = Registry.LocalMachine.OpenSubKey(regPath)!;
                return (string)key?.GetValue("ProfileImagePath")!;
            }
            catch
            {
                return "";
            }
        }

        private static string GetSessionInfo(uint sessionId, WTS_INFO_CLASS infoClass)
        {
            IntPtr buffer = IntPtr.Zero;
            try
            {
                if (WTSQuerySessionInformation(IntPtr.Zero, sessionId, infoClass, out buffer, out uint bytesReturned) && bytesReturned > 1)
                {
                    return Marshal.PtrToStringUni(buffer)!;
                }
            }
            finally
            {
                if (buffer != IntPtr.Zero)
                {
                    WTSFreeMemory(buffer);
                }
            }
            return "";
        }
    }
}
