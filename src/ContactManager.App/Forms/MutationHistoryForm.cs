namespace ContactManager.App.Forms;

using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using ContactManager.Core.Models;

/// <summary>
/// Formular zur Anzeige der Mutationshistorie.
/// </summary>
public partial class MutationHistoryForm : Form
{
    /// <summary>
    /// Erzeugt ein Mutationshistorie-Formular.
    /// </summary>
    public MutationHistoryForm(Contact contact)
    {
        InitializeComponent();
        Text = $"Mutationshistorie für {contact.FullName}";
        LoadHistory(contact);
    }

    private void InitializeComponent()
    {
        Size = new Size(700, 400);
        StartPosition = FormStartPosition.CenterParent;

        _listBox = new ListBox
        {
            Dock = DockStyle.Fill,
            HorizontalScrollbar = true,
        };

        Controls.Add(_listBox);
    }

    private void LoadHistory(Contact contact)
    {
        _listBox.Items.Clear();
        var entries = contact.MutationHistory.OrderByDescending(m => m.ChangedAt).ToList();
        if (entries.Count == 0)
        {
            _listBox.Items.Add("Keine Mutationen vorhanden.");
            return;
        }

        foreach (var entry in entries)
        {
            _listBox.Items.Add(entry.ToString());
        }
    }

    private ListBox _listBox = null!;
}
