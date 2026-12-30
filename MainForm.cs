using System.Drawing;
using System.Windows.Forms;

public class MainForm : Form
{
  public MainForm()
  {
    this.Text = "Hello";
    this.Size = new Size(500, 400);
    this.BackColor = Color.FromArgb(unchecked((int)0xff000000));
    this.ForeColor = Color.FromArgb(unchecked((int)0xffffffff));
    this.CenterToScreen();

    TitleHeader header = new("Hello");
    header.MenuIcon = Icons.Menu;

    this.Controls.Add(header);
  }
}