namespace ContactManager.Core.Models;

using System;

/// <summary>
/// Repräsentiert eine Notiz zu einem Kundenkontakt.
/// </summary>
public class ContactNote
{
    /// <summary>
    /// Eindeutige Id der Notiz.
    /// </summary>
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>
    /// Zeitpunkt der Erstellung.
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    /// <summary>
    /// Autor der Notiz.
    /// </summary>
    public string Author { get; set; } = string.Empty;

    /// <summary>
    /// Inhalt der Notiz.
    /// </summary>
    public string Content { get; set; } = string.Empty;

    /// <inheritdoc />
    public override string ToString()
    {
        return $"{CreatedAt:dd.MM.yyyy HH:mm} - {Author}: {Content}";
    }
}
