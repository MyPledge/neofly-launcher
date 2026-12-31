using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;

namespace NeoFlyLauncher
{
    internal static class NeoFlyHost
    {
        public static bool IsRunning(string executable)
        {
            string name = Path.GetFileNameWithoutExtension(executable);
            Process[] processes = Process.GetProcessesByName(name);
            try
            {
                foreach (Process process in processes)
                {
                    try
                    {
                        if (string.Equals(process.MainModule?.FileName, executable,
                            StringComparison.OrdinalIgnoreCase))
                            return true;
                    }
                    catch (InvalidOperationException)
                    {
                        // The process exited while we were checking its path.
                    }
                    catch (Win32Exception)
                    {
                        // An unrelated process with the same name can be inaccessible.
                        if (!process.HasExited)
                            throw;
                    }
                }
                return false;
            }
            finally
            {
                foreach (Process process in processes)
                    process.Dispose();
            }
        }

        public static int Run(LauncherSettings settings, string[] args)
        {
            string executable = settings.ExecutablePath;
            string directory = Path.GetDirectoryName(executable);
            string name = Path.GetFileNameWithoutExtension(executable);
            Directory.SetCurrentDirectory(directory);

            // Keep the target's dependencies and configuration separate from the launcher's.
            var setup = new AppDomainSetup
            {
                ApplicationName = name,
                ApplicationBase = directory,
                ConfigurationFile = executable + ".config"
            };
            AppDomain domain = AppDomain.CreateDomain(name, null, setup);
            var bootstrap = (FontBootstrap)domain.CreateInstanceFromAndUnwrap(
                typeof(FontBootstrap).Assembly.Location, typeof(FontBootstrap).FullName);
            bootstrap.Prepare(settings.FontFamily, settings.FontSize, settings.Style);
            return domain.ExecuteAssembly(executable, args);
        }
    }
}
