using System;
using System.Windows.Forms;

static class Program
{
  [STAThread]
  static void Main()
  {
    Application.EnableVisualStyles();
    Application.SetCompatibleTextRenderingDefault(false);

    Icons.Init();
    Application.Run(new MainForm());
    Icons.Free();
  }
}
