namespace ContactManager.Core.Models;

using System;

/// <summary>
/// Repräsentiert einen Mitarbeiter.
/// </summary>
public class Employee : Contact
{
    /// <summary>
    /// Mitarbeiternummer.
    /// </summary>
    public int EmployeeNumber { get; set; }

    /// <summary>
    /// Abteilung.
    /// </summary>
    public string Department { get; set; } = string.Empty;

    /// <summary>
    /// AHV-Nummer.
    /// </summary>
    public string AhvNumber { get; set; } = string.Empty;

    /// <summary>
    /// Wohnort.
    /// </summary>
    public string Residence { get; set; } = string.Empty;

    /// <summary>
    /// Nationalität.
    /// </summary>
    public string Nationality { get; set; } = string.Empty;

    /// <summary>
    /// Adresse.
    /// </summary>
    public string Address { get; set; } = string.Empty;

    /// <summary>
    /// Postleitzahl.
    /// </summary>
    public string ZipCode { get; set; } = string.Empty;

    /// <summary>
    /// Eintrittsdatum.
    /// </summary>
    public DateTime? EntryDate { get; set; }

    /// <summary>
    /// Austrittsdatum.
    /// </summary>
    public DateTime? ExitDate { get; set; }

    /// <summary>
    /// Beschäftigungsgrad in Prozent.
    /// </summary>
    public int EmploymentRate { get; set; } = 100;

    /// <summary>
    /// Rolle / Tätigkeitsbezeichnung.
    /// </summary>
    public string Role { get; set; } = string.Empty;

    /// <summary>
    /// Kaderstufe (0-5).
    /// </summary>
    public int ManagementLevel { get; set; }

    /// <summary>
    /// Anzahl Lehrjahre.
    /// </summary>
    public int? ApprenticeshipYears { get; set; }

    /// <summary>
    /// Aktuelles Lehrjahr.
    /// </summary>
    public int? CurrentApprenticeshipYear { get; set; }

    /// <summary>
    /// Geschäftsadresse.
    /// </summary>
    public string BusinessAddress { get; set; } = string.Empty;

    /// <summary>
    /// Telefonnummer Geschäft.
    /// </summary>
    public string BusinessPhone { get; set; } = string.Empty;

    /// <inheritdoc />
    public override bool IsCustomer => false;

    /// <inheritdoc />
    public override bool IsEmployee => true;

    /// <inheritdoc />
    public override string ToString()
    {
        return $"[Mitarbeiter #{EmployeeNumber}] {FullName}";
    }
}
