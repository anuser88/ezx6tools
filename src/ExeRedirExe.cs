using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace ezx6tools
{
    public class ExeRedirExe
    {
        private static ExeRedirConfigFormat config = new();
        private static readonly Lock _ctsLock = new();
        private static CancellationTokenSource _cts = new();
        public ExeRedirExe()
        {
        }
        public static async Task Run()
        {
            for (; ; )
            {
                try
                {
                    CancellationToken ct;
                    lock (_ctsLock) ct = _cts.Token;
                    config = ExeRedirCfg.ReadConfigs();
                    string[] targets = GetTargets();
                    for (; ; )
                    {
                        string[] ret = await KillProcesses(targets, ct);
                        foreach (var target in config.Targets)
                        {
                            if (ret.Contains(target.Target) && target.Exe != "")
                            {
                                Process.Start(new ProcessStartInfo() {
                                    FileName = "cmd",
                                    Arguments = $"/c {target.Exe}",
                                    UseShellExecute = true,
                                    WindowStyle = ProcessWindowStyle.Hidden
                                });
                            }
                            ct.ThrowIfCancellationRequested();
                        }
                        await Task.Delay(500, ct);
                    }
                }
                catch
                {
                    await Task.Delay(1000);
                }
            }
        }
        public static void Restart()
        {
            lock (_ctsLock)
            {
                _cts.Cancel();
                _cts = new();
            }
        }
        private static string[] GetTargets()
        {
            HashSet<string> targets = [];
            foreach (var target in config.Targets)
            {
                targets.Add(target.Target);
            }
            return [..targets];
        }
        private static async Task<string[]> KillProcesses(string[] targets, CancellationToken ct = default)
        {
            HashSet<string> ret = [];
            List<Task> wait = [];
            foreach (var name in targets)
            {
                foreach (var process in Process.GetProcessesByName(name))
                {
                    try
                    {
                        process.Kill(true);
                        wait.Add(process.WaitForExitAsync(ct));
                        ret.Add(name);
                    }
                    catch { }
                    ct.ThrowIfCancellationRequested();
                }
            }
            await Task.WhenAll(wait);
            return [..ret];
        }
    }
}
