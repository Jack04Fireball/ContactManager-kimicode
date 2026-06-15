namespace ContactManager.App.Forms;

using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using ContactManager.Core.Models;
using ContactManager.Core.Services;

/// <summary>
/// Formular für Kundennotizen.
/// </summary>
public partial class NotesForm : Form
{
    private readonly Customer _customer;
    private readonly ContactService _service;

    /// <summary>
    /// Erzeugt ein Notizen-Formular.
    /// </summary>
    public NotesForm(Customer customer, ContactService service)
    {
        _customer = customer;
        _service = service;
        InitializeComponent();
        RefreshNotes();
    }

    private void InitializeComponent()
    {
        Text = $"Notizen für {_customer.FullName}";
        Size = new Size(600, 500);
        StartPosition = FormStartPosition.CenterParent;

        var topPanel = new Panel
        {
            Dock = DockStyle.Top,
            Height = 120,
            Padding = new Padding(10),
        };

        var authorLabel = new Label
        {
            Text = "Autor:",
            Location = new Point(10, 15),
            AutoSize = true,
        };

        _authorTextBox = new TextBox
        {
            Location = new Point(70, 12),
            Width = 200,
            Text = Environment.UserName,
        };

        var contentLabel = new Label
        {
            Text = "Notiz:",
            Location = new Point(10, 45),
            AutoSize = true,
        };

        _contentTextBox = new TextBox
        {
            Location = new Point(70, 42),
            Width = 480,
            Height = 60,
            Multiline = true,
            ScrollBars = ScrollBars.Vertical,
        };

        _addButton = new Button
        {
            Text = "Notiz hinzufügen",
            Location = new Point(70, 110),
            Width = 140,
        };
        _addButton.Click += OnAddClick;

        topPanel.Controls.AddRange(new Control[] { authorLabel, _authorTextBox, contentLabel, _contentTextBox, _addButton });

        _notesListBox = new ListBox
        {
            Dock = DockStyle.Fill,
            HorizontalScrollbar = true,
        };

        Controls.Add(_notesListBox);
        Controls.Add(topPanel);
    }

    private void RefreshNotes()
    {
        _notesListBox.Items.Clear();
        foreach (var note in _customer.Notes.OrderByDescending(n => n.CreatedAt))
        {
            _notesListBox.Items.Add(note.ToString());
        }
    }

    private void OnAddClick(object? sender, EventArgs e)
    {
        try
        {
            _service.AddNoteToCustomer(_customer.Id, _contentTextBox.Text, _authorTextBox.Text);
            _contentTextBox.Text = string.Empty;
            RefreshNotes();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Fehler beim Hinzufügen der Notiz: {ex.Message}", "Fehler", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private TextBox _authorTextBox = null!;
    private TextBox _contentTextBox = null!;
    private Button _addButton = null!;
    private ListBox _notesListBox = null!;
}
