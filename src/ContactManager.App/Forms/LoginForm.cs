namespace ContactManager.App.Forms;

using System;
using System.Drawing;
using System.Windows.Forms;
using ContactManager.Core.Services;

/// <summary>
/// Login-Dialog für die Anwendung.
/// </summary>
public partial class LoginForm : Form
{
    private readonly UserService _userService;

    /// <summary>
    /// Der angemeldete Benutzer nach erfolgreichem Login.
    /// </summary>
    public UserService.User? AngemeldeterBenutzer { get; private set; }

    /// <summary>
    /// Erzeugt ein neues LoginForm.
    /// </summary>
    /// <param name="userService">Der UserService.</param>
    public LoginForm(UserService userService)
    {
        _userService = userService;
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        Text = "Contact Manager - Login";
        Size = new Size(400, 220);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;

        var panel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(20),
            ColumnCount = 2,
            RowCount = 3,
        };
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65F));
        panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 35F));
        panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 35F));
        panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 45F));

        _userNameTextBox = new TextBox { Dock = DockStyle.Fill };
        _passwordTextBox = new TextBox { Dock = DockStyle.Fill, PasswordChar = '*' };

        panel.Controls.Add(new Label { Text = "Benutzername:", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft }, 0, 0);
        panel.Controls.Add(_userNameTextBox, 1, 0);
        panel.Controls.Add(new Label { Text = "Passwort:", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft }, 0, 1);
        panel.Controls.Add(_passwordTextBox, 1, 1);

        _loginButton = new Button { Text = "Anmelden", Width = 100 };
        _loginButton.Click += OnLoginClick;

        var buttonPanel = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft };
        buttonPanel.Controls.Add(_loginButton);
        panel.Controls.Add(buttonPanel, 1, 2);

        Controls.Add(panel);
        AcceptButton = _loginButton;
    }

    private void OnLoginClick(object? sender, EventArgs e)
    {
        var user = _userService.Authenticate(_userNameTextBox.Text, _passwordTextBox.Text);
        if (user == null)
        {
            MessageBox.Show("Benutzername oder Passwort ist falsch.", "Login fehlgeschlagen", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        AngemeldeterBenutzer = user;
        DialogResult = DialogResult.OK;
        Close();
    }

    private TextBox _userNameTextBox = null!;
    private TextBox _passwordTextBox = null!;
    private Button _loginButton = null!;
}
