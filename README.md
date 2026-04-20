# Dockyard

Dockyard ist die Werftverwaltung der **Galactic Service Company (GSC)** auf der Station MERIDIAN. Hier pflegen wir Kunden (Reedereien und Bergbaugesellschaften), ihre Schiffe, die Wartungsprojekte und die Belegung der vier Docks. Dockyard ist seit Mai 2023 im Einsatz; aktuelle Version: siehe [CHANGELOG](CHANGELOG.md).

| | |
|---|---|
| Fachliche Ansprechpartnerin | Ilka Brandt (Quartiermeisterin) |
| Architektur | Tomás Okoye (Chefingenieur) |
| Betrieb | IIS im Stationsnetz, SQL Server |

## Was Dockyard kann

- **Kunden und Schiffe** anlegen.
- **Projekte** (Wartungsaufträge) mit Schlüssel wie `HFL-PER-02` anlegen, starten, abschließen oder stornieren.
- **Dockbelegung** planen: welches Schiff liegt wann für welches Projekt in welchem Dock.
- **Schnittstelle** `GET /api/v1/projects` für Kontor und das Controlling, siehe [API-Vertrag](docs/api/projects-v1.md).

## Schnellstart (Entwicklung)

Voraussetzungen: .NET SDK 10 (siehe `global.json`), SQL Server LocalDB.

```powershell
dotnet tool restore
dotnet build
dotnet test
dotnet run --project src/Dockyard.Web
```

Beim ersten Start in der Umgebung `Development` legt Dockyard die Datenbank `DockyardDb` in LocalDB an, wendet alle Migrationen an und füllt sie mit Beispieldaten (der Projektbestand seit 2023). Von vorn anfangen:

```powershell
dotnet ef database drop --project src/Dockyard.Data --startup-project src/Dockyard.Web
```

In Produktion laufen die Migrationen beim Deployment als SQL-Skript (`dotnet ef migrations script --idempotent`).

## Aufbau

```text
Dockyard.slnx
├── src/
│   ├── Dockyard.Core/          Fachmodell und Fachregeln, ohne Abhängigkeiten
│   ├── Dockyard.Data/          EF Core: DbContext, Migrationen, Beispieldaten
│   └── Dockyard.Web/           Blazor Web App (Interactive Server) und /api/v1
├── tests/
│   └── Dockyard.Core.Tests/    MSTest für den Core
└── docs/                       Fachkonzept, Architektur, ADRs, API-Vertrag
```

## Dokumentation

| Dokument | Inhalt |
|---|---|
| [docs/fachkonzept.md](docs/fachkonzept.md) | Was Dockyard tun soll: Begriffe und Fachregeln |
| [docs/architektur.md](docs/architektur.md) | Bausteine, Datenmodell, technische Schulden |
| [docs/adr/](docs/adr/README.md) | Architekturentscheidungen (ADR-0001 bis ADR-0004) |
| [docs/api/projects-v1.md](docs/api/projects-v1.md) | Vertrag der Schnittstelle `GET /api/v1/projects` |
| [CHANGELOG.md](CHANGELOG.md) | Änderungen je Version |
