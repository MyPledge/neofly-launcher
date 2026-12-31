using System;
using System.Configuration;
using System.IO;

namespace NeoFlyLauncher
{
    internal static class SettingsFile
    {
        private const string Template = "NeoFlyLauncher.Defaults.config";

        public static string FilePath { get; } = Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory, "neofly-launcher.config");

        public static KeyValueConfigurationCollection Read()
        {
            if (!File.Exists(FilePath))
                CreateFromTemplate();

            var map = new ExeConfigurationFileMap { ExeConfigFilename = FilePath };
            try
            {
                var config = ConfigurationManager.OpenMappedExeConfiguration(
                    map, ConfigurationUserLevel.None);
                return config.AppSettings.Settings;
            }
            catch (ConfigurationErrorsException error)
            {
                string where = error.Line > 0 ? $" at line {error.Line}" : "";
                throw new ConfigurationErrorsException(
                    $"Cannot read the launcher settings{where}. Check the XML and file permissions.", error);
            }
        }

        private static void CreateFromTemplate()
        {
            // Write the complete template first. Moving it never replaces an existing file.
            string temporary = FilePath + "." + Guid.NewGuid().ToString("N") + ".tmp";
            try
            {
                using (Stream template = typeof(SettingsFile).Assembly.GetManifestResourceStream(Template))
                {
                    if (template == null)
                        throw new ConfigurationErrorsException("The default settings template is missing from the launcher.");

                    using (var output = new FileStream(temporary, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                        template.CopyTo(output);
                }

                File.Move(temporary, FilePath);
            }
            catch (IOException) when (File.Exists(FilePath))
            {
                // Another writer created the file first. Its settings take precedence.
            }
            catch (Exception error) when (error is IOException || error is UnauthorizedAccessException)
            {
                throw new ConfigurationErrorsException(
                    "Cannot create the settings file. Move the launcher to a writable folder and try again.", error);
            }
            finally
            {
                if (File.Exists(temporary))
                    File.Delete(temporary);
            }
        }
    }
}
