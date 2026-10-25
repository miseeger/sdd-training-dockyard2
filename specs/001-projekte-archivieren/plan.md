# Implementation Plan: Projekte archivieren

**Branch**: `001-projekte-archivieren` | **Date**: 2026-10-25 | **Spec**: [spec.md](spec.md)

**Input**: Feature specification from `/specs/001-projekte-archivieren/spec.md`

## Summary

Abgeschlossene Projekte lassen sich mit Begründung archivieren. Archivierte Projekte fehlen in der
Projektliste und stehen in einer neuen Ansicht „Archiv“. Technisch ist die Archivierung ein
**Vermerk am Projekt** (Merker, Datum, Begründung), kein neuer Status: Statusmodell und Vertrag
`/api/v1/projects` bleiben unverändert. Die Regel kommt als Methode `Archive` an `Project` in
`Dockyard.Core`, nach dem Muster von `Cancel`; die Oberfläche nutzt die bestehenden Seiten und den
Datenzugriff über `IDbContextFactory`.

## Technical Context

**Language/Version**: C# 14 / .NET 10 (`global.json`)

**Primary Dependencies**: Blazor Web App (Interactive Server), EF Core 10.0.13; keine neuen Pakete

**Storage**: SQL Server, in der Entwicklung LocalDB `DockyardDb`; eine neue Migration

**Testing**: MSTest 4.5.1 in `tests/Dockyard.Core.Tests`, ohne Mock-Bibliotheken; Oberfläche und
Schnittstelle von Hand nach [quickstart.md](quickstart.md)

**Target Platform**: IIS im Stationsnetz (Produktion), Entwicklung unter Windows mit LocalDB

**Project Type**: Webanwendung (Blazor Server) mit Minimal API, bestehende Solution

**Performance Goals**: keine besonderen (27 Projekte im Bestand, rund 15 Nutzer)

**Constraints**: Vertrag `GET /api/v1/projects` unverändert (FR-007); Statusmodell unverändert
(FR-008); Statusanzeige der Projektliste unverändert (FR-010); keine neuen Projekte oder Pakete

**Scale/Scope**: eine Entität erweitert, zwei Seiten geändert, eine Seite neu

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

| Prinzip | Bewertung | Begründung |
|---|---|---|
| I. Build ohne Warnungen, Versionen an einer Stelle | ✅ | Keine neuen Pakete oder Werkzeuge; Build mit `TreatWarningsAsErrors` |
| II. Fachregeln in Dockyard.Core | ✅ | Die neue Regel (nur abgeschlossene, nicht schon archivierte Projekte, Begründung Pflicht) steht als `Project.Archive(reason, today)` im Core, „heute“ als Parameter, Verstöße als `DomainRuleException`. Die Projektliste blendet archivierte Projekte nur in ihrer Abfrage aus; ihre bestehende Statusanzeige bleibt, wie sie ist (FR-010, technische Schuld TS-1) |
| III. Tests für Fachregeln | ✅ | MSTest für `Archive` in `tests/Dockyard.Core.Tests/Projects/ProjectArchiveTests.cs` |
| IV. Eingefrorener API-Vertrag | ✅ | `ProjectsApiV1` und `ProjectDto` werden nicht angefasst; die Abfrage filtert nicht nach dem Merker, der Endpunkt liefert weiter alle Projekte mit ihrem Status ([contracts/api-v1-projects.md](contracts/api-v1-projects.md)) |
| Arbeitsweise im Bestand | ✅ | Fachkonzept (neuer Abschnitt 4.7, R-4.6.1 angepasst) und CHANGELOG werden im Feature nachgezogen |

**Ergebnis vor Phase 0:** bestanden. **Re-Check nach Phase 1:** unverändert; das Datenmodell fügt
nur Spalten hinzu, der Vertrag bleibt der bestehende.

## Project Structure

### Documentation (this feature)

```text
specs/001-projekte-archivieren/
├── plan.md              # dieser Plan
├── research.md          # Phase 0: Entscheidungen
├── data-model.md        # Phase 1: Erweiterung von Project
├── quickstart.md        # Phase 1: Prüfszenarien von Hand
├── contracts/
│   └── api-v1-projects.md   # verweist auf den verbindlichen Vertrag
└── tasks.md             # Phase 2 (/speckit-tasks)
```

### Source Code (repository root)

```text
src/
├── Dockyard.Core/Projects/Project.cs              # + IsArchived, ArchivedOn, ArchiveReason, Archive()
├── Dockyard.Data/
│   ├── Configurations/ProjectConfiguration.cs     # + Länge der Begründung
│   └── Migrations/<timestamp>_AddProjectArchive.cs  # neu
└── Dockyard.Web/Components/
    ├── Layout/NavMenu.razor                       # + Eintrag „Archiv“
    └── Pages/
        ├── Archive.razor                          # neu: /archiv
        ├── Projects.razor                         # + archivierte in der Abfrage ausblenden
        └── ProjectDetail.razor                    # + Archivieren, Archivvermerk
tests/Dockyard.Core.Tests/Projects/ProjectArchiveTests.cs   # neu
docs/fachkonzept.md                                # + Abschnitt 4.7, R-4.6.1
CHANGELOG.md                                       # Eintrag unter „Unveröffentlicht“
```

Nicht angefasst: `Dockyard.Web/Api/*` (Vertrag), `DockSchedule.razor` (bietet ohnehin nur geplante
und aktive Projekte an), `Home.razor`, `ProjectEdit.razor`.

**Structure Decision**: Bestehende Struktur aus docs/architektur.md Abschnitt 3. Kein neues
Projekt, keine neue Schicht.

## Complexity Tracking

Keine Verstöße.
