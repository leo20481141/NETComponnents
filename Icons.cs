using System.Drawing;

public class Icons {
  public static Bitmap Menu;
  public static Bitmap Options;

  public static void Init() {
    Menu = new Bitmap("icons/menu.png");
    Options = new Bitmap("icons/options.png");
  }

  public static void Free() {
    Menu.Dispose();
    Options.Dispose();
  }
}