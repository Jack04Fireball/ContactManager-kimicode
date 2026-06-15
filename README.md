# Contact Manager - KimiCode Edition

Semesterprojekt für das Modul **Programming Foundation II** (zbW Zürich).  
Entwickelt mit [Kimi Code](https://kimi.moonshot.cn) als KI-Assistent.

## Beschreibung

Die **Contact Manager** Windows-Forms-Anwendung ermöglicht die Verwaltung von Mitarbeiter- und Kundeninformationen inklusive CRUD-Operationen, Kontaktnotizen mit Historie, Suchfunktionen und automatischer JSON-Datenpersistenz.

## Projektstruktur

```
ContactManager.sln
├── src/ContactManager.Core      # Domänenmodelle, Persistenz, Geschäftslogik
├── src/ContactManager.App       # Windows Forms GUI
└── tests/ContactManager.Tests   # Unit-Tests (xUnit)
```

## Technologien

- C# / .NET 8
- Windows Forms
- System.Text.Json (Polymorphe Serialisierung)
- xUnit

## Starten der Anwendung

```bash
dotnet build ContactManager.sln
dotnet run --project src/ContactManager.App/ContactManager.App.csproj
```

> Hinweis: Da es sich um eine Windows-Forms-Anwendung handelt, muss die App auf Windows ausgeführt werden. Ein Cross-Build ist dank `EnableWindowsTargeting` aber auch auf macOS und Linux möglich.

## Login

- Benutzername: `admin`
- Passwort: `admin`

## Funktionen

### Pflichtanforderungen

- Erfassen, Mutieren, Aktivieren/Deaktivieren und Löschen von Kunden und Mitarbeitern
- Automatische Vergabe von Mitarbeiternummern
- Protokollieren von Notizen in Kundenkontakten mit Historie
- Suchmöglichkeiten über Name, Vorname, Geburtsdatum und Typ (Kunde/Mitarbeiter)
- Automatisches Speichern/Laden des Datenstamms auf der Festplatte (`%APPDATA%\ContactManager\contactmanager_data.json`)

### Optionale Anforderungen

- Mutationshistorie von Kontaktdaten
- Login mit Benutzername/Passwort
- Dashboard mit sinnvollen Kennzahlen
- CSV-Import von Kontakten (siehe `sample_import.csv`)

### Datenmodell

**Kunde:** Anrede, Vorname, Nachname, Geburtsdatum, Geschlecht, Titel, Telefonnummer Geschäft, Mobiltelefonnummer, E-Mail-Adresse, Status (aktiv/passiv)

**Mitarbeiter:** Mitarbeiternummer, Abteilung, AHV-Nummer, Wohnort, Nationalität, Adresse, Postleitzahl, Mobiltelefonnummer, Eintrittsdatum, Austrittsdatum, Beschäftigungsgrad, Rolle, Kaderstufe (0-5), Lehrjahre, aktuelles Lehrjahr, Geschäftsadresse, Telefonnummer Geschäft, E-Mail-Adresse

## Tests

```bash
dotnet test ContactManager.sln
```

Aktuell sind 11 Unit-Tests enthalten, die CRUD, Suche, Notizen, Validierung und CSV-Import abdecken.

## CSV-Import

Die Datei `sample_import.csv` enthält Beispieldatensätze für Kunden und Mitarbeiter.  
Unterstützte Header (deutsch oder englisch):

- `Type` / `Typ`: `Customer`/`Kunde` oder `Employee`/`Mitarbeiter`
- `FirstName` / `Vorname`, `LastName` / `Nachname`
- `DateOfBirth` / `Geburtsdatum` (Format `dd.MM.yyyy`)
- `Gender` / `Geschlecht`, `Email`, `Status`
- Mitarbeiter-spezifisch: `Department`/`Abteilung`, `AhvNumber`/`AhvNummer`, `Residence`/`Wohnort`, `Nationality`/`Nationalitaet`, `Address`/`Adresse`, `ZipCode`/`PLZ`, `EntryDate`/`Eintrittsdatum`, `ExitDate`/`Austrittsdatum`, `EmploymentRate`/`Beschaeftigungsgrad`, `Role`/`Rolle`, `ManagementLevel`/`Kaderstufe`, `ApprenticeshipYears`/`Lehrjahre`, `CurrentApprenticeshipYear`/`AktuellesLehrjahr`, `BusinessAddress`/`Geschaeftsadresse`, `BusinessPhone`/`TelefonGeschaeft`

## Architektur

Die Anwendung ist in drei Schichten aufgeteilt:

1. **Core**: Enthält das Domänenmodell mit der Pflicht-Vererbungshierarchie (`Contact` → `Customer`/`Employee`), die Persistenzschnittstelle sowie die Geschäftslogik.
2. **App**: Enthält die Windows-Forms-Oberfläche (Login, Hauptfenster, Erfassungs-/Bearbeitungsdialoge, Dashboard).
3. **Tests**: Unit-Tests für die zentrale Geschäftslogik.

## Abgabe

Siehe `ABGABE.txt` für Gruppenmitglieder, Funktionsübersicht und Login-Daten.
