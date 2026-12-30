using System;
using System.Collections.Generic;

public interface ITheme { };
public class Themes<T> where T : struct, ITheme
{
  public T Current => themeList[current];

  private Dictionary<string, T> themeList;
  private string current;

  public Themes(string[] themeNames, T[] themes)
  {
    if (themeNames.Length != themes.Length) throw new ArgumentException("The theme name list and theme list lenghts don't match.");
    if (themes.Length == 0) throw new ArgumentException("You should define at least one theme.");

    themeList = new Dictionary<string, T>();
    current = themeNames[0];

    for (int i = 0; i < themeNames.Length; i++)
    {
      themeList.Add(themeNames[i], themes[i]);
    }
  }

  public void Set(string name)
  {
    if (String.IsNullOrEmpty(name)) throw new ArgumentException("The name cannot be null or empty.");
    if (!themeList.ContainsKey(name)) throw new FieldAccessException($"No theme with name {name}.");
    current = name;
  }
}