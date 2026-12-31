using System;
using System.Configuration;
using System.Drawing;
using System.Globalization;
using System.IO;

namespace NeoFlyLauncher
{
    internal sealed class LauncherSettings
    {
        public string ExecutablePath { get; }
        public string FontFamily { get; }
        public float FontSize { get; }
        public FontStyle Style { get; }

        private LauncherSettings(string path, string family, float size, FontStyle style)
        {
            ExecutablePath = path;
            FontFamily = family;
            FontSize = size;
            Style = style;
        }

        public static LauncherSettings Load()
        {
            KeyValueConfigurationCollection values = SettingsFile.Read();
            string path = Environment.ExpandEnvironmentVariables(Required(values, "ExecutablePath"));
            path = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, path));
            if (string.Equals(path, typeof(LauncherSettings).Assembly.Location, StringComparison.OrdinalIgnoreCase))
                throw new ConfigurationErrorsException("ExecutablePath must point to NeoFly. It currently points to the launcher.");
            if (!File.Exists(path))
                throw new ConfigurationErrorsException($"NeoFly was not found. Update ExecutablePath and try again.\r\n{path}");

            string family = Required(values, "FontFamily");
            if (!float.TryParse(Required(values, "FontSize"), NumberStyles.AllowDecimalPoint,
                    CultureInfo.InvariantCulture, out float size) ||
                !(size > 0) || float.IsInfinity(size))
                throw new ConfigurationErrorsException("FontSize must be a positive number in points, such as 8.25.");

            if (!Enum.TryParse(Required(values, "FontStyle"), true, out FontStyle style) ||
                (style & ~(FontStyle.Bold | FontStyle.Italic | FontStyle.Underline | FontStyle.Strikeout)) != 0)
                throw new ConfigurationErrorsException("Use Regular, Bold, Italic, Underline or Strikeout for FontStyle.");

            return new LauncherSettings(path, family, size, style);
        }

        private static string Required(KeyValueConfigurationCollection values, string key)
        {
            string value = values[key]?.Value?.Trim();
            if (string.IsNullOrEmpty(value))
                throw new ConfigurationErrorsException($"Enter a value for {key} in the launcher settings.");
            return value;
        }
    }
}
