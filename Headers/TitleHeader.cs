using System;
using System.Drawing;
using System.Windows.Forms;

public class TitleHeader : Panel {
  public enum TitleAlignment {
    Left,
    Center,
    Right,
  }

  public string Title {
    get => titleLabel.Text;
    set => titleLabel.Text = value;
  }
  public TitleAlignment TitleAlign {
    get => titleAlign;
    set {
      titleAlign = value;
      if(value == TitleAlignment.Left) titleLabel.TextAlign = ContentAlignment.MiddleLeft;
      if(value == TitleAlignment.Center) titleLabel.TextAlign = ContentAlignment.MiddleCenter;
      if(value == TitleAlignment.Right) titleLabel.TextAlign = ContentAlignment.MiddleRight;
    }
  }
  public Bitmap MenuIcon {
    get {
      if(menuButton == null) return null;
      if(menuButton.Controls.Count == 0) return null;

      Panel iconDisplayer = (Panel)menuButton.Controls[0];
      return (Bitmap)iconDisplayer.BackgroundImage;
    }
    set {
      if(menuButton == null) SetupButton(ref menuBtnContainer, ref menuButton, false);
      SetupIcon(menuButton, value);
    }
  }
  public Bitmap OptionsIcon {
    get {
      if(optionsButton == null) return null;
      if(optionsButton.Controls.Count == 0) return null;

      Panel iconDisplayer = (Panel)optionsButton.Controls[0];
      return (Bitmap)iconDisplayer.BackgroundImage;
    }
    set {
      if(optionsButton == null) SetupButton(ref optionsBtnContainer, ref optionsButton, true);
      SetupIcon(optionsButton, value);
    }
  }
  public uint TitleSeparation {
    get => (uint)titleSeparation;
    set {
      titleSeparation = (int)value;
      if(menuButton != null) menuButton.Padding = new Padding(
        optionsOnTheLeft ? titleSeparation : 0, 0,
        !optionsOnTheLeft ? titleSeparation : 0, 0
      );
      if(optionsButton != null) optionsButton.Padding = new Padding(
        !optionsOnTheLeft ? titleSeparation : 0, 0,
        optionsOnTheLeft ? titleSeparation : 0, 0
      );
    }
  }
  public bool OptionsOnTheLeft {
    get => optionsOnTheLeft;
    set {
      if(optionsOnTheLeft == value) return;
      optionsOnTheLeft = value;
      if(menuButton == null) goto CHANGE_OPTIONS_ALIGNMENT;
      menuBtnContainer.Dock = value ? DockStyle.Right : DockStyle.Left;
      menuButton.Padding = new Padding(
        optionsOnTheLeft ? titleSeparation : 0, 0,
        !optionsOnTheLeft ? titleSeparation : 0, 0
      );
      CHANGE_OPTIONS_ALIGNMENT:
      if(optionsButton == null) return;
      optionsBtnContainer.Dock = value ? DockStyle.Left : DockStyle.Right;
      optionsButton.Padding = new Padding(
        !optionsOnTheLeft ? titleSeparation : 0, 0,
        optionsOnTheLeft ? titleSeparation : 0, 0
      );
    }
  }

  public bool ToggleWithMouseDown {
    get => toggleWithMouseDown;
    set {
      if(toggleWithMouseDown == value) return;
      bool previousWithMouseDown = toggleWithMouseDown;
      toggleWithMouseDown = value;
      if(menuButton != null) {
        if(previousWithMouseDown) menuButton.MouseDown -= MenuButton_Toggle;
        if(previousWithMouseDown) menuButton.Click += MenuButton_Toggle;
        if(!previousWithMouseDown) menuButton.Click -= MenuButton_Toggle;
        if(!previousWithMouseDown) menuButton.MouseDown += MenuButton_Toggle;
      }
      if(optionsButton != null) {
        if(previousWithMouseDown) optionsButton.MouseDown -= OptionsButton_Toggle;
        if(previousWithMouseDown) optionsButton.Click += OptionsButton_Toggle;
        if(!previousWithMouseDown) optionsButton.Click -= OptionsButton_Toggle;
        if(!previousWithMouseDown) optionsButton.MouseDown += OptionsButton_Toggle;
      }
    }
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

  Panel menuBtnContainer;
  Panel optionsBtnContainer;
  Panel menuButton;
  Panel optionsButton;
  Label titleLabel;
  TitleAlignment titleAlign;
  int titleSeparation;
  bool optionsOnTheLeft;

  bool toggleWithMouseDown;
  bool menuIsOpen;
  bool optionsIsOpen;

  public TitleHeader() => SetupHeader("");
  public TitleHeader(string title) => SetupHeader(title);

  void SetupHeader(string title) {
    this.BackColor = Color.FromArgb(255, 20, 200, 255);
    this.Dock = DockStyle.Top;
    this.Height = 20;
    this.Padding = new Padding(6, 0, 6, 0);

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

  void SetupButton(ref Panel container, ref Panel button, bool isOptions) {
    if(button != null) throw new Exception("This button is already initialized.");
    if(container != null) throw new Exception("This container is already initialized so it can't be used for this button.");

    container = new Panel();

    button = new Panel();
    button.Padding = new Padding(2);

    bool onTheRight = isOptions;
    onTheRight ^= optionsOnTheLeft;

    container.Dock = onTheRight ? DockStyle.Right : DockStyle.Left;
    container.Padding = new Padding(
      !onTheRight ? titleSeparation : 0, 0,
      onTheRight ? titleSeparation : 0, 0
    );

    container.Controls.Add(button);
    this.Controls.Add(container);

    if(isOptions) button.Paint += OptionsButton_Paint;
    else button.Paint += MenuButton_Paint;

    if(!isOptions) {
      if(toggleWithMouseDown) menuButton.MouseDown += MenuButton_Toggle;
      else menuButton.Click += MenuButton_Toggle;
    }

    if(isOptions) {
      if(toggleWithMouseDown) optionsButton.MouseDown += OptionsButton_Toggle;
      else optionsButton.Click += OptionsButton_Toggle;
    }

    if(!isOptions) button.MouseDown += (s, e) => RunHandler(MenuMouseDown);
    if(!isOptions) button.MouseUp += (s, e) => RunHandler(MenuMouseUp);
    if(!isOptions) button.Click += (s, e) => RunHandler(MenuClicked);

    if(isOptions) button.MouseDown += (s, e) => RunHandler(OptionsMouseDown);
    if(isOptions) button.MouseUp += (s, e) => RunHandler(OptionsMouseUp);
    if(isOptions) button.Click += (s, e) => RunHandler(OptionsClicked);
  }

  void SetupIcon(Panel button, Bitmap icon) {
    button.Controls.Clear();
    if(icon == null) {
      this.Controls.Remove(button.Parent);
      return;
    }

    Panel iconDisplayer = new();
    iconDisplayer.BackgroundImage = icon;
    iconDisplayer.Size = icon.Size;
    iconDisplayer.Padding = new Padding(0);

    button.Controls.Add(iconDisplayer);
    if(this.Controls.Contains(button.Parent)) return;
    this.Controls.Add(button.Parent);
  }

  void CenterAndAnchor(Control control) {
    int position = control.Parent.Height / 2;
    position -= control.Height / 2;
    control.Location = new Point(control.Location.X, position);
    
    bool topAnchor = (control.Anchor & AnchorStyles.Top) != 0;
    bool bottomAnchor = (control.Anchor & AnchorStyles.Bottom) != 0;
    if(topAnchor) control.Anchor ^= AnchorStyles.Top;
    if(bottomAnchor) control.Anchor ^= AnchorStyles.Bottom;
  }

  void MenuButton_Paint(object sender, EventArgs e) {
    menuButton.Paint -= MenuButton_Paint;
    CenterAndAnchor(menuButton);
    menuButton.AutoSize = true;
  }

  void OptionsButton_Paint(object sender, EventArgs e) {
    optionsButton.Paint -= OptionsButton_Paint;
    CenterAndAnchor(optionsButton);
    optionsButton.AutoSize = true;
  }

  void RunHandler(EventHandler handler) {
    if(handler == null) return;
    handler(this, EventArgs.Empty);
  }

  void MenuButton_Toggle(object sender, EventArgs e) => MenuButton_ToggleFunction();
  void OptionsButton_Toggle(object sender, EventArgs e) => OptionsButton_ToggleFunction();

  void MenuButton_ToggleFunction () {
    if(!menuIsOpen) goto OPEN_MENU;
    else goto CLOSE_MENU;
    OPEN_MENU:
    RunHandler(MenuOpened);
    menuIsOpen = true;
    return;
    CLOSE_MENU:
    RunHandler(MenuClosed);
    menuIsOpen = false;
  }

  void OptionsButton_ToggleFunction() {
    if(!optionsIsOpen) goto OPEN_OPTIONS;
    else goto CLOSE_OPTIONS;
    OPEN_OPTIONS:
    RunHandler(OptionsOpened);
    optionsIsOpen = true;
    return;
    CLOSE_OPTIONS:
    RunHandler(OptionsClosed);
    optionsIsOpen = false;
  }
}