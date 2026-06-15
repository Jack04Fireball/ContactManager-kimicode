namespace ContactManager.Core.Models;

using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

/// <summary>
/// Basisklasse für alle Kontakte (Kunden und Mitarbeiter).
/// </summary>
[JsonDerivedType(typeof(Customer), typeDiscriminator: "customer")]
[JsonDerivedType(typeof(Employee), typeDiscriminator: "employee")]
public abstract class Contact
{
    /// <summary>
    /// Eindeutige Id des Kontakts.
    /// </summary>
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>
    /// Vorname.
    /// </summary>
    public string FirstName { get; set; } = string.Empty;

    /// <summary>
    /// Nachname.
    /// </summary>
    public string LastName { get; set; } = string.Empty;

    /// <summary>
    /// Geburtsdatum.
    /// </summary>
    public DateTime? DateOfBirth { get; set; }

    /// <summary>
    /// Geschlecht.
    /// </summary>
    public Gender Gender { get; set; }

    /// <summary>
    /// Mobiltelefonnummer.
    /// </summary>
    public string MobilePhone { get; set; } = string.Empty;

    /// <summary>
    /// E-Mail-Adresse.
    /// </summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Status (aktiv/passiv).
    /// </summary>
    public ContactStatus Status { get; set; } = ContactStatus.Active;

    /// <summary>
    /// Erstellungszeitpunkt.
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    /// <summary>
    /// Zeitpunkt der letzten Aktualisierung.
    /// </summary>
    public DateTime UpdatedAt { get; set; } = DateTime.Now;

    /// <summary>
    /// Notizen (nur für Kunden relevant).
    /// </summary>
    public List<ContactNote> Notes { get; set; } = new List<ContactNote>();

    /// <summary>
    /// Mutationshistorie.
    /// </summary>
    public List<MutationEntry> MutationHistory { get; set; } = new List<MutationEntry>();

    /// <summary>
    /// Voller Name.
    /// </summary>
    public string FullName => $"{FirstName} {LastName}".Trim();

    /// <summary>
    /// Gibt an, ob es sich um einen Kunden handelt.
    /// </summary>
    public abstract bool IsCustomer { get; }

    /// <summary>
    /// Gibt an, ob es sich um einen Mitarbeiter handelt.
    /// </summary>
    public abstract bool IsEmployee { get; }

    /// <summary>
    /// Kurze Beschreibung des Kontakts.
    /// </summary>
    /// <returns>Beschreibungstext.</returns>
    public abstract override string ToString();
}
