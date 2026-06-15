namespace ContactManager.App.Forms;

using System;
using System.Drawing;
using System.Windows.Forms;
using ContactManager.Core.Models;

/// <summary>
/// Formular zum Erfassen/Bearbeiten eines Mitarbeiters.
/// </summary>
public partial class EmployeeForm : Form
{
    /// <summary>
    /// Der verwaltete Mitarbeiter.
    /// </summary>
    public Employee Employee { get; private set; }

    /// <summary>
    /// Erzeugt ein Formular für einen neuen Mitarbeiter.
    /// </summary>
    public EmployeeForm()
    {
        Employee = new Employee();
        InitializeComponent();
    }

    /// <summary>
    /// Erzeugt ein Formular zum Bearbeiten eines Mitarbeiters.
    /// </summary>
    public EmployeeForm(Employee employee)
    {
        Employee = employee;
        InitializeComponent();
        LoadData();
    }

    private void InitializeComponent()
    {
        Text = Employee.Id == Guid.Empty ? "Neuer Mitarbeiter" : "Mitarbeiter bearbeiten";
        Size = new Size(560, 620);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;

        var scrollPanel = new Panel
        {
            Dock = DockStyle.Fill,
            AutoScroll = true,
            Padding = new Padding(10),
        };

        var panel = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            Padding = new Padding(5),
            ColumnCount = 2,
            RowCount = 23,
            Width = 500,
        };
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38F));
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62F));

        for (int i = 0; i < 22; i++)
        {
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
        }
        panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));

        _employeeNumberLabel = new Label { Text = "Wird automatisch vergeben", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft };
        _departmentTextBox = new TextBox();
        _ahvTextBox = new TextBox();
        _firstNameTextBox = new TextBox();
        _lastNameTextBox = new TextBox();
        _dateOfBirthPicker = new DateTimePicker { Format = DateTimePickerFormat.Short, ShowCheckBox = true, Checked = false };
        _genderComboBox = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
        _genderComboBox.Items.AddRange(Enum.GetNames(typeof(Gender)));
        _residenceTextBox = new TextBox();
        _nationalityTextBox = new TextBox();
        _addressTextBox = new TextBox();
        _zipCodeTextBox = new TextBox();
        _mobilePhoneTextBox = new TextBox();
        _entryDatePicker = new DateTimePicker { Format = DateTimePickerFormat.Short, ShowCheckBox = true, Checked = false };
        _exitDatePicker = new DateTimePicker { Format = DateTimePickerFormat.Short, ShowCheckBox = true, Checked = false };
        _employmentRateNumeric = new NumericUpDown { Minimum = 0, Maximum = 100, Value = 100, DecimalPlaces = 0 };
        _roleTextBox = new TextBox();
        _managementLevelNumeric = new NumericUpDown { Minimum = 0, Maximum = 5, Value = 0, DecimalPlaces = 0 };
        _apprenticeshipYearsNumeric = new NumericUpDown { Minimum = 0, Maximum = 10, Value = 0, DecimalPlaces = 0 };
        _currentApprenticeshipYearNumeric = new NumericUpDown { Minimum = 0, Maximum = 10, Value = 0, DecimalPlaces = 0 };
        _businessAddressTextBox = new TextBox();
        _businessPhoneTextBox = new TextBox();
        _emailTextBox = new TextBox();
        _statusComboBox = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
        _statusComboBox.Items.AddRange(Enum.GetNames(typeof(ContactStatus)));
        _statusComboBox.SelectedIndex = 0;

        int row = 0;
        AddRow(panel, "Mitarbeiternummer:", _employeeNumberLabel, row++);
        AddRow(panel, "Abteilung:", _departmentTextBox, row++);
        AddRow(panel, "AHV-Nummer:", _ahvTextBox, row++);
        AddRow(panel, "Vorname *:", _firstNameTextBox, row++);
        AddRow(panel, "Nachname *:", _lastNameTextBox, row++);
        AddRow(panel, "Geburtsdatum:", _dateOfBirthPicker, row++);
        AddRow(panel, "Geschlecht:", _genderComboBox, row++);
        AddRow(panel, "Wohnort:", _residenceTextBox, row++);
        AddRow(panel, "Nationalität:", _nationalityTextBox, row++);
        AddRow(panel, "Adresse:", _addressTextBox, row++);
        AddRow(panel, "Postleitzahl:", _zipCodeTextBox, row++);
        AddRow(panel, "Mobiltelefon:", _mobilePhoneTextBox, row++);
        AddRow(panel, "Eintrittsdatum:", _entryDatePicker, row++);
        AddRow(panel, "Austrittsdatum:", _exitDatePicker, row++);
        AddRow(panel, "Beschäftigungsgrad (%):", _employmentRateNumeric, row++);
        AddRow(panel, "Rolle:", _roleTextBox, row++);
        AddRow(panel, "Kaderstufe (0-5):", _managementLevelNumeric, row++);
        AddRow(panel, "Lehrjahre:", _apprenticeshipYearsNumeric, row++);
        AddRow(panel, "Aktuelles Lehrjahr:", _currentApprenticeshipYearNumeric, row++);
        AddRow(panel, "Geschäftsadresse:", _businessAddressTextBox, row++);
        AddRow(panel, "Telefon Geschäft:", _businessPhoneTextBox, row++);
        AddRow(panel, "E-Mail:", _emailTextBox, row++);
        AddRow(panel, "Status:", _statusComboBox, row++);

        scrollPanel.Controls.Add(panel);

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

        Controls.Add(scrollPanel);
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
        _employeeNumberLabel.Text = Employee.EmployeeNumber.ToString();
        _departmentTextBox.Text = Employee.Department;
        _ahvTextBox.Text = Employee.AhvNumber;
        _firstNameTextBox.Text = Employee.FirstName;
        _lastNameTextBox.Text = Employee.LastName;
        _dateOfBirthPicker.Value = Employee.DateOfBirth ?? DateTime.Now.AddYears(-30);
        _dateOfBirthPicker.Checked = Employee.DateOfBirth.HasValue;
        _genderComboBox.SelectedItem = Employee.Gender.ToString();
        _residenceTextBox.Text = Employee.Residence;
        _nationalityTextBox.Text = Employee.Nationality;
        _addressTextBox.Text = Employee.Address;
        _zipCodeTextBox.Text = Employee.ZipCode;
        _mobilePhoneTextBox.Text = Employee.MobilePhone;
        _entryDatePicker.Value = Employee.EntryDate ?? DateTime.Now;
        _entryDatePicker.Checked = Employee.EntryDate.HasValue;
        _exitDatePicker.Value = Employee.ExitDate ?? DateTime.Now;
        _exitDatePicker.Checked = Employee.ExitDate.HasValue;
        _employmentRateNumeric.Value = Employee.EmploymentRate;
        _roleTextBox.Text = Employee.Role;
        _managementLevelNumeric.Value = Employee.ManagementLevel;
        _apprenticeshipYearsNumeric.Value = Employee.ApprenticeshipYears ?? 0;
        _currentApprenticeshipYearNumeric.Value = Employee.CurrentApprenticeshipYear ?? 0;
        _businessAddressTextBox.Text = Employee.BusinessAddress;
        _businessPhoneTextBox.Text = Employee.BusinessPhone;
        _emailTextBox.Text = Employee.Email;
        _statusComboBox.SelectedItem = Employee.Status.ToString();
    }

    private void OnSaveClick(object? sender, EventArgs e)
    {
        Employee.Department = _departmentTextBox.Text.Trim();
        Employee.AhvNumber = _ahvTextBox.Text.Trim();
        Employee.FirstName = _firstNameTextBox.Text.Trim();
        Employee.LastName = _lastNameTextBox.Text.Trim();
        Employee.DateOfBirth = _dateOfBirthPicker.Checked ? _dateOfBirthPicker.Value : null;
        Employee.Gender = Enum.Parse<Gender>(_genderComboBox.SelectedItem?.ToString() ?? nameof(Gender.Male));
        Employee.Residence = _residenceTextBox.Text.Trim();
        Employee.Nationality = _nationalityTextBox.Text.Trim();
        Employee.Address = _addressTextBox.Text.Trim();
        Employee.ZipCode = _zipCodeTextBox.Text.Trim();
        Employee.MobilePhone = _mobilePhoneTextBox.Text.Trim();
        Employee.EntryDate = _entryDatePicker.Checked ? _entryDatePicker.Value : null;
        Employee.ExitDate = _exitDatePicker.Checked ? _exitDatePicker.Value : null;
        Employee.EmploymentRate = (int)_employmentRateNumeric.Value;
        Employee.Role = _roleTextBox.Text.Trim();
        Employee.ManagementLevel = (int)_managementLevelNumeric.Value;
        Employee.ApprenticeshipYears = _apprenticeshipYearsNumeric.Value > 0 ? (int?)_apprenticeshipYearsNumeric.Value : null;
        Employee.CurrentApprenticeshipYear = _currentApprenticeshipYearNumeric.Value > 0 ? (int?)_currentApprenticeshipYearNumeric.Value : null;
        Employee.BusinessAddress = _businessAddressTextBox.Text.Trim();
        Employee.BusinessPhone = _businessPhoneTextBox.Text.Trim();
        Employee.Email = _emailTextBox.Text.Trim();
        Employee.Status = Enum.Parse<ContactStatus>(_statusComboBox.SelectedItem?.ToString() ?? nameof(ContactStatus.Active));
    }

    private Label _employeeNumberLabel = null!;
    private TextBox _departmentTextBox = null!;
    private TextBox _ahvTextBox = null!;
    private TextBox _firstNameTextBox = null!;
    private TextBox _lastNameTextBox = null!;
    private DateTimePicker _dateOfBirthPicker = null!;
    private ComboBox _genderComboBox = null!;
    private TextBox _residenceTextBox = null!;
    private TextBox _nationalityTextBox = null!;
    private TextBox _addressTextBox = null!;
    private TextBox _zipCodeTextBox = null!;
    private TextBox _mobilePhoneTextBox = null!;
    private DateTimePicker _entryDatePicker = null!;
    private DateTimePicker _exitDatePicker = null!;
    private NumericUpDown _employmentRateNumeric = null!;
    private TextBox _roleTextBox = null!;
    private NumericUpDown _managementLevelNumeric = null!;
    private NumericUpDown _apprenticeshipYearsNumeric = null!;
    private NumericUpDown _currentApprenticeshipYearNumeric = null!;
    private TextBox _businessAddressTextBox = null!;
    private TextBox _businessPhoneTextBox = null!;
    private TextBox _emailTextBox = null!;
    private ComboBox _statusComboBox = null!;
}
