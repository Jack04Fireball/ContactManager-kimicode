namespace ContactManager.Core.Services;

using System;
using System.Collections.Generic;
using System.Linq;

/// <summary>
/// Einfacher Service für die Benutzeranmeldung.
/// Verwaltet einen Hard-Coded-Standardbenutzer und optional gespeicherte Benutzer.
/// </summary>
public class UserService
{
    private readonly List<User> _users;

    /// <summary>
    /// Erzeugt einen neuen UserService mit einem Standardbenutzer.
    /// </summary>
    public UserService()
    {
        _users = new List<User>
        {
            new User { UserName = "admin", Password = "admin", DisplayName = "Administrator" },
        };
    }

    /// <summary>
    /// Prüft Benutzername und Passwort.
    /// </summary>
    /// <param name="userName">Benutzername.</param>
    /// <param name="password">Passwort.</param>
    /// <returns>Der Benutzer bei Erfolg, sonst null.</returns>
    public User? Authenticate(string userName, string password)
    {
        if (string.IsNullOrWhiteSpace(userName) || string.IsNullOrWhiteSpace(password))
        {
            return null;
        }

        return _users.FirstOrDefault(u =>
            u.UserName.Equals(userName.Trim(), StringComparison.OrdinalIgnoreCase) &&
            u.Password == password);
    }

    /// <summary>
    /// Repräsentiert einen Anwender.
    /// </summary>
    public class User
    {
        /// <summary>
        /// Benutzername.
        /// </summary>
        public string UserName { get; set; } = string.Empty;

        /// <summary>
        /// Passwort (im Produktivbetrieb muss dies gehasht werden!).
        /// </summary>
        public string Password { get; set; } = string.Empty;

        /// <summary>
        /// Anzeigename.
        /// </summary>
        public string DisplayName { get; set; } = string.Empty;
    }
}
