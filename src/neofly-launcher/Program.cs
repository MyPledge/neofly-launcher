using System;
using System.Configuration;
using System.IO;
using System.Threading;
using System.Windows.Forms;

namespace NeoFlyLauncher
{
    internal static class Program
    {
        private const string InstanceName = @"Local\neofly-launcher";

        [STAThread]
        private static int Main(string[] args)
        {
            try
            {
                using (var instance = new Mutex(false, InstanceName, out bool first))
                {
                    if (!first)
                        return Notify("The launcher is already running. Close the current session first.");

                    LauncherSettings settings = LauncherSettings.Load();
                    if (NeoFlyHost.IsRunning(settings.ExecutablePath))
                        return Notify("NeoFly is already running. Close it before using the launcher.");

                    return NeoFlyHost.Run(settings, args);
                }
            }
            catch (ConfigurationErrorsException error)
            {
                return Notify($"{error.Message}\r\n\r\n{error.Filename ?? SettingsFile.FilePath}");
            }
            catch (Exception error)
            {
                // GetBaseException alone drops the path from the outer FileLoadException.
                for (Exception cause = error; cause != null; cause = cause.InnerException)
                {
                    if (cause is FileLoadException failure && failure.HResult == unchecked((int)0x80131515))
                        return Notify("Windows blocked .NET from loading a file (0x80131515).\r\n\r\n" +
                            failure.FileName + "\r\n\r\n" +
                            "Check that the file is from a trusted source. Extract the launcher ZIP " +
                            "to a writable local folder, then run it from there. If Windows still " +
                            "blocks the file, check its Properties or contact your administrator.");
                }

                return Notify("Could not start NeoFly.\r\n" + error.GetBaseException().Message);
            }
        }

        private static int Notify(string message)
        {
            MessageBox.Show(message, "neofly-launcher", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return 1;
        }
    }
}
