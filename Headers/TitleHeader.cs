using System;
using System.Drawing;
using System.Windows.Forms;

public class TitleHeader : Panel
{
  public enum TitleAlignment
  {
    Left,
    Center,
    Right,
  }

  public string Title
  {
    get => titleLabel.Text;
    set => titleLabel.Text = value;
  }
  public TitleAlignment TitleAlign
  {
    get => titleAlign;
    set
    {
      titleAlign = value;
      if(value == TitleAlignment.Left) titleLabel.TextAlign = ContentAlignment.MiddleLeft;
      if(value == TitleAlignment.Center) titleLabel.TextAlign = ContentAlignment.MiddleCenter;
      if(value == TitleAlignment.Right) titleLabel.TextAlign = ContentAlignment.MiddleRight;
    }
  }
  public Bitmap MenuIcon
  {
    get => GetButtonsIcon(ref menuButton);
    set => SetButtonsIcon(ref menuBtnContainer, ref menuButton, false, value);
  }
  public Bitmap OptionsIcon
  {
    get => GetButtonsIcon(ref optionsButton);
    set => SetButtonsIcon(ref optionsBtnContainer, ref optionsButton, true, value);
  }
  public uint TitleSeparation
  {
    get => (uint)titleSeparation;
    set
    {
      titleSeparation = (int)value;
      SetButtonContainerPadding(menuBtnContainer, titleSeparation, !optionsOnTheLeft);
      SetButtonContainerPadding(optionsBtnContainer, titleSeparation, optionsOnTheLeft);
    }
  }
  public bool OptionsOnTheLeft
  {
    get => optionsOnTheLeft;
    set
    {
      if(optionsOnTheLeft == value) return;
      optionsOnTheLeft = value;
      DockStyle menuDock = value ? DockStyle.Right : DockStyle.Left;
      DockStyle optionsDock = value ? DockStyle.Left : DockStyle.Right;
      if(menuBtnContainer != null) menuBtnContainer.Dock = menuDock;
      if(optionsBtnContainer != null) optionsBtnContainer.Dock = optionsDock;
      SetButtonContainerPadding(menuBtnContainer, titleSeparation, !value);
      SetButtonContainerPadding(optionsBtnContainer, titleSeparation, value);
    }
  }

  public bool ToggleWithMouseDown
  {
    get => toggleWithMouseDown;
    set => toggleWithMouseDown = value;
  }
  public bool MenuIsOpen => menuIsOpen;
  public bool OptionsIsOpen => optionsIsOpen;

  public event EventHandler MenuMouseDown;
  public event EventHandler MenuMouseUp;
  public event EventHandler MenuClicked;
  public event EventHandler MenuOpened;
  public event EventHandler MenuClosed;
  public event EventHandler OptionsMouseDown;
  public event EventHandler OptionsMouseUp;
  public event EventHandler OptionsClicked;
  public event EventHandler OptionsOpened;
  public event EventHandler OptionsClosed;

  TitleAlignment titleAlign;
  int titleSeparation;
  bool optionsOnTheLeft;

  TableLayoutPanel menuBtnContainer;
  TableLayoutPanel optionsBtnContainer;
  Panel menuButton;
  Panel optionsButton;
  Label titleLabel;

  bool toggleWithMouseDown;
  bool menuIsOpen;
  bool optionsIsOpen;

  public TitleHeader() => SetupHeader("");
  public TitleHeader(string title) => SetupHeader(title);

  void SetupHeader(string title)
  {
    this.BackColor = Color.FromArgb(255, 20, 128, 240);
    this.ForeColor = Color.FromArgb(255, 255, 255, 255);
    this.Dock = DockStyle.Top;
    this.Font = new Font(this.Font.FontFamily, 16);
    this.Height = 56;
    this.Padding = new Padding(12, 0, 12, 0);

    titleAlign = TitleAlignment.Left;
    titleSeparation = 4;
    optionsOnTheLeft = false;

    toggleWithMouseDown = false;
    menuIsOpen = false;
    optionsIsOpen = false;

    titleLabel = new Label();
    titleLabel.AutoSize = false;
    titleLabel.Dock = DockStyle.Fill;
    titleLabel.TextAlign = ContentAlignment.MiddleLeft;
    titleLabel.Text = title;

    this.Controls.Add(titleLabel);
  }

  void SetupButton(ref TableLayoutPanel container, ref Panel button, bool isOptions, Bitmap icon)
  {
    if(button != null) throw new ArgumentException("This button is already initialized.");
    if(container != null) throw new ArgumentException("This container is already initialized so it can't be used for this button.");

    bool onTheRight = isOptions;
    onTheRight ^= optionsOnTheLeft;

    button = new Panel();
    button.AutoSize = true;
    button.Padding = new Padding(2);
    button.Anchor = AnchorStyles.Left;

    container = new TableLayoutPanel();
    container.RowCount = 1;
    container.ColumnCount = 1;
    container.AutoSize = true;
    container.Dock = onTheRight ? DockStyle.Right : DockStyle.Left;
    container.Padding = new Padding(
      !onTheRight ? titleSeparation : 0, 0,
      onTheRight ? titleSeparation : 0, 0
    );
    container.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
    container.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

    container.Controls.Add(button);
    this.Controls.Add(container);
    SetupIcon(button, icon);

    if(!isOptions) SetupButtonEvents(
      button,
      MenuButton_Toggle,
      MenuMouseDown,
      MenuMouseUp,
      MenuClicked
    );

    if(isOptions) SetupButtonEvents(
      button,
      OptionsButton_Toggle,
      OptionsMouseDown,
      OptionsMouseUp,
      OptionsClicked
    );
  }

  void SetupIcon(Panel button, Bitmap icon)
  {
    int parentIndex = this.Controls.IndexOf(button.Parent);
    bool hasIcon = button.Controls.Count != 0;
    Panel iconDisplayer;

    if(icon == null)
    {
      if(parentIndex != -1) this.Controls.RemoveAt(parentIndex);
      return;
    }

    if(hasIcon) iconDisplayer = (Panel)button.Controls[0];
    else iconDisplayer = new Panel();

    iconDisplayer.Padding = new Padding(0);
    iconDisplayer.Size = icon.Size;
    iconDisplayer.BackgroundImage = icon;
    iconDisplayer.Location = new Point(
      button.Padding.Left,
      button.Padding.Top
    );

    if(!hasIcon) button.Controls.Add(iconDisplayer);
    if(parentIndex == -1) this.Controls.Add(button.Parent);
  }

  void SetupButtonEvents(Panel button, Action ToggleAction, EventHandler MouseDownHandler, EventHandler MouseUpHandler, EventHandler ClickHandler)
  {
    button.MouseDown += (s, e) =>
    {
      RunHandler(MouseDownHandler);
      if(toggleWithMouseDown) ToggleAction();
    };
    button.MouseUp += (s, e) => RunHandler(MouseUpHandler);
    button.Click += (s, e) =>
    {
      RunHandler(ClickHandler);
      if(!ToggleWithMouseDown) ToggleAction();
    };
  }

  void RunHandler(EventHandler handler)
  {
    if(handler == null) return;
    handler(this, EventArgs.Empty);
  }

  void MenuButton_Toggle() => ToggleButton(ref menuIsOpen, ref MenuOpened, ref MenuClosed);
  void OptionsButton_Toggle() => ToggleButton(ref optionsIsOpen, ref OptionsOpened, ref OptionsClosed);

  void ToggleButton(ref bool isOpen, ref EventHandler Opened, ref EventHandler Closed)
  {
    bool savedIsOpen = isOpen;
    isOpen = !isOpen;
    if(savedIsOpen) RunHandler(Opened);
    else RunHandler(Closed);
  }

  Bitmap GetButtonsIcon(ref Panel button)
  {
    if(button == null) return null;
    if(button.Controls.Count == 0) return null;

    Panel iconDisplayer = (Panel)button.Controls[0];
    return (Bitmap)iconDisplayer.BackgroundImage;
  }

  void SetButtonsIcon(ref TableLayoutPanel container, ref Panel button, bool isOptions, Bitmap icon)
  {
    if(button == null) SetupButton(ref container, ref button, isOptions, icon);
    else SetupIcon(button, icon);
  }

  void SetButtonContainerPadding(TableLayoutPanel buttonContainer, int separation, bool onTheLeft)
  {
    if(buttonContainer == null) return;
    buttonContainer.Padding = new Padding(
      onTheLeft ? separation : 0, 0,
      !onTheLeft ? separation : 0, 0
    );
  }
}