namespace ContactManager.App.Forms;

using System;
using System.Drawing;
using System.Windows.Forms;
using ContactManager.Core.Models;

/// <summary>
/// Formular zum Erfassen/Bearbeiten eines Kunden.
/// </summary>
public partial class CustomerForm : Form
{
    /// <summary>
    /// Der verwaltete Kunde.
    /// </summary>
    public Customer Customer { get; private set; }

    /// <summary>
    /// Erzeugt ein Formular für einen neuen Kunden.
    /// </summary>
    public CustomerForm()
    {
        Customer = new Customer();
        InitializeComponent();
    }

    /// <summary>
    /// Erzeugt ein Formular zum Bearbeiten eines Kunden.
    /// </summary>
    public CustomerForm(Customer customer)
    {
        Customer = customer;
        InitializeComponent();
        LoadData();
    }

    private void InitializeComponent()
    {
        Text = Customer.Id == Guid.Empty ? "Neuer Kunde" : "Kunde bearbeiten";
        Size = new Size(500, 420);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;

        var panel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(15),
            ColumnCount = 2,
            RowCount = 10,
        };
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65F));

        for (int i = 0; i < 9; i++)
        {
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
        }
        panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));

        _salutationComboBox = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
        _salutationComboBox.Items.AddRange(Enum.GetNames(typeof(Salutation)));

        _titleTextBox = new TextBox();
        _firstNameTextBox = new TextBox();
        _lastNameTextBox = new TextBox();
        _dateOfBirthPicker = new DateTimePicker { Format = DateTimePickerFormat.Short, ShowCheckBox = true, Checked = false };
        _genderComboBox = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
        _genderComboBox.Items.AddRange(Enum.GetNames(typeof(Gender)));
        _businessPhoneTextBox = new TextBox();
        _mobilePhoneTextBox = new TextBox();
        _emailTextBox = new TextBox();
        _statusComboBox = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
        _statusComboBox.Items.AddRange(Enum.GetNames(typeof(ContactStatus)));
        _statusComboBox.SelectedIndex = 0;

        int row = 0;
        AddRow(panel, "Anrede:", _salutationComboBox, row++);
        AddRow(panel, "Titel:", _titleTextBox, row++);
        AddRow(panel, "Vorname *:", _firstNameTextBox, row++);
        AddRow(panel, "Nachname *:", _lastNameTextBox, row++);
        AddRow(panel, "Geburtsdatum:", _dateOfBirthPicker, row++);
        AddRow(panel, "Geschlecht:", _genderComboBox, row++);
        AddRow(panel, "Telefon Geschäft:", _businessPhoneTextBox, row++);
        AddRow(panel, "Mobiltelefon:", _mobilePhoneTextBox, row++);
        AddRow(panel, "E-Mail:", _emailTextBox, row++);
        AddRow(panel, "Status:", _statusComboBox, row++);

        var buttonPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Bottom,
            Height = 50,
            FlowDirection = FlowDirection.RightToLeft,
            Padding = new Padding(10),
        };

        var cancelButton = new Button { Text = "Abbrechen", DialogResult = DialogResult.Cancel, Width = 90 };
        var saveButton = new Button { Text = "Speichern", DialogResult = DialogResult.OK, Width = 90 };
        saveButton.Click += OnSaveClick;

        buttonPanel.Controls.Add(cancelButton);
        buttonPanel.Controls.Add(saveButton);

        Controls.Add(panel);
        Controls.Add(buttonPanel);
        AcceptButton = saveButton;
        CancelButton = cancelButton;
    }

    private static void AddRow(TableLayoutPanel panel, string labelText, Control control, int row)
    {
        var label = new Label
        {
            Text = labelText,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
        };
        control.Dock = DockStyle.Fill;
        panel.Controls.Add(label, 0, row);
        panel.Controls.Add(control, 1, row);
    }

    private void LoadData()
    {
        _salutationComboBox.SelectedItem = Customer.Salutation.ToString();
        _titleTextBox.Text = Customer.Title;
        _firstNameTextBox.Text = Customer.FirstName;
        _lastNameTextBox.Text = Customer.LastName;
        _dateOfBirthPicker.Value = Customer.DateOfBirth ?? DateTime.Now.AddYears(-30);
        _dateOfBirthPicker.Checked = Customer.DateOfBirth.HasValue;
        _genderComboBox.SelectedItem = Customer.Gender.ToString();
        _businessPhoneTextBox.Text = Customer.BusinessPhone;
        _mobilePhoneTextBox.Text = Customer.MobilePhone;
        _emailTextBox.Text = Customer.Email;
        _statusComboBox.SelectedItem = Customer.Status.ToString();
    }

    private void OnSaveClick(object? sender, EventArgs e)
    {
        Customer.Salutation = Enum.Parse<Salutation>(_salutationComboBox.SelectedItem?.ToString() ?? nameof(Salutation.Mr));
        Customer.Title = _titleTextBox.Text.Trim();
        Customer.FirstName = _firstNameTextBox.Text.Trim();
        Customer.LastName = _lastNameTextBox.Text.Trim();
        Customer.DateOfBirth = _dateOfBirthPicker.Checked ? _dateOfBirthPicker.Value : null;
        Customer.Gender = Enum.Parse<Gender>(_genderComboBox.SelectedItem?.ToString() ?? nameof(Gender.Male));
        Customer.BusinessPhone = _businessPhoneTextBox.Text.Trim();
        Customer.MobilePhone = _mobilePhoneTextBox.Text.Trim();
        Customer.Email = _emailTextBox.Text.Trim();
        Customer.Status = Enum.Parse<ContactStatus>(_statusComboBox.SelectedItem?.ToString() ?? nameof(ContactStatus.Active));
    }

    private ComboBox _salutationComboBox = null!;
    private TextBox _titleTextBox = null!;
    private TextBox _firstNameTextBox = null!;
    private TextBox _lastNameTextBox = null!;
    private DateTimePicker _dateOfBirthPicker = null!;
    private ComboBox _genderComboBox = null!;
    private TextBox _businessPhoneTextBox = null!;
    private TextBox _mobilePhoneTextBox = null!;
    private TextBox _emailTextBox = null!;
    private ComboBox _statusComboBox = null!;
}
