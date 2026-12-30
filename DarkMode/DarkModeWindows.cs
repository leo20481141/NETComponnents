using System;
using System.Runtime.InteropServices;
using Microsoft.Win32;

public static partial class DarkMode
{
  private static class DarkModeWindows
  {
    [DllImport("dwmapi.dll")]
    private static extern int DwmSetWindowAttribute(
      IntPtr hwnd,
      int attr,
      ref int attrValue,
      int attrSize
    );

    private const int dwmImmersiveDarkMode = 20;
    private const int dwmImmersiveDarkMode_B20H1 = 19;

    private const string personalizeKey = @"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize";

    private const string appsLightTheme = "AppsUseLightTheme";
    private const string systemLightTheme = "SystemUsesLightTheme";

    public static bool IsAppsDarkMode()
    {
      return !IsLightModeRegistryValue(appsLightTheme);
    }

    public static bool IsSystemDarkMode()
    {
      return !IsLightModeRegistryValue(systemLightTheme);
    }

    public static bool UseImmersiveDarkMode(IntPtr handle, bool enabled)
    {
      int useDarkMode = enabled ? 1 : 0;

      int result = DwmSetWindowAttribute(
        handle,
        dwmImmersiveDarkMode,
        ref useDarkMode,
        sizeof(int)
      );

      if (result == 0) return true;
      result = DwmSetWindowAttribute(
        handle,
        dwmImmersiveDarkMode_B20H1,
        ref useDarkMode,
        sizeof(int)
      );

      return result == 0;
    }


    private static bool IsLightModeRegistryValue(string valueName)
    {
      RegistryKey key = Registry.CurrentUser.OpenSubKey(personalizeKey);
      if (key == null) return true;

      object value = key.GetValue(valueName);
      key.Close();

      if (value == null) return true;
      if (value is not int) return true;

      int useLightTheme = (int)value;
      return useLightTheme != 0;
    }
  }
}