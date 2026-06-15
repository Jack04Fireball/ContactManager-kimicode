namespace ContactManager.Core.Models;

using System;

/// <summary>
/// Repräsentiert einen Eintrag in der Mutationshistorie eines Kontakts.
/// </summary>
public class MutationEntry
{
    /// <summary>
    /// Eindeutige Id des Mutations-Eintrags.
    /// </summary>
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>
    /// Zeitpunkt der Mutation.
    /// </summary>
    public DateTime ChangedAt { get; set; } = DateTime.Now;

    /// <summary>
    /// Name des geänderten Feldes.
    /// </summary>
    public string FieldName { get; set; } = string.Empty;

    /// <summary>
    /// Wert vor der Mutation.
    /// </summary>
    public string? OldValue { get; set; }

    /// <summary>
    /// Wert nach der Mutation.
    /// </summary>
    public string? NewValue { get; set; }

    /// <summary>
    /// Benutzer, der die Mutation durchgeführt hat.
    /// </summary>
    public string ChangedBy { get; set; } = string.Empty;

    /// <inheritdoc />
    public override string ToString()
    {
        return $"{ChangedAt:dd.MM.yyyy HH:mm} - {FieldName}: '{OldValue}' → '{NewValue}' ({ChangedBy})";
    }
}
