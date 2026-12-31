using System;
using System.Configuration;
using System.Drawing;
using System.Reflection;
using System.Windows.Forms;

namespace NeoFlyLauncher
{
    // WinForms caches the default font in each AppDomain. Set it before any controls are created.
    public sealed class FontBootstrap : MarshalByRefObject
    {
        public void Prepare(string familyName, float size, FontStyle style)
        {
            FieldInfo cache = typeof(Control).GetField("defaultFont",
                BindingFlags.Static | BindingFlags.NonPublic);
            if (cache == null || cache.FieldType != typeof(Font) || cache.IsInitOnly)
                throw new NotSupportedException("This version of Windows Forms does not support the font override.");

            using (var family = OpenFamily(familyName))
            {
                if (!family.IsStyleAvailable(style))
                    throw new ConfigurationErrorsException($"The font '{familyName}' does not support the style '{style}'.");

                // WinForms retains this font for the lifetime of the target application.
                var font = new Font(family, size, style, GraphicsUnit.Point, 0);
                cache.SetValue(null, font);
                if (!ReferenceEquals(Control.DefaultFont, font))
                    throw new NotSupportedException("Windows Forms could not apply the requested default font.");
            }
        }

        private static FontFamily OpenFamily(string name)
        {
            try
            {
                return new FontFamily(name);
            }
            catch (ArgumentException error)
            {
                throw new ConfigurationErrorsException(
                    $"The font '{name}' is unavailable. Set FontFamily to an installed font family.", error);
            }
        }
    }
}
