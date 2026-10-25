# Dockyard Constitution

Dockyard ist die Werftverwaltung der Galactic Service Company (GSC) und seit Mai 2023 in
Produktion (Version 1.4.1). Diese Constitution schreibt auf, was im Repository bereits gilt; sie
erfindet keine neuen Regeln. Jedes Prinzip nennt seinen Beleg.

## Core Principles

### I. Build ohne Warnungen, Versionen an einer Stelle

Der Build MUSS ohne Warnungen durchlaufen (`TreatWarningsAsErrors` in `Directory.Build.props`).
Versionen von NuGet-Paketen MÜSSEN ausschließlich in `Directory.Packages.props` stehen; die
SDK-Version steht in `global.json`, die Versionen lokaler Werkzeuge in `.config/dotnet-tools.json`.

*Begründung:* Ein Update ist eine Zeile an einer Stelle, und keine Warnung geht unter.
*Beleg:* ADR-0001.

### II. Fachregeln in Dockyard.Core

Neue und geänderte Fachregeln MÜSSEN in `Dockyard.Core` stehen, als Methoden der Entitäten oder
als statische Regelklassen. Der Core DARF KEINE Abhängigkeiten auf EF Core oder ASP.NET Core haben
und DARF die Uhr nicht selbst lesen; „heute“ kommt als Parameter. Verstöße MÜSSEN als
`DomainRuleException` mit einer Nachricht für Anwender:innen gemeldet werden.

*Begründung:* Regeln an einer Stelle gelten überall gleich und lassen sich testen.
*Beleg:* ADR-0002.

### III. Tests für Fachregeln

Jede neue oder geänderte Fachregel in `Dockyard.Core` MUSS MSTest-Tests in
`tests/Dockyard.Core.Tests` haben. Mock-Bibliotheken DÜRFEN NICHT verwendet werden; Test-Doubles
werden bei Bedarf selbst geschrieben. Seiten, Datenzugriff und Schnittstelle werden von Hand
geprüft.

*Begründung:* Der Core hat keine Abhängigkeiten und ist billig zu testen.
*Beleg:* ADR-0003.

### IV. Eingefrorener API-Vertrag

Der Vertrag `GET /api/v1/projects` (`docs/api/projects-v1.md`) MUSS unverändert bleiben: Felder,
Namen, Formate, Statuswerte, Sortierung und welche Projekte geliefert werden. Erweiterungen DÜRFEN
nur additiv nach Absprache mit allen Konsumenten oder als neue Version `/api/v2` erfolgen.

*Begründung:* Kontor und das Controlling verlassen sich auf diese Schnittstelle.
*Beleg:* ADR-0004, `docs/api/projects-v1.md`.

## Technische Rahmenbedingungen

- .NET 10 (`global.json`), Blazor Web App mit Render-Modus `InteractiveServer`
- EF Core 10 mit SQL Server, in der Entwicklung LocalDB (`DockyardDb`); Zugriff über
  `IDbContextFactory<DockyardDbContext>`, ein Kontext pro Vorgang, kein Repository-Layer
- Struktur: `Dockyard.Core`, `Dockyard.Data`, `Dockyard.Web`, `tests/Dockyard.Core.Tests`
- Bezeichner auf Englisch, Texte der Oberfläche auf Deutsch; keine Anmeldung, keine Rollen

*Beleg:* `docs/architektur.md`, Abschnitte 1 und 3.

## Arbeitsweise im Bestand

- Das Fachkonzept (`docs/fachkonzept.md`) beschreibt, was Dockyard tun soll. Ändert ein Feature
  eine Fachregel, MUSS das Fachkonzept im selben Feature nachgezogen werden.
- Jede Änderung bekommt einen Eintrag im `CHANGELOG.md` unter „Unveröffentlicht“.
- Bekannte technische Schulden stehen in `docs/architektur.md`, Abschnitt 6. Sie werden nicht in
  einem großen Umbau aufgeräumt.

*Beleg:* Fachkonzept (Kopf), CHANGELOG, ADR-0002 (Folgen).

## Governance

Diese Constitution gilt für alle Features, Pläne und Tasks unter `specs/`. Hüter der Constitution
ist Tomás Okoye (Architektur). Änderungen erfolgen nur mit `/speckit-constitution`, mit
begründeter Versionserhöhung (MAJOR: Prinzip entfällt oder wird umgedeutet, MINOR: neues Prinzip
oder deutlich erweitert, PATCH: Klarstellung). Abgeschlossene Feature-Verzeichnisse unter
`specs/` werden nicht nachträglich geändert.

**Version**: 1.0.0 | **Ratified**: 2026-10-25 | **Last Amended**: 2026-10-25
