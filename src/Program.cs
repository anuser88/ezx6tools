using System.Diagnostics;
using System.IO.Pipes;
using System.Text;

namespace ezx6tools
{
    internal static class Program
    {
        [STAThread]
        private static async Task Main(string[] args)
        {
            Directory.SetCurrentDirectory(AppContext.BaseDirectory);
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
                if (args[0] == "svc")
                {
#if DEBUG
                    _ = Task.Run(async () => {
                        if (int.TryParse(args[1], out int pid))
                        {
                            await Process.GetProcessById(pid).WaitForExitAsync();
                            Environment.Exit(0);
                        }
                    });
#endif
                    await Svc.Run();
                }
                else if (args[0] == "update")
                {
                    ApplicationConfiguration.Initialize();
                    Application.Run(new Updater(true));
                }
                else if (args[0] == "cleanup")
                {
                    try
                    {
                        string path = Path.Combine(
                            Updater.appDataPath,
                            "ezx6tools",
                            "updater.exe"
                        );
                        await KillInstances();
                        File.Delete(path);
                    }
                    catch { }
                    _ = Checks();
                    ApplicationConfiguration.Initialize();
                    Application.Run(new MainForm());
                }
                else if (args[0] == "uninstall")
                {
                    ApplicationConfiguration.Initialize();
                    Application.Run(new Updater(false, true));
                }
                else if (args[0] == "schedule")
                {
                    await ScheduleTasks();
                }
            }
        }
        private static async Task Checks()
        {
#if DEBUG
            var psi = new ProcessStartInfo
            {
                FileName = Environment.ProcessPath!,
                Arguments = $"svc {Environment.ProcessId}",
                UseShellExecute = false,
                CreateNoWindow = true
            };
            Process.Start(psi);
#else
            bool svcTaskNotExists = true;
            try
            {
                svcTaskNotExists = await SendSignal("ping") == "pong";
            }
            catch { }
            if (svcTaskNotExists)
            {
                ProcessStartInfo psi = new()
                {
                    FileName = Environment.ProcessPath,
                    Arguments = "schedule",
                    UseShellExecute = true,
                    WindowStyle = ProcessWindowStyle.Hidden,
                    Verb = "runas"
                };
                Process.Start(psi);
            }
#endif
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
        public static async Task KillInstances()
        {
            string name = "ezx6tools";
            foreach (var p in Process.GetProcessesByName(name))
            {
                try
                {
                    if (p.Id != Environment.ProcessId)
                    {
                        p.Kill();
                        await p.WaitForExitAsync();
                    }
                }
                catch { }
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
        public static async Task ScheduleTasks()
        {
            ProcessStartInfo psi = new()
            {
                FileName = "schtasks.exe",
                Arguments = $"/create /tn ezx6tools-svc /tr \"{Path.Join(Updater.appDataPath, "ezx6tools", "ezx6tools.exe")} svc\" /sc onlogon /ru SYSTEM /rl HIGHEST /f",
                UseShellExecute = false,
                CreateNoWindow = true
            };
            var task = Process.Start(psi)?.WaitForExitAsync();
            if (task != null) await task;
            psi = new()
            {
                FileName = "schtasks.exe",
                Arguments = "/run /tn ezx6tools-svc",
                UseShellExecute = false,
                CreateNoWindow = true
            };
            Process.Start(psi);
        }
        public static async Task<string> SendSignal(string signal)
        {
            using var client = new NamedPipeClientStream(
                ".",
                "ezx6t_tools_svc_hear",
                PipeDirection.InOut
            );
            await client.ConnectAsync(3000);
            using var reader = new StreamReader(client, Encoding.UTF8);
            using var writer = new StreamWriter(client, Encoding.UTF8)
            {
                AutoFlush = true
            };
            await writer.WriteLineAsync(signal);
            var ret = await reader.ReadLineAsync() ?? "";
            await writer.WriteLineAsync("ack");
            return ret;
        }
    }
}