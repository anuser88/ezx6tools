using System.Diagnostics;

namespace ezx6tools
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        private static async Task Main(string[] args)
        {
            if (args.Length == 0)
            {
                if (InstalledCorrectly())
                {
                    _ = Checks();
                    ApplicationConfiguration.Initialize();
                    Application.Run(new MainForm());
                }
                else
                {
                    ApplicationConfiguration.Initialize();
                    Application.Run(new Updater(false));
                }
            }
            else
            {
                if (args[0] == "svc1")
                {
                    await Svc1.Run();
                }
                if (args[0] == "update")
                {
                    ApplicationConfiguration.Initialize();
                    Application.Run(new Updater(true));
                }
                if (args[0] == "cleanup")
                {
                    try
                    {
                        string path = Path.Combine(
                            Updater.appDataPath,
                            "ezx6tools",
                            "updater.exe"
                        );
                        KillInstances();
                        File.Delete(path);
                    }
                    catch { }
                    _ = Checks();
                    ApplicationConfiguration.Initialize();
                    Application.Run(new MainForm());
                }
                if (args[0] == "uninstall")
                {
                    ApplicationConfiguration.Initialize();
                    Application.Run(new Updater(false, true));
                }
            }
        }
        private static async Task Checks()
        {
#if DEBUG
            ProcessStartInfo psi;
#else
            bool svc1TaskNotExists;
            var psi = new ProcessStartInfo
            {
                FileName = "schtasks.exe",
                Arguments = "/query /tn ezx6tools-svc1",
                RedirectStandardOutput = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };
            using (Process? process = Process.Start(psi))
            {
                await process?.WaitForExitAsync()!;
                svc1TaskNotExists = process?.ExitCode == 1;
            }
            if (svc1TaskNotExists)
            {
                psi = new ProcessStartInfo
                {
                    FileName = "schtasks.exe",
                    Arguments = $"/create /tn ezx6tools-svc1 /tr \"{Path.Join(Updater.appDataPath, "ezx6tools", "ezx6tools.exe")} svc1\" /sc onlogon /f",
                    UseShellExecute = true,
                    WindowStyle = ProcessWindowStyle.Hidden,
                    Verb = "runas"
                };
                Process.Start(psi);
            }
#endif
            Directory.CreateDirectory(Path.Join(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ezx6tools"));
            psi = new ProcessStartInfo
            {
                FileName = Environment.ProcessPath,
                Arguments = "svc1",
                UseShellExecute = true
            };
            Process.Start(psi);
        }
        private static bool InstalledCorrectly()
        {
#if DEBUG
            return true;
#else
            string path = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "ezx6tools",
                "ezx6tools.exe"
            );

            return string.Equals(
                Environment.ProcessPath,
                path,
                StringComparison.OrdinalIgnoreCase
            );
#endif
        }
        public static void KillInstances()
        {
            string name = "ezx6tools";
            foreach (var p in Process.GetProcessesByName(name))
            {
                if (p.Id != Environment.ProcessId)
                    p.Kill();
            }
        }
        public static void Uninstall()
        {
            try
            {
                string uninstaller = Path.Combine(
                    Path.GetTempPath(),
                    "ezx6tools_unins.exe"
                );
                File.Copy(Environment.ProcessPath!, uninstaller, true);
                Process.Start(new ProcessStartInfo
                {
                    FileName = uninstaller,
                    Arguments = "uninstall",
                    UseShellExecute = true,
                    Verb = "runas"
                });
                Application.Exit();
            }
            catch { }
        }
    }
}