# neofly-launcher

A Windows launcher for NeoFly that sets the default Windows Forms font before the interface loads. It is designed to fix cropped aircraft cards and Jobs controls that fall below the visible panel. The font change lasts for one NeoFly session.

## Quick start

1. Close NeoFly. Download the Windows ZIP from [Releases](https://github.com/MyPledge/neofly-launcher/releases/latest). Extract all files into a writable local folder, for example `%LOCALAPPDATA%\Programs\neofly-launcher`. Keep the executable and its `.exe.config` together.
2. Run `neofly-launcher.exe`. The launcher creates **`neofly-launcher.config` beside itself** before it checks the NeoFly path. If the defaults match your installation, NeoFly starts immediately.
3. If the launcher cannot find NeoFly, open `neofly-launcher.config` in a text editor. Change `ExecutablePath` to the full path of your NeoFly executable, save the file, and run the launcher again.
4. Open **Jobs**. Check the bottom of the aircraft cards and the lower-right corner of the job details panel. NeoFly may show an information icon in place of the Add Job button when the selected aircraft cannot take the job.

Use the launcher each time you want the font override. To return to the original behavior, close NeoFly and start it from its usual shortcut.

## Configuration

Edit **`neofly-launcher.config`** with NeoFly closed. Changes take effect on the next launch without recompiling. The launcher preserves an existing file, including its comments. To restore the defaults, rename the file to `neofly-launcher.config.bak` and start the launcher again.

```xml
<?xml version="1.0" encoding="utf-8"?>
<configuration>
  <appSettings>
    <add key="ExecutablePath" value="%LOCALAPPDATA%\Programs\Neofly\Neofly.exe" />
    <add key="FontFamily" value="Microsoft Sans Serif" />
    <add key="FontSize" value="8.25" />
    <add key="FontStyle" value="Regular" />
  </appSettings>
</configuration>
```

| Setting | How to choose a value |
| --- | --- |
| `ExecutablePath` | Use a full path such as `D:\Flight Tools\NeoFly\Neofly.exe`, an environment variable such as `%LOCALAPPDATA%`, or a path relative to the launcher directory. Use `.\Neofly.exe` if both executables are in the same folder. |
| `FontFamily` | Enter the name of a font family installed in Windows. Start with `Microsoft Sans Serif` to reproduce the original layout measurements. |
| `FontSize` | Enter a positive size in points. Use a period for decimals, including on systems that normally use a comma. |
| `FontStyle` | Use `Regular`, `Bold`, `Italic`, `Underline`, or `Strikeout`. Separate combined styles with commas, for example `Bold, Italic`. The font must support the requested style. |

Paths containing spaces need no extra quotes inside the XML value. Write an ampersand as `&amp;`. If you previously edited `neofly-launcher.exe.config`, copy your four setting values into the generated `neofly-launcher.config`. Leave NeoFly's own `Neofly.exe.config` unchanged.

## Why the layout can break

NeoFly uses [Windows Forms font-based automatic scaling](https://learn.microsoft.com/en-us/dotnet/desktop/winforms/forms/autoscale) in several panels. Each container compares its design-time font measurements with the measurements available at startup. A different default font can change control heights even at 100% Windows display scaling.

On the affected system, WinForms measured SimSun 9 pt at 6 × 12 and Microsoft Sans Serif 8.25 pt at 6 × 13. The aircraft card used a design height of 262 pixels and a vertical scaling baseline of 20. Those two fonts produced different initial heights.

| Default font | Height calculation | Initial card height |
| --- | --- | --- |
| SimSun 9 pt | 262 × 12 / 20 | 157 px |
| Microsoft Sans Serif 8.25 pt | 262 × 13 / 20 | 170 px |

The shorter initial height left part of the aircraft card outside its rounded clipping region. On the Jobs page, the list, briefing, and map also extended about 50 pixels below their parent panel. The action button was outside the visible area. Changing the Windows display language alone did not reliably change the font metrics on that machine.

These measurements come from one installation. A different font, font size, or NeoFly release may produce a different layout.

## How it works

1. [SettingsFile](src/neofly-launcher/SettingsFile.cs) creates the external XML file from the embedded [default template](src/neofly-launcher/Defaults.config) only when the file is absent. [LauncherSettings](src/neofly-launcher/LauncherSettings.cs) reads the values and resolves the executable path.
2. [NeoFlyHost](src/neofly-launcher/NeoFlyHost.cs) sets the working directory to the NeoFly installation directory. It creates a separate .NET Framework application domain with NeoFly's application base and configuration file so the application can resolve its dependencies.
3. [FontBootstrap](src/neofly-launcher/FontBootstrap.cs) runs inside that domain. It uses reflection to set the private WinForms `Control.defaultFont` cache before NeoFly creates any controls. Controls that inherit the default font then use the selected metrics during their first layout pass.
4. The host calls `AppDomain.ExecuteAssembly` to run the original executable with the supplied command-line arguments. The launcher does not move controls, edit the NeoFly executable or saves, change Windows language settings, or override job eligibility.

## Build from source

On Windows, install a .NET SDK and the .NET Framework 4.7.2 targeting pack. Run this command from the repository root.

```powershell
dotnet build neofly-launcher.sln -c Release
```

The build output is in `src\neofly-launcher\bin\Release\net472\`. The editable settings file appears on the first launch. Editing the embedded template changes the initial values for new installations only.

## Troubleshooting

- **Windows blocks a file (0x80131515).** Windows can classify a folder or a downloaded file as remote even when its path starts with a local drive letter. Check the file path shown in the error. Verify that the ZIP came from this repository, then extract it to a local folder that Windows trusts. If the file is still blocked, check its Windows Properties or ask your administrator. The launcher leaves the .NET trust policy unchanged.
- **Settings file cannot be created.** Put the launcher in a writable folder and point `ExecutablePath` to the installed copy of NeoFly.
- **Invalid XML or missing setting.** The launcher leaves the file intact. Correct the indicated setting or rename the file to generate a fresh copy.
- **Font unavailable or text still clipped.** Confirm the font is installed and try the default family, size, and style. Controls with their own explicit fonts may be unaffected.
- **The layout looks correct but Add Job is missing.** Check the selected aircraft's remaining seats, payload, and assigned jobs. Map tile download failures also have a separate cause.
- **A NeoFly update stops working.** There is no NeoFly version check. Compatibility depends on a managed .NET Framework entry point and the WinForms font cache. A release that changes either may require an updated launcher.
