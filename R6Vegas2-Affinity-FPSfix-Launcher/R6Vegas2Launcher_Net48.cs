// --------------------------------------------
// Date: 2025-11-08
// Purpose: Start TeknoR6Vegas2 launcher, set CPU affinity to CPU0, start FPSLimiter
// .NET Framework 4.8 Version (no installation required)
// --------------------------------------------

using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading;

namespace R6Vegas2Launcher
{
    class Program
    {
        // Configuration
        private const string LauncherFileName = "TeknoR6Vegas2.exe";
        private const string LauncherArgs = "1 99 0";
        private const string TargetProcessName = "R6Vegas2_Game";
        private const int AffinityMask = 1; // CPU0 only
        private const int TimeoutSeconds = 300;
        private const int PollIntervalMs = 1000;
        private const string FPSLimiterExe = "fpslimiter32.exe";
        private const string FPSLimiterArgs = "-minimize";
        private const int FPSLimit = 60;

        static int Main(string[] args)
        {
            string scriptDir = AppDomain.CurrentDomain.BaseDirectory;
            string launcherFullPath = Path.Combine(scriptDir, LauncherFileName);
            string fpsLimiterFullPath = Path.Combine(scriptDir, FPSLimiterExe);

            // Start FPSLimiter if present
            if (File.Exists(fpsLimiterFullPath))
            {
                ShowStatus(string.Format("Starte FPSLimiter: {0} {1} (Limit={2} fps)", FPSLimiterExe, FPSLimiterArgs, FPSLimit));
                try
                {
                    ProcessStartInfo fpsStartInfo = new ProcessStartInfo
                    {
                        FileName = fpsLimiterFullPath,
                        Arguments = FPSLimiterArgs,
                        WorkingDirectory = scriptDir,
                        UseShellExecute = true
                    };
                    Process.Start(fpsStartInfo);
                }
                catch (Exception ex)
                {
                    ShowStatus(string.Format("Fehler: FPSLimiter konnte nicht gestartet werden. {0}", ex.Message));
                }
            }
            else
            {
                ShowStatus("FPSLimiter nicht gefunden, überspringe Start.");
            }

            // Start Launcher
            if (!File.Exists(launcherFullPath))
            {
                ShowStatus(string.Format("Fehler: Launcher nicht gefunden: {0}", launcherFullPath));
                return 1;
            }

            ShowStatus(string.Format("Starte Launcher: {0} {1}", launcherFullPath, LauncherArgs));
            Process launcherProc;
            try
            {
                ProcessStartInfo startInfo = new ProcessStartInfo
                {
                    FileName = launcherFullPath,
                    Arguments = LauncherArgs,
                    WorkingDirectory = scriptDir,
                    UseShellExecute = true
                };
                launcherProc = Process.Start(startInfo);
                ShowStatus(string.Format("Launcher gestartet (PID {0}).", launcherProc.Id));
            }
            catch (Exception ex)
            {
                ShowStatus(string.Format("Fehler: Launcher konnte nicht gestartet werden. {0}", ex.Message));
                return 2;
            }

            // Wait for game process
            ShowStatus(string.Format("Warte auf Spielprozess '{0}.exe' ...", TargetProcessName));
            Stopwatch stopwatch = Stopwatch.StartNew();
            Process targetProc = null;

            while (stopwatch.ElapsedMilliseconds < TimeoutSeconds * 1000)
            {
                try
                {
                    var processes = Process.GetProcessesByName(TargetProcessName);
                    if (processes.Length > 0)
                    {
                        // Get the most recently started process
                        targetProc = processes.OrderByDescending(p => p.StartTime).First();
                        ShowStatus(string.Format("Spielprozess gefunden (PID {0}).", targetProc.Id));
                        break;
                    }
                }
                catch
                {
                    // Process might not be accessible yet
                }
                Thread.Sleep(PollIntervalMs);
            }

            if (targetProc == null)
            {
                ShowStatus("Timeout: Spielprozess nicht gefunden.");
                return 3;
            }

            // Set CPU affinity
            try
            {
                targetProc.ProcessorAffinity = new IntPtr(AffinityMask);
                ShowStatus(string.Format("CPU-Affinity gesetzt auf Maske {0} (nur CPU0).", AffinityMask));
            }
            catch (Exception ex)
            {
                ShowStatus(string.Format("Fehler beim Setzen der Affinity. Bitte als Administrator ausführen. {0}", ex.Message));
                return 4;
            }

            ShowStatus("Fertig. Spiel läuft mit gesetzter Affinity und FPS-Limit via FPSLimiter.");
            return 0;
        }

        private static void ShowStatus(string text)
        {
            string timestamp = DateTime.Now.ToString("HH:mm:ss");
            Console.WriteLine(string.Format("[{0}] {1}", timestamp, text));
        }
    }
}
