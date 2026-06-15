namespace ContactManager.Core.Helpers;

using System;

/// <summary>
/// Wird bei Validierungsfehlern geworfen.
/// </summary>
public class ValidationException : Exception
{
    /// <summary>
    /// Erzeugt eine neue ValidationException.
    /// </summary>
    /// <param name="message">Fehlermeldung.</param>
    public ValidationException(string message)
        : base(message)
    {
    }
}
