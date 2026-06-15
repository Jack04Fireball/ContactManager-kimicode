namespace ContactManager.App.Forms;

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using ContactManager.Core.Helpers;
using ContactManager.Core.Models;
using ContactManager.Core.Services;

/// <summary>
/// Hauptformular der Contact Manager Anwendung.
/// </summary>
public partial class MainForm : Form
{
    private readonly ContactService _service;
    private readonly UserService.User _currentUser;
    private readonly BindingSource _bindingSource;

    /// <summary>
    /// Initialisiert das Hauptformular.
    /// </summary>
    /// <param name="service">Der ContactService.</param>
    /// <param name="currentUser">Der aktuell angemeldete Benutzer.</param>
    public MainForm(ContactService service, UserService.User currentUser)
    {
        _service = service;
        _currentUser = currentUser;
        _bindingSource = new BindingSource();

        InitializeComponent();
        RefreshContactList();
    }

    private void InitializeComponent()
    {
        Text = $"Contact Manager - Angemeldet als {_currentUser.DisplayName}";
        Size = new Size(1100, 700);
        StartPosition = FormStartPosition.CenterScreen;

        var menuStrip = new MenuStrip();
        var fileMenu = new ToolStripMenuItem("Datei");
        var importMenuItem = new ToolStripMenuItem("CSV-Import", null, OnImportCsvClick);
        var exitMenuItem = new ToolStripMenuItem("Beenden", null, (s, e) => Close());
        fileMenu.DropDownItems.Add(importMenuItem);
        fileMenu.DropDownItems.Add(new ToolStripSeparator());
        fileMenu.DropDownItems.Add(exitMenuItem);
        menuStrip.Items.Add(fileMenu);

        var viewMenu = new ToolStripMenuItem("Ansicht");
        var dashboardMenuItem = new ToolStripMenuItem("Dashboard", null, OnDashboardClick);
        viewMenu.DropDownItems.Add(dashboardMenuItem);
        menuStrip.Items.Add(viewMenu);

        MainMenuStrip = menuStrip;
        Controls.Add(menuStrip);

        var topPanel = new Panel
        {
            Dock = DockStyle.Top,
            Height = 80,
            Padding = new Padding(10),
        };

        var searchLabel = new Label
        {
            Text = "Suche:",
            Location = new Point(10, 15),
            AutoSize = true,
        };

        _searchTextBox = new TextBox
        {
            Location = new Point(60, 12),
            Width = 200,
            PlaceholderText = "Name / Vorname",
        };

        var dobLabel = new Label
        {
            Text = "Geburtsdatum:",
            Location = new Point(280, 15),
            AutoSize = true,
        };

        _dateOfBirthPicker = new DateTimePicker
        {
            Location = new Point(370, 12),
            Width = 140,
            Format = DateTimePickerFormat.Short,
            ShowCheckBox = true,
            Checked = false,
        };

        var typeLabel = new Label
        {
            Text = "Typ:",
            Location = new Point(530, 15),
            AutoSize = true,
        };

        _typeComboBox = new ComboBox
        {
            Location = new Point(570, 12),
            Width = 120,
            DropDownStyle = ComboBoxStyle.DropDownList,
        };
        _typeComboBox.Items.AddRange(new object[] { "Alle", "Kunde", "Mitarbeiter" });
        _typeComboBox.SelectedIndex = 0;

        _searchButton = new Button
        {
            Text = "Suchen",
            Location = new Point(710, 10),
            Width = 90,
        };
        _searchButton.Click += OnSearchClick;

        _resetButton = new Button
        {
            Text = "Zurücksetzen",
            Location = new Point(810, 10),
            Width = 100,
        };
        _resetButton.Click += OnResetClick;

        topPanel.Controls.AddRange(new Control[]
        {
            searchLabel, _searchTextBox, dobLabel, _dateOfBirthPicker,
            typeLabel, _typeComboBox, _searchButton, _resetButton,
        });

        _dataGridView = new DataGridView
        {
            Dock = DockStyle.Fill,
            AutoGenerateColumns = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            MultiSelect = false,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize,
        };

        _dataGridView.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = "Id",
            HeaderText = "Id",
            Visible = false,
        });
        _dataGridView.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = "TypeText",
            HeaderText = "Typ",
            Width = 100,
        });
        _dataGridView.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = "FullName",
            HeaderText = "Name",
            Width = 180,
        });
        _dataGridView.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = "DateOfBirthText",
            HeaderText = "Geburtsdatum",
            Width = 110,
        });
        _dataGridView.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = "Email",
            HeaderText = "E-Mail",
            Width = 200,
        });
        _dataGridView.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = "MobilePhone",
            HeaderText = "Mobiltelefon",
            Width = 130,
        });
        _dataGridView.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = "StatusText",
            HeaderText = "Status",
            Width = 80,
        });

        _dataGridView.CellDoubleClick += OnGridDoubleClick;

        var buttonPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Bottom,
            Height = 60,
            Padding = new Padding(10),
            FlowDirection = FlowDirection.LeftToRight,
        };

        _addCustomerButton = new Button { Text = "Neuer Kunde", Width = 110 };
        _addCustomerButton.Click += OnAddCustomerClick;

        _addEmployeeButton = new Button { Text = "Neuer Mitarbeiter", Width = 130 };
        _addEmployeeButton.Click += OnAddEmployeeClick;

        _editButton = new Button { Text = "Bearbeiten", Width = 90 };
        _editButton.Click += OnEditClick;

        _deleteButton = new Button { Text = "Löschen", Width = 80 };
        _deleteButton.Click += OnDeleteClick;

        _toggleStatusButton = new Button { Text = "Aktivieren/Deaktivieren", Width = 160 };
        _toggleStatusButton.Click += OnToggleStatusClick;

        _notesButton = new Button { Text = "Notizen", Width = 80 };
        _notesButton.Click += OnNotesClick;

        _historyButton = new Button { Text = "Mutationen", Width = 90 };
        _historyButton.Click += OnHistoryClick;

        _dashboardButton = new Button { Text = "Dashboard", Width = 90 };
        _dashboardButton.Click += OnDashboardClick;

        buttonPanel.Controls.AddRange(new Control[]
        {
            _addCustomerButton, _addEmployeeButton, _editButton, _deleteButton,
            _toggleStatusButton, _notesButton, _historyButton, _dashboardButton,
        });

        _statusStrip = new StatusStrip();
        _statusLabel = new ToolStripStatusLabel("Bereit");
        _statusStrip.Items.Add(_statusLabel);

        var gridPanel = new Panel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(10, 0, 10, 0),
        };
        gridPanel.Controls.Add(_dataGridView);

        Controls.Add(gridPanel);
        Controls.Add(buttonPanel);
        Controls.Add(topPanel);
        Controls.Add(_statusStrip);
    }

    private void RefreshContactList()
    {
        var contacts = _service.GetAllContacts()
            .Select(MapToViewModel)
            .ToList();

        _bindingSource.DataSource = contacts;
        _dataGridView.DataSource = _bindingSource;
        _statusLabel.Text = $"{contacts.Count} Kontakt(e) geladen.";
    }

    private void OnSearchClick(object? sender, EventArgs e)
    {
        DateTime? dob = _dateOfBirthPicker.Checked ? _dateOfBirthPicker.Value : null;
        string type = _typeComboBox.SelectedItem?.ToString() switch
        {
            "Kunde" => "customer",
            "Mitarbeiter" => "employee",
            _ => string.Empty,
        };

        var contacts = _service.Search(_searchTextBox.Text, dob, type)
            .Select(MapToViewModel)
            .ToList();

        _bindingSource.DataSource = contacts;
        _dataGridView.DataSource = _bindingSource;
        _statusLabel.Text = $"{contacts.Count} Kontakt(e) gefunden.";
    }

    private void OnResetClick(object? sender, EventArgs e)
    {
        _searchTextBox.Text = string.Empty;
        _dateOfBirthPicker.Checked = false;
        _typeComboBox.SelectedIndex = 0;
        RefreshContactList();
    }

    private void OnAddCustomerClick(object? sender, EventArgs e)
    {
        using var form = new CustomerForm();
        if (form.ShowDialog(this) == DialogResult.OK)
        {
            try
            {
                _service.AddContact(form.Customer);
                RefreshContactList();
            }
            catch (ValidationException ex)
            {
                MessageBox.Show(ex.Message, "Validierungsfehler", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Fehler beim Speichern: {ex.Message}", "Fehler", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    private void OnAddEmployeeClick(object? sender, EventArgs e)
    {
        using var form = new EmployeeForm();
        if (form.ShowDialog(this) == DialogResult.OK)
        {
            try
            {
                _service.AddContact(form.Employee);
                RefreshContactList();
            }
            catch (ValidationException ex)
            {
                MessageBox.Show(ex.Message, "Validierungsfehler", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Fehler beim Speichern: {ex.Message}", "Fehler", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    private void OnEditClick(object? sender, EventArgs e)
    {
        var contact = GetSelectedContact();
        if (contact == null)
        {
            MessageBox.Show("Bitte wählen Sie einen Kontakt aus.", "Hinweis", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        try
        {
            if (contact is Customer customer)
            {
                using var form = new CustomerForm(customer);
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    _service.UpdateContact(form.Customer);
                    RefreshContactList();
                }
            }
            else if (contact is Employee employee)
            {
                using var form = new EmployeeForm(employee);
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    _service.UpdateContact(form.Employee);
                    RefreshContactList();
                }
            }
        }
        catch (ValidationException ex)
        {
            MessageBox.Show(ex.Message, "Validierungsfehler", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Fehler beim Aktualisieren: {ex.Message}", "Fehler", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void OnDeleteClick(object? sender, EventArgs e)
    {
        var contact = GetSelectedContact();
        if (contact == null)
        {
            MessageBox.Show("Bitte wählen Sie einen Kontakt aus.", "Hinweis", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var result = MessageBox.Show(
            $"Möchten Sie '{contact.FullName}' wirklich löschen?",
            "Löschen bestätigen",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (result == DialogResult.Yes)
        {
            try
            {
                _service.DeleteContact(contact.Id);
                RefreshContactList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Fehler beim Löschen: {ex.Message}", "Fehler", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    private void OnToggleStatusClick(object? sender, EventArgs e)
    {
        var contact = GetSelectedContact();
        if (contact == null)
        {
            MessageBox.Show("Bitte wählen Sie einen Kontakt aus.", "Hinweis", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        try
        {
            bool activate = contact.Status == ContactStatus.Passive;
            string action = activate ? "aktivieren" : "deaktivieren";
            var result = MessageBox.Show(
                $"Möchten Sie '{contact.FullName}' wirklich {action}?",
                "Status ändern",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                _service.SetContactStatus(contact.Id, activate);
                RefreshContactList();
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Fehler beim Ändern des Status: {ex.Message}", "Fehler", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void OnNotesClick(object? sender, EventArgs e)
    {
        var contact = GetSelectedContact();
        if (contact is not Customer customer)
        {
            MessageBox.Show("Notizen sind nur für Kunden verfügbar.", "Hinweis", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var form = new NotesForm(customer, _service);
        form.ShowDialog(this);
        RefreshContactList();
    }

    private void OnHistoryClick(object? sender, EventArgs e)
    {
        var contact = GetSelectedContact();
        if (contact == null)
        {
            MessageBox.Show("Bitte wählen Sie einen Kontakt aus.", "Hinweis", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var form = new MutationHistoryForm(contact);
        form.ShowDialog(this);
    }

    private void OnDashboardClick(object? sender, EventArgs e)
    {
        using var form = new DashboardForm(_service);
        form.ShowDialog(this);
    }

    private void OnImportCsvClick(object? sender, EventArgs e)
    {
        using var dialog = new OpenFileDialog
        {
            Filter = "CSV-Dateien (*.csv)|*.csv|Alle Dateien (*.*)|*.*",
            Title = "Kontakte aus CSV importieren",
        };

        if (dialog.ShowDialog(this) == DialogResult.OK)
        {
            try
            {
                int count = CsvImportService.Import(dialog.FileName, _service);
                MessageBox.Show($"{count} Kontakt(e) erfolgreich importiert.", "Import erfolgreich", MessageBoxButtons.OK, MessageBoxIcon.Information);
                RefreshContactList();
            }
            catch (ValidationException ex)
            {
                MessageBox.Show(ex.Message, "Validierungsfehler", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Fehler beim Import: {ex.Message}", "Fehler", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    private void OnGridDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0)
        {
            OnEditClick(sender, e);
        }
    }

    private Contact? GetSelectedContact()
    {
        if (_dataGridView.SelectedRows.Count == 0)
        {
            return null;
        }

        var row = _dataGridView.SelectedRows[0];
        if (row.DataBoundItem is ContactViewModel vm)
        {
            return _service.GetAllContacts().FirstOrDefault(c => c.Id == vm.Id);
        }

        return null;
    }

    private static ContactViewModel MapToViewModel(Contact contact)
    {
        return new ContactViewModel
        {
            Id = contact.Id,
            TypeText = contact is Customer ? "Kunde" : "Mitarbeiter",
            FullName = contact.FullName,
            DateOfBirthText = contact.DateOfBirth?.ToString("dd.MM.yyyy") ?? string.Empty,
            Email = contact.Email,
            MobilePhone = contact.MobilePhone,
            StatusText = contact.Status == ContactStatus.Active ? "Aktiv" : "Passiv",
        };
    }

    private TextBox _searchTextBox = null!;
    private DateTimePicker _dateOfBirthPicker = null!;
    private ComboBox _typeComboBox = null!;
    private Button _searchButton = null!;
    private Button _resetButton = null!;
    private DataGridView _dataGridView = null!;
    private Button _addCustomerButton = null!;
    private Button _addEmployeeButton = null!;
    private Button _editButton = null!;
    private Button _deleteButton = null!;
    private Button _toggleStatusButton = null!;
    private Button _notesButton = null!;
    private Button _historyButton = null!;
    private Button _dashboardButton = null!;
    private StatusStrip _statusStrip = null!;
    private ToolStripStatusLabel _statusLabel = null!;

    private class ContactViewModel
    {
        public Guid Id { get; set; }
        public string TypeText { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string DateOfBirthText { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string MobilePhone { get; set; } = string.Empty;
        public string StatusText { get; set; } = string.Empty;
    }
}
