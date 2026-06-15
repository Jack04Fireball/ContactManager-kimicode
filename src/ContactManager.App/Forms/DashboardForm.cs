namespace ContactManager.App.Forms;

using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using ContactManager.Core.Models;
using ContactManager.Core.Services;

/// <summary>
/// Dashboard mit Kennzahlen.
/// </summary>
public partial class DashboardForm : Form
{
    private readonly ContactService _service;

    /// <summary>
    /// Erzeugt ein neues Dashboard.
    /// </summary>
    public DashboardForm(ContactService service)
    {
        _service = service;
        InitializeComponent();
        LoadDashboardData();
    }

    private void InitializeComponent()
    {
        Text = "Dashboard";
        Size = new Size(500, 400);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;

        var panel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(20),
            ColumnCount = 2,
            RowCount = 7,
        };

        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));

        for (int i = 0; i < 7; i++)
        {
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 35F));
        }

        _totalLabel = CreateValueLabel();
        _customerLabel = CreateValueLabel();
        _employeeLabel = CreateValueLabel();
        _activeLabel = CreateValueLabel();
        _passiveLabel = CreateValueLabel();
        _apprenticeLabel = CreateValueLabel();
        _notesLabel = CreateValueLabel();

        AddRow(panel, "Gesamtkontakte:", _totalLabel, 0);
        AddRow(panel, "Kunden:", _customerLabel, 1);
        AddRow(panel, "Mitarbeiter:", _employeeLabel, 2);
        AddRow(panel, "Aktive Kontakte:", _activeLabel, 3);
        AddRow(panel, "Passive Kontakte:", _passiveLabel, 4);
        AddRow(panel, "Lernende:", _apprenticeLabel, 5);
        AddRow(panel, "Kundennotizen:", _notesLabel, 6);

        var closeButton = new Button
        {
            Text = "Schliessen",
            DialogResult = DialogResult.OK,
            Dock = DockStyle.Bottom,
            Height = 40,
        };

        Controls.Add(panel);
        Controls.Add(closeButton);
        AcceptButton = closeButton;
    }

    private static Label CreateValueLabel()
    {
        return new Label
        {
            Font = new Font("Segoe UI", 12F, FontStyle.Bold),
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
        };
    }

    private static void AddRow(TableLayoutPanel panel, string labelText, Label valueLabel, int row)
    {
        var label = new Label
        {
            Text = labelText,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
        };
        panel.Controls.Add(label, 0, row);
        panel.Controls.Add(valueLabel, 1, row);
    }

    private void LoadDashboardData()
    {
        var contacts = _service.GetAllContacts();
        var customers = contacts.OfType<Customer>().ToList();
        var employees = contacts.OfType<Employee>().ToList();

        _totalLabel.Text = contacts.Count.ToString();
        _customerLabel.Text = customers.Count.ToString();
        _employeeLabel.Text = employees.Count.ToString();
        _activeLabel.Text = contacts.Count(c => c.Status == ContactStatus.Active).ToString();
        _passiveLabel.Text = contacts.Count(c => c.Status == ContactStatus.Passive).ToString();
        _apprenticeLabel.Text = employees.Count(e => e.ApprenticeshipYears.HasValue).ToString();
        _notesLabel.Text = customers.Sum(c => c.Notes.Count).ToString();
    }

    private Label _totalLabel = null!;
    private Label _customerLabel = null!;
    private Label _employeeLabel = null!;
    private Label _activeLabel = null!;
    private Label _passiveLabel = null!;
    private Label _apprenticeLabel = null!;
    private Label _notesLabel = null!;
}
