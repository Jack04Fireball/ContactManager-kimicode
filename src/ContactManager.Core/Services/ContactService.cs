namespace ContactManager.Core.Services;

using System;
using System.Collections.Generic;
using System.Linq;
using ContactManager.Core.Helpers;
using ContactManager.Core.Models;
using ContactManager.Core.Persistence;

/// <summary>
/// Zentraler Service für die Verwaltung von Kontakten.
/// </summary>
public class ContactService
{
    private readonly IDataStore _dataStore;
    private readonly AppData _data;

    /// <summary>
    /// Erzeugt einen neuen ContactService.
    /// </summary>
    /// <param name="dataStore">Die zu verwendende Persistenz.</param>
    public ContactService(IDataStore dataStore)
    {
        _dataStore = dataStore ?? throw new ArgumentNullException(nameof(dataStore));
        _data = _dataStore.Load();
    }

    /// <summary>
    /// Gibt alle Kontakte zurück.
    /// </summary>
    public IReadOnlyList<Contact> GetAllContacts() => _data.Contacts;

    /// <summary>
    /// Gibt alle Kunden zurück.
    /// </summary>
    public IReadOnlyList<Customer> GetAllCustomers() => _data.Contacts.OfType<Customer>().ToList();

    /// <summary>
    /// Gibt alle Mitarbeiter zurück.
    /// </summary>
    public IReadOnlyList<Employee> GetAllEmployees() => _data.Contacts.OfType<Employee>().ToList();

    /// <summary>
    /// Sucht nach Kontakten.
    /// </summary>
    public IReadOnlyList<Contact> Search(string? searchText, DateTime? dateOfBirth, string? contactType)
    {
        IEnumerable<Contact> query = _data.Contacts;

        if (!string.IsNullOrWhiteSpace(contactType))
        {
            query = contactType.ToLowerInvariant() switch
            {
                "customer" or "kunde" => query.OfType<Customer>(),
                "employee" or "mitarbeiter" => query.OfType<Employee>(),
                _ => query
            };
        }

        if (dateOfBirth.HasValue)
        {
            query = query.Where(c => c.DateOfBirth.HasValue && c.DateOfBirth.Value.Date == dateOfBirth.Value.Date);
        }

        if (!string.IsNullOrWhiteSpace(searchText))
        {
            string term = searchText.Trim().ToLowerInvariant();
            query = query.Where(c =>
                c.FirstName.ToLowerInvariant().Contains(term) ||
                c.LastName.ToLowerInvariant().Contains(term));
        }

        return query.ToList();
    }

    /// <summary>
    /// Fügt einen Kontakt hinzu.
    /// </summary>
    public void AddContact(Contact contact)
    {
        ValidateContact(contact);

        if (contact is Employee employee)
        {
            employee.EmployeeNumber = GetNextEmployeeNumber();
        }

        contact.Id = Guid.NewGuid();
        contact.CreatedAt = DateTime.Now;
        contact.UpdatedAt = DateTime.Now;
        _data.Contacts.Add(contact);
        Save();
    }

    /// <summary>
    /// Aktualisiert einen Kontakt.
    /// </summary>
    public void UpdateContact(Contact contact)
    {
        if (contact == null)
        {
            throw new ValidationException("Kein Kontakt übergeben.");
        }

        var existing = _data.Contacts.FirstOrDefault(c => c.Id == contact.Id);
        if (existing == null)
        {
            throw new ValidationException("Der Kontakt wurde nicht gefunden.");
        }

        ValidateContact(contact);
        TrackMutations(existing, contact);

        // Sicherstellen, dass bestehende Notizen und Historie nicht verloren gehen,
        // falls das aktualisierte Objekt diese noch nicht enthält.
        if (contact.Notes.Count == 0)
        {
            contact.Notes = existing.Notes;
        }

        if (contact.MutationHistory.Count == existing.MutationHistory.Count)
        {
            // bereits durch TrackMutations aktualisiert
        }
        else if (contact.MutationHistory.Count == 0)
        {
            contact.MutationHistory = existing.MutationHistory;
        }

        int index = _data.Contacts.IndexOf(existing);
        contact.UpdatedAt = DateTime.Now;
        _data.Contacts[index] = contact;
        Save();
    }

    /// <summary>
    /// Löscht einen Kontakt.
    /// </summary>
    public void DeleteContact(Guid id)
    {
        var contact = _data.Contacts.FirstOrDefault(c => c.Id == id);
        if (contact == null)
        {
            throw new ValidationException("Der Kontakt wurde nicht gefunden.");
        }

        _data.Contacts.Remove(contact);
        Save();
    }

    /// <summary>
    /// Setzt den Status eines Kontakts.
    /// </summary>
    public void SetContactStatus(Guid id, bool active)
    {
        var contact = _data.Contacts.FirstOrDefault(c => c.Id == id);
        if (contact == null)
        {
            throw new ValidationException("Der Kontakt wurde nicht gefunden.");
        }

        var newStatus = active ? ContactStatus.Active : ContactStatus.Passive;
        if (contact.Status != newStatus)
        {
            contact.MutationHistory.Add(new MutationEntry
            {
                FieldName = "Status",
                OldValue = contact.Status.ToString(),
                NewValue = newStatus.ToString(),
                ChangedBy = Environment.UserName,
            });
            contact.Status = newStatus;
            contact.UpdatedAt = DateTime.Now;
            Save();
        }
    }

    /// <summary>
    /// Fügt eine Notiz zu einem Kunden hinzu.
    /// </summary>
    public void AddNoteToCustomer(Guid customerId, string content, string author)
    {
        if (string.IsNullOrWhiteSpace(content))
        {
            throw new ValidationException("Der Notizinhalt darf nicht leer sein.");
        }

        var contact = _data.Contacts.FirstOrDefault(c => c.Id == customerId);
        if (contact is not Customer customer)
        {
            throw new ValidationException("Der Kontakt ist kein Kunde oder wurde nicht gefunden.");
        }

        customer.Notes.Add(new ContactNote
        {
            Content = content.Trim(),
            Author = string.IsNullOrWhiteSpace(author) ? Environment.UserName : author.Trim(),
            CreatedAt = DateTime.Now,
        });

        customer.UpdatedAt = DateTime.Now;
        Save();
    }

    /// <summary>
    /// Gibt die nächste freie Mitarbeiternummer zurück.
    /// </summary>
    public int GetNextEmployeeNumber()
    {
        _data.LastEmployeeNumber++;
        return _data.LastEmployeeNumber;
    }

    /// <summary>
    /// Speichert den Datenstamm.
    /// </summary>
    public void Save()
    {
        _dataStore.Save(_data);
    }

    /// <summary>
    /// Validiert einen Kontakt.
    /// </summary>
    private static void ValidateContact(Contact contact)
    {
        if (contact == null)
        {
            throw new ValidationException("Kein Kontakt übergeben.");
        }

        if (string.IsNullOrWhiteSpace(contact.FirstName))
        {
            throw new ValidationException("Der Vorname ist ein Pflichtfeld.");
        }

        if (string.IsNullOrWhiteSpace(contact.LastName))
        {
            throw new ValidationException("Der Nachname ist ein Pflichtfeld.");
        }

        if (!string.IsNullOrWhiteSpace(contact.Email) && !contact.Email.Contains('@'))
        {
            throw new ValidationException("Die E-Mail-Adresse ist ungültig.");
        }

        if (contact is Employee employee)
        {
            if (employee.ManagementLevel < 0 || employee.ManagementLevel > 5)
            {
                throw new ValidationException("Die Kaderstufe muss zwischen 0 und 5 liegen.");
            }

            if (employee.EmploymentRate < 0 || employee.EmploymentRate > 100)
            {
                throw new ValidationException("Der Beschäftigungsgrad muss zwischen 0 und 100 liegen.");
            }

            if (employee.ApprenticeshipYears.HasValue && employee.ApprenticeshipYears.Value < 0)
            {
                throw new ValidationException("Die Lehrjahre dürfen nicht negativ sein.");
            }

            if (employee.CurrentApprenticeshipYear.HasValue && employee.CurrentApprenticeshipYear.Value < 1)
            {
                throw new ValidationException("Das aktuelle Lehrjahr muss mindestens 1 sein.");
            }
        }
    }

    /// <summary>
    /// Protokolliert Mutationen.
    /// </summary>
    private static void TrackMutations(Contact existing, Contact updated)
    {
        void Track(string fieldName, string? oldValue, string? newValue)
        {
            if (oldValue != newValue)
            {
                updated.MutationHistory.Add(new MutationEntry
                {
                    FieldName = fieldName,
                    OldValue = oldValue,
                    NewValue = newValue,
                    ChangedBy = Environment.UserName,
                });
            }
        }

        Track("Vorname", existing.FirstName, updated.FirstName);
        Track("Nachname", existing.LastName, updated.LastName);
        Track("Geburtsdatum", existing.DateOfBirth?.ToString("dd.MM.yyyy"), updated.DateOfBirth?.ToString("dd.MM.yyyy"));
        Track("Geschlecht", existing.Gender.ToString(), updated.Gender.ToString());
        Track("Mobiltelefon", existing.MobilePhone, updated.MobilePhone);
        Track("E-Mail", existing.Email, updated.Email);
        Track("Status", existing.Status.ToString(), updated.Status.ToString());

        if (existing is Customer oldCustomer && updated is Customer newCustomer)
        {
            Track("Anrede", oldCustomer.Salutation.ToString(), newCustomer.Salutation.ToString());
            Track("Titel", oldCustomer.Title, newCustomer.Title);
            Track("Telefon Geschäft", oldCustomer.BusinessPhone, newCustomer.BusinessPhone);
        }

        if (existing is Employee oldEmployee && updated is Employee newEmployee)
        {
            Track("Abteilung", oldEmployee.Department, newEmployee.Department);
            Track("AHV-Nummer", oldEmployee.AhvNumber, newEmployee.AhvNumber);
            Track("Wohnort", oldEmployee.Residence, newEmployee.Residence);
            Track("Nationalität", oldEmployee.Nationality, newEmployee.Nationality);
            Track("Adresse", oldEmployee.Address, newEmployee.Address);
            Track("PLZ", oldEmployee.ZipCode, newEmployee.ZipCode);
            Track("Eintrittsdatum", oldEmployee.EntryDate?.ToString("dd.MM.yyyy"), newEmployee.EntryDate?.ToString("dd.MM.yyyy"));
            Track("Austrittsdatum", oldEmployee.ExitDate?.ToString("dd.MM.yyyy"), newEmployee.ExitDate?.ToString("dd.MM.yyyy"));
            Track("Beschäftigungsgrad", oldEmployee.EmploymentRate.ToString(), newEmployee.EmploymentRate.ToString());
            Track("Rolle", oldEmployee.Role, newEmployee.Role);
            Track("Kaderstufe", oldEmployee.ManagementLevel.ToString(), newEmployee.ManagementLevel.ToString());
            Track("Lehrjahre", oldEmployee.ApprenticeshipYears?.ToString(), newEmployee.ApprenticeshipYears?.ToString());
            Track("Aktuelles Lehrjahr", oldEmployee.CurrentApprenticeshipYear?.ToString(), newEmployee.CurrentApprenticeshipYear?.ToString());
            Track("Geschäftsadresse", oldEmployee.BusinessAddress, newEmployee.BusinessAddress);
            Track("Telefon Geschäft", oldEmployee.BusinessPhone, newEmployee.BusinessPhone);
        }
    }
}
