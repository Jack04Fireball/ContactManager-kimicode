namespace ContactManager.Core.Models;

/// <summary>
/// Repräsentiert einen Kunden.
/// </summary>
public class Customer : Contact
{
    /// <summary>
    /// Anrede.
    /// </summary>
    public Salutation Salutation { get; set; }

    /// <summary>
    /// Titel.
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Telefonnummer Geschäft.
    /// </summary>
    public string BusinessPhone { get; set; } = string.Empty;

    /// <inheritdoc />
    public override bool IsCustomer => true;

    /// <inheritdoc />
    public override bool IsEmployee => false;

    /// <inheritdoc />
    public override string ToString()
    {
        return $"[Kunde] {FullName}";
    }
}
