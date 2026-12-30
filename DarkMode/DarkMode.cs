using System;

public static partial class DarkMode
{
  enum OS : byte
  {
    Uninitialized,
    Unknown,
    Windows,
    Linux,
  }

  static OS os = OS.Uninitialized;

  static bool Initialized => os != OS.Uninitialized;
  static bool IsWindows => os == OS.Windows;
  static bool IsLinux => os == OS.Linux;

  static void Initialize()
  {
    PlatformID pid = Environment.OSVersion.Platform;
    os = OS.Unknown;
    if (pid == PlatformID.Unix) os = OS.Linux;
    if (pid == PlatformID.Win32NT) os = OS.Windows;
    if (pid == PlatformID.Win32S) os = OS.Windows;
    if (pid == PlatformID.Win32Windows) os = OS.Windows;
    if (pid == PlatformID.WinCE) os = OS.Windows;
  }

  public static bool IsAppsDarkMode()
  {
    if (!Initialized) Initialize();
    if (IsWindows) return DarkModeWindows.IsAppsDarkMode();
    if (IsLinux) return DarkModeLinux.IsAppsDarkMode();
    return false;
  }

  public static bool IsSystemDarkMode()
  {
    if (!Initialized) Initialize();
    if (IsWindows) return DarkModeWindows.IsSystemDarkMode();
    if (IsLinux) return DarkModeLinux.IsSystemDarkMode();
    return false;
  }

  public static bool UseImmersiveDarkMode(IntPtr handle, bool enabled)
  {
    if (!Initialized) Initialize();
    if (IsWindows) return DarkModeWindows.UseImmersiveDarkMode(handle, enabled);
    if (IsLinux) return DarkModeLinux.UseImmersiveDarkMode(handle, enabled);
    return false;
  }
}