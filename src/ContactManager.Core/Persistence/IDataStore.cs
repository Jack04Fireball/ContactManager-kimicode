namespace ContactManager.Core.Persistence;

using ContactManager.Core.Models;

/// <summary>
/// Schnittstelle für die Persistenz der Anwendungsdaten.
/// </summary>
public interface IDataStore
{
    /// <summary>
    /// Lädt die Anwendungsdaten.
    /// </summary>
    /// <returns>Die geladenen oder neuen Anwendungsdaten.</returns>
    AppData Load();

    /// <summary>
    /// Speichert die Anwendungsdaten.
    /// </summary>
    /// <param name="data">Die zu speichernden Daten.</param>
    void Save(AppData data);
}
