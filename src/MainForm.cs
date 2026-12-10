using System.Diagnostics;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ezx6tools
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
#if DEBUG
            DevMode();
#endif
        }

        public static readonly VersionInfo verInfo = GetVersion();

#if RELEASE
        private static int devMode = 7;

        private static readonly HttpClient client = new();
#endif
        private async void MainForm_Load(object sender, EventArgs e)
        {
            VersionLabel.Text = $"v{verInfo.Version}";
#if DEBUG
            UpdateStat.Text = "Cannot update in DEBUG mode.";
            UninsBtn.Visible = false;
#else
            try
            {
                var latestVer = JsonSerializer.Deserialize<VersionInfo>(await client.GetStringAsync("https://github.com/anuser88/ezx6tools/releases/latest/download/version.json"));
                if (latestVer?.Version != verInfo.Version)
                {
                    UpdateBtn.Enabled = true;
                    UpdateStat.Text = $"Update available: v{latestVer?.Version}";
                }
                else
                {
                    UpdateStat.Text = "The program is up to date.";
                }
            }
            catch
            {
                UpdateStat.Text = "Failed to retrieve version info.";
            }
#endif
            DesktopShortcutToggle.Checked = File.Exists(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), "ezx6tools.lnk"));
        }

        private void BvProCfgBtn_Click(object sender, EventArgs e)
        {
            BvProCfg.OpenCfg();
        }
        public static VersionInfo GetVersion()
        {
            var assembly = Assembly.GetExecutingAssembly();
            using Stream stream = assembly.GetManifestResourceStream("version.json")!;
            using StreamReader reader = new(stream!);
            string json = reader.ReadToEnd();
            var versionInfo = JsonSerializer.Deserialize<VersionInfo>(json);
            return versionInfo ?? new VersionInfo();
        }

        private void VersionLabel_Click(object sender, EventArgs e)
        {
#if RELEASE
            if (devMode > 0) devMode--;
            if (devMode == 0) DevMode();
#endif
        }

        private void DevMode()
        {
#if RELEASE
            MessageBox.Show("Developer mode enabled.");
#endif
            UpdateStat.Text = "Developer mode enabled.";
        }

        private void UpdateBtn_Click(object sender, EventArgs e)
        {
            try
            {
                string updater = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "ezx6tools",
                    "updater.exe"
                );
                File.Copy(Environment.ProcessPath!, updater, true);
                Process.Start(new ProcessStartInfo
                {
                    FileName = updater,
                    Arguments = "update",
                    UseShellExecute = true
                });
            }
            catch { }
        }

        private async void MainForm_FormClosed(object sender, FormClosedEventArgs e)
        {
#if DEBUG
            await Program.KillInstances();
#endif
            Application.Exit();
        }

        private void UninsBtn_Click(object sender, EventArgs e)
        {
            Program.Uninstall();
        }

        private async void CleanBtn_Click(object sender, EventArgs e)
        {
            CleanBtn.Enabled = false;
            ProcessStartInfo psi = new()
            {
                FileName = "cmd",
                Arguments = "/c rd /s /q %tmp%",
                UseShellExecute = false,
                CreateNoWindow = true
            };
            Process? proc = Process.Start(psi);
            if (proc != null) await proc.WaitForExitAsync();
            CleanBtn.Enabled = true;
        }

        private void Lbl2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = "https://github.com/anuser88",
                UseShellExecute = true
            });
        }

        private void ExeRedirCfgBtn_Click(object sender, EventArgs e)
        {
            ExeRedirCfg.OpenCfg();
        }

        private void DesktopShortcutToggle_CheckedChanged(object sender, EventArgs e)
        {
            if (DesktopShortcutToggle.Checked)
            {
                Updater.CreateDesktopShortcut(Environment.ProcessPath!);
            }
            else
            {
                File.Delete(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), "ezx6tools.lnk"));
            }
        }
    }
    public class VersionInfo
    {
        [JsonPropertyName("version")]
        public string? Version { get; set; } = "NULL";
    }
}
