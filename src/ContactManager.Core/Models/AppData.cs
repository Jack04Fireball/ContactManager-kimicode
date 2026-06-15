namespace ContactManager.Core.Models;

using System;
using System.Collections.Generic;

/// <summary>
/// Zentraler Datencontainer für die Anwendung.
/// </summary>
public class AppData
{
    /// <summary>
    /// Liste aller Kontakte.
    /// </summary>
    public List<Contact> Contacts { get; set; } = new List<Contact>();

    /// <summary>
    /// Letzte vergebene Mitarbeiternummer.
    /// </summary>
    public int LastEmployeeNumber { get; set; } = 1000;

    /// <summary>
    /// Zeitpunkt der letzten Speicherung.
    /// </summary>
    public DateTime LastSaved { get; set; } = DateTime.Now;
}
