# ADR-0001: Zentrale Build- und Paketeinstellungen

- **Status:** angenommen (2024-01-08), umgesetzt in 1.1.1
- **Beteiligt:** Tomás Okoye

## Kontext

Jedes Projekt hatte eigene Einstellungen und eigene Paketversionen. Bei einem Update von EF Core lief `Dockyard.Data` eine Woche mit einer anderen Version als `Dockyard.Web`; Warnungen wurden übersehen.

## Entscheidung

- **`Directory.Build.props`** gilt für alle Projekte: Zielframework, Nullable, Produktversion und **Warnungen als Fehler**.
- **`Directory.Packages.props`**: Alle NuGet-Versionen stehen nur dort (Central Package Management).
- **`global.json`** legt das SDK fest, **`.config/dotnet-tools.json`** die Werkzeuge (`dotnet-ef`), jeweils mit fester Version.

## Folgen

- Ein Update ist eine Zeile in einer Datei.
- Der Build bricht bei jeder Warnung ab.
