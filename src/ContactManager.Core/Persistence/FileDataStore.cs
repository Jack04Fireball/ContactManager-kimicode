namespace ContactManager.Core.Persistence;

using System;
using System.IO;
using System.Text.Json;
using ContactManager.Core.Models;

/// <summary>
/// Dateibasierte Persistenz der Anwendungsdaten im JSON-Format.
/// </summary>
public class FileDataStore : IDataStore
{
    /// <summary>
    /// Standarddateiname.
    /// </summary>
    private const string FileName = "contactmanager_data.json";

    /// <summary>
    /// Pfad zur Datendatei.
    /// </summary>
    public static string FilePath => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "ContactManager",
        FileName);

    /// <inheritdoc />
    public AppData Load()
    {
        try
        {
            string path = FilePath;
            if (!File.Exists(path))
            {
                return new AppData();
            }

            string json = File.ReadAllText(path);
            var data = JsonSerializer.Deserialize<AppData>(json, GetOptions());
            return data ?? new AppData();
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException("Die Daten konnten nicht geladen werden.", ex);
        }
    }

    /// <inheritdoc />
    public void Save(AppData data)
    {
        if (data == null)
        {
            throw new ArgumentNullException(nameof(data));
        }

        try
        {
            string path = FilePath;
            string? directory = Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            data.LastSaved = DateTime.Now;
            string json = JsonSerializer.Serialize(data, GetOptions());
            File.WriteAllText(path, json);
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException("Die Daten konnten nicht gespeichert werden.", ex);
        }
    }

    /// <summary>
    /// Erzeugt die JSON-Optionen.
    /// </summary>
    private static JsonSerializerOptions GetOptions()
    {
        return new JsonSerializerOptions
        {
            WriteIndented = true,
            PropertyNameCaseInsensitive = true,
        };
    }
}
