// --------------------------------------------
// Start TeknoR6Vegas2 launcher, set CPU affinity to CPU0, start FPSLimiter
// Try to prevent/mitigate the sound bug in multiplayer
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
        private const int TimeoutSeconds = 300;
        private const int PollIntervalMs = 1000;
        private const string FPSLimiterExe = "fpslimiter32.exe";
        private const string FPSLimiterArgs = "-minimize";
        private const int FPSLimit = 90;

        static int Main(string[] args)
        {
            // Ask user for CPU core preference
            int affinityMask = PromptForCoreCount();
            
            string scriptDir = AppDomain.CurrentDomain.BaseDirectory;
            string launcherFullPath = Path.Combine(scriptDir, LauncherFileName);
            string fpsLimiterFullPath = Path.Combine(scriptDir, FPSLimiterExe);

            // Start FPSLimiter if present
            if (File.Exists(fpsLimiterFullPath))
            {
                ShowStatus($"Starting FPSLimiter: {FPSLimiterExe} {FPSLimiterArgs} (Limit={FPSLimit} fps)");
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
                    ShowStatus($"Error: Could not start FPSLimiter. {ex.Message}");
                }
            }
            else
            {
                ShowStatus("FPSLimiter not found, skipping.");
            }

            // Start Launcher
            if (!File.Exists(launcherFullPath))
            {
                ShowStatus($"Error: Launcher not found: {launcherFullPath}");
                return 1;
            }

            ShowStatus($"Starting Launcher: {launcherFullPath} {LauncherArgs}");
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
                ShowStatus($"Launcher started (PID {launcherProc.Id}).");
            }
            catch (Exception ex)
            {
                ShowStatus($"Error: Could not start launcher. {ex.Message}");
                return 2;
            }

            // Wait for game process
            ShowStatus($"Waiting for game process '{TargetProcessName}.exe' ...");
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
                        ShowStatus($"Game process found (PID {targetProc.Id}).");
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
                ShowStatus("Timeout: Game process not found.");
                return 3;
            }

            // Set CPU affinity
            try
            {
                targetProc.ProcessorAffinity = new IntPtr(affinityMask);
                string coreInfo = affinityMask == 3 ? "CPU0 and CPU1" : "CPU0, CPU1, CPU2 and CPU3";
                ShowStatus($"CPU affinity set to mask {affinityMask} ({coreInfo}).");
            }
            catch (Exception ex)
            {
                ShowStatus($"Error setting affinity. Please run as Administrator. {ex.Message}");
                return 4;
            }

            ShowStatus("Done. Game is running with CPU affinity set and FPS limit via FPSLimiter.");
            return 0;
        }

        private static int PromptForCoreCount()
        {
            Console.WriteLine("===========================================");
            Console.WriteLine("  R6 Vegas 2 Affinity FPSfix Launcher");
            Console.WriteLine("===========================================");
            Console.WriteLine();
            Console.WriteLine("Select CPU core count:");
            Console.WriteLine("  [2] - 2 cores (CPU0 + CPU1)");
            Console.WriteLine("  [4] - 4 cores (CPU0 + CPU1 + CPU2 + CPU3)");
            Console.WriteLine();
            Console.WriteLine("Note: If you experience the sound bug,");
            Console.WriteLine("      try using fewer cores (option 2).");
            Console.WriteLine();
            Console.Write("Your choice [2/4]: ");

            while (true)
            {
                var key = Console.ReadKey(true);
                if (key.KeyChar == '2')
                {
                    Console.WriteLine("2");
                    Console.WriteLine();
                    ShowStatus("Selected: 2 cores");
                    return 3; // Binary: 0011 = CPU0 and CPU1
                }
                else if (key.KeyChar == '4')
                {
                    Console.WriteLine("4");
                    Console.WriteLine();
                    ShowStatus("Selected: 4 cores");
                    return 15; // Binary: 1111 = CPU0, CPU1, CPU2, CPU3
                }
            }
        }

        private static void ShowStatus(string text)
        {
            string timestamp = DateTime.Now.ToString("HH:mm:ss");
            Console.WriteLine($"[{timestamp}] {text}");
        }
    }
}
