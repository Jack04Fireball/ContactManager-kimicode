namespace ContactManager.App;

using System;
using System.Windows.Forms;
using ContactManager.App.Forms;
using ContactManager.Core.Persistence;
using ContactManager.Core.Services;

/// <summary>
/// Einstiegspunkt der «Contact Manager» Windows-Forms-Anwendung.
/// Verdrahtet die Persistenz- und Service-Schicht und startet die Oberfläche.
/// </summary>
internal static class Program
{
    /// <summary>
    /// Der Haupteinstiegspunkt der Anwendung.
    /// Initialisiert die Dienste, führt optional den Login durch und öffnet das Hauptfenster.
    /// </summary>
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        // Globaler Auffang-Mechanismus: verhindert Abstürze bei unerwarteten Fehlern (Stabilität).
        Application.ThreadException += (_, e) =>
            MessageBox.Show(
                "Es ist ein unerwarteter Fehler aufgetreten:\n\n" + e.Exception.Message,
                "Fehler",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);

        // Persistenz und Dienste aufbauen (automatisches Laden des Datenstamms beim Start).
        var dataStore = new FileDataStore();
        var contactService = new ContactService(dataStore);
        var userService = new UserService();

        // Optionale Anforderung «Login»: nur fortfahren, wenn der Login bestätigt wird.
        using (var login = new LoginForm(userService))
        {
            if (login.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            var user = login.AngemeldeterBenutzer;
            if (user == null)
            {
                return;
            }

            Application.Run(new MainForm(contactService, user));
        }
    }
}
