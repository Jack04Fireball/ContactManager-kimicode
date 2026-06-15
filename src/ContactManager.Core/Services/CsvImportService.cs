namespace ContactManager.Core.Services;

using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using ContactManager.Core.Helpers;
using ContactManager.Core.Models;

/// <summary>
/// Service zum Importieren von Kontakten aus CSV-Dateien.
/// </summary>
public static class CsvImportService
{
    /// <summary>
    /// Importiert Kunden und Mitarbeiter aus einer CSV-Datei.
    /// </summary>
    public static int Import(string filePath, ContactService service)
    {
        if (!File.Exists(filePath))
        {
            throw new ValidationException("Die angegebene Datei existiert nicht.");
        }

        var lines = File.ReadAllLines(filePath);
        if (lines.Length < 2)
        {
            throw new ValidationException("Die CSV-Datei enthält keine Daten.");
        }

        var headers = ParseLine(lines[0]);
        int importedCount = 0;

        for (int i = 1; i < lines.Length; i++)
        {
            if (string.IsNullOrWhiteSpace(lines[i]))
            {
                continue;
            }

            var values = ParseLine(lines[i]);
            if (values.Count != headers.Count)
            {
                throw new ValidationException($"Zeile {i + 1} hat eine ungültige Anzahl Spalten.");
            }

            var row = headers.Zip(values, (h, v) => new { h, v }).ToDictionary(x => x.h.ToLowerInvariant(), x => x.v, StringComparer.InvariantCultureIgnoreCase);
            string type = GetValue(row, "type") ?? GetValue(row, "typ") ?? string.Empty;

            if (type.Equals("customer", StringComparison.OrdinalIgnoreCase) || type.Equals("kunde", StringComparison.OrdinalIgnoreCase))
            {
                service.AddContact(CreateCustomer(row));
                importedCount++;
            }
            else if (type.Equals("employee", StringComparison.OrdinalIgnoreCase) || type.Equals("mitarbeiter", StringComparison.OrdinalIgnoreCase))
            {
                service.AddContact(CreateEmployee(row));
                importedCount++;
            }
            else
            {
                throw new ValidationException($"Zeile {i + 1}: Unbekannter Typ '{type}'. Verwenden Sie 'Customer' oder 'Employee'.");
            }
        }

        return importedCount;
    }

    private static Customer CreateCustomer(Dictionary<string, string> row)
    {
        return new Customer
        {
            Salutation = ParseEnum<Salutation>(GetValue(row, "salutation") ?? GetValue(row, "anrede")),
            Title = GetValue(row, "title") ?? GetValue(row, "titel") ?? string.Empty,
            FirstName = GetValue(row, "firstname") ?? GetValue(row, "vorname") ?? string.Empty,
            LastName = GetValue(row, "lastname") ?? GetValue(row, "nachname") ?? string.Empty,
            DateOfBirth = ParseDate(GetValue(row, "dateofbirth") ?? GetValue(row, "geburtsdatum")),
            Gender = ParseEnum<Gender>(GetValue(row, "gender") ?? GetValue(row, "geschlecht")),
            BusinessPhone = GetValue(row, "businessphone") ?? GetValue(row, "telefongeschaeft") ?? string.Empty,
            MobilePhone = GetValue(row, "mobilephone") ?? GetValue(row, "mobiltelefon") ?? string.Empty,
            Email = GetValue(row, "email") ?? string.Empty,
            Status = ParseEnum<ContactStatus>(GetValue(row, "status")),
        };
    }

    private static Employee CreateEmployee(Dictionary<string, string> row)
    {
        return new Employee
        {
            Department = GetValue(row, "department") ?? GetValue(row, "abteilung") ?? string.Empty,
            AhvNumber = GetValue(row, "ahvnumber") ?? GetValue(row, "ahvnummer") ?? string.Empty,
            FirstName = GetValue(row, "firstname") ?? GetValue(row, "vorname") ?? string.Empty,
            LastName = GetValue(row, "lastname") ?? GetValue(row, "nachname") ?? string.Empty,
            DateOfBirth = ParseDate(GetValue(row, "dateofbirth") ?? GetValue(row, "geburtsdatum")),
            Gender = ParseEnum<Gender>(GetValue(row, "gender") ?? GetValue(row, "geschlecht")),
            Residence = GetValue(row, "residence") ?? GetValue(row, "wohnort") ?? string.Empty,
            Nationality = GetValue(row, "nationality") ?? GetValue(row, "nationalitaet") ?? string.Empty,
            Address = GetValue(row, "address") ?? GetValue(row, "adresse") ?? string.Empty,
            ZipCode = GetValue(row, "zipcode") ?? GetValue(row, "plz") ?? string.Empty,
            MobilePhone = GetValue(row, "mobilephone") ?? GetValue(row, "mobiltelefon") ?? string.Empty,
            EntryDate = ParseDate(GetValue(row, "entrydate") ?? GetValue(row, "eintrittsdatum")),
            ExitDate = ParseDate(GetValue(row, "exitdate") ?? GetValue(row, "austrittsdatum")),
            EmploymentRate = ParseInt(GetValue(row, "employmentrate") ?? GetValue(row, "beschaeftigungsgrad")),
            Role = GetValue(row, "role") ?? GetValue(row, "rolle") ?? string.Empty,
            ManagementLevel = ParseInt(GetValue(row, "managementlevel") ?? GetValue(row, "kaderstufe")),
            ApprenticeshipYears = ParseNullableInt(GetValue(row, "apprenticeshipyears") ?? GetValue(row, "lehrjahre")),
            CurrentApprenticeshipYear = ParseNullableInt(GetValue(row, "currentapprenticeshipyear") ?? GetValue(row, "aktuelleslehrjahr")),
            BusinessAddress = GetValue(row, "businessaddress") ?? GetValue(row, "geschaeftsadresse") ?? string.Empty,
            BusinessPhone = GetValue(row, "businessphone") ?? GetValue(row, "telefongeschaeft") ?? string.Empty,
            Email = GetValue(row, "email") ?? string.Empty,
            Status = ParseEnum<ContactStatus>(GetValue(row, "status")),
        };
    }

    private static List<string> ParseLine(string line)
    {
        var result = new List<string>();
        bool inQuotes = false;
        var current = new StringBuilder();

        for (int i = 0; i < line.Length; i++)
        {
            char c = line[i];
            if (c == '"')
            {
                inQuotes = !inQuotes;
            }
            else if (c == ',' && !inQuotes)
            {
                result.Add(current.ToString().Trim());
                current.Clear();
            }
            else
            {
                current.Append(c);
            }
        }

        result.Add(current.ToString().Trim());
        return result;
    }

    private static string? GetValue(Dictionary<string, string> row, string key)
    {
        return row.TryGetValue(key.ToLowerInvariant(), out string? value) ? value : null;
    }

    private static DateTime? ParseDate(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        if (DateTime.TryParseExact(value.Trim(), new[] { "dd.MM.yyyy", "yyyy-MM-dd", "dd/MM/yyyy" }, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime result))
        {
            return result;
        }

        return null;
    }

    private static T ParseEnum<T>(string? value) where T : struct
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return default;
        }

        if (Enum.TryParse<T>(value.Trim(), true, out T result))
        {
            return result;
        }

        return default;
    }

    private static int ParseInt(string? value)
    {
        if (int.TryParse(value, out int result))
        {
            return result;
        }

        return 0;
    }

    private static int? ParseNullableInt(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        if (int.TryParse(value, out int result))
        {
            return result;
        }

        return null;
    }
}
