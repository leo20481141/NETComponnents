using System;
using System.Diagnostics;
using System.IO;

public static partial class DarkMode
{
  private static class DarkModeLinux
  {
    public static bool IsAppsDarkMode()
    {
      return IsDarkMode();
    }

    public static bool IsSystemDarkMode()
    {
      return IsDarkMode();
    }

    public static bool UseImmersiveDarkMode(IntPtr handle, bool enabled)
    {
      return false;
    }

    private static bool IsDarkMode()
    {
      string gtkTheme = GetDconfValue("gtk-theme");
      if (!string.IsNullOrEmpty(gtkTheme))
      {
        return ContainsDark(gtkTheme);
      }

      const string gtk3ConfigFile = ".config/gtk-3.0/settings.ini";
      const string gtk4ConfigFile = ".config/gtk-4.0/settings.ini";

      string fullPathConfigFile = Path.Combine(GetHomeDirectory(), gtk4ConfigFile);
      gtkTheme = GetThemeFromConfigFile(fullPathConfigFile);

      if (string.IsNullOrEmpty(gtkTheme))
      {
        fullPathConfigFile = Path.Combine(GetHomeDirectory(), gtk3ConfigFile);
        gtkTheme = GetThemeFromConfigFile(fullPathConfigFile);
      }

      if (!string.IsNullOrEmpty(gtkTheme))
      {
        return ContainsDark(gtkTheme);
      }

      string colorScheme = GetDconfValue("color-scheme");
      return colorScheme == "prefer-dark";
    }

    private static string GetDconfValue(string key)
    {
      ProcessStartInfo psi = new();
      psi.FileName = "dconf";
      psi.Arguments = $"read /org/gnome/desktop/interface/{key}";
      psi.UseShellExecute = false;
      psi.RedirectStandardOutput = true;
      psi.CreateNoWindow = true;

      Process process = new();
      process.StartInfo = psi;

      string value;
      try
      {
        bool startSuccess = process.Start();
        if (!startSuccess)
        {
          process.Dispose();
          return null;
        }

        value = process.StandardOutput.ReadToEnd();
        process.WaitForExit();
        process.Dispose();
      }
      catch
      {
        process.Dispose();
        return null;
      }

      if (value == null) return null;
      value = value.Trim();

      if (value.Length < 2) return value;
      if (value[0] != '\'') return value;
      if (value[value.Length - 1] != '\'') return value;

      value = value.Substring(1, value.Length - 2);
      return value;
    }

    private static string GetThemeFromConfigFile(string filePath)
    {
      if (!File.Exists(filePath)) return null;

      string[] lines;
      try
      {
        lines = File.ReadAllLines(filePath);
      }
      catch
      {
        return null;
      }

      for (int i = 0; i < lines.Length; i++)
      {
        const StringComparison ignoreCase =
          StringComparison.OrdinalIgnoreCase;
        const string prefix = "gtk-theme-name";
        int deleteLength = prefix.Length;
        string line = lines[i].Trim();
        if (!line.StartsWith(prefix, ignoreCase)) continue;
        while (line[deleteLength] == ' ') deleteLength++;
        if (line[deleteLength] != '=') continue;
        while (line[deleteLength] == ' ') deleteLength++;
        return line.Substring(deleteLength);
      }

      return null;
    }

    private static bool ContainsDark(string theme)
    {
      if (theme.EndsWith("-dark", StringComparison.Ordinal)) return true;
      if (theme.EndsWith("-Dark", StringComparison.Ordinal)) return true;
      if (theme.IndexOf("-dark-", StringComparison.Ordinal) != -1) return true;
      if (theme.IndexOf("-Dark-", StringComparison.Ordinal) != -1) return true;
      return false;
    }

    private static string GetHomeDirectory()
    {
      string home = Environment.GetEnvironmentVariable("HOME");
      if (!string.IsNullOrEmpty(home)) return home;
      return Environment.GetFolderPath(Environment.SpecialFolder.Personal);
    }
  }
}