namespace ContactManager.Tests;

using ContactManager.Core.Models;
using ContactManager.Core.Persistence;

/// <summary>
/// In-Memory-Implementierung des IDataStore für Unit-Tests.
/// </summary>
public class InMemoryDataStore : IDataStore
{
    /// <summary>
    /// Die aktuellen Daten.
    /// </summary>
    public AppData Data { get; set; } = new AppData();

    /// <inheritdoc />
    public AppData Load() => Data;

    /// <inheritdoc />
    public void Save(AppData data)
    {
        Data = data;
    }
}
