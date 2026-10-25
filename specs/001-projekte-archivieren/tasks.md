---

description: "Task list for feature 001 Projekte archivieren"
---

# Tasks: Projekte archivieren

**Input**: Design documents from `/specs/001-projekte-archivieren/`

**Prerequisites**: plan.md, spec.md, research.md, data-model.md, contracts/, quickstart.md

**Tests**: Tests für die neue Fachregel im Core sind Pflicht (Constitution III). Sie werden zuerst
geschrieben und müssen fehlschlagen, bevor die Regel umgesetzt wird. Für `Dockyard.Web` und
`Dockyard.Data` gibt es keine automatisierten Tests; geprüft wird nach quickstart.md.

**Organization**: Tasks are grouped by user story to enable independent implementation and testing of each story.

## Format: `[ID] [P?] [Story] Description`

- **[P]**: Can run in parallel (different files, no dependencies)
- **[Story]**: Which user story this task belongs to (e.g., US1, US2)
- Include exact file paths in descriptions

## Path Conventions

- Bestehende Solution: `src/Dockyard.Core/`, `src/Dockyard.Data/`, `src/Dockyard.Web/`,
  `tests/Dockyard.Core.Tests/` (docs/architektur.md Abschnitt 3)

---

## Phase 1: Setup (Shared Infrastructure)

**Purpose**: Ausgangslage sichern

- [ ] T001 Baseline prüfen: `dotnet build` ohne Warnungen und `dotnet test` grün, bevor etwas geändert wird

---

## Phase 2: Foundational (Blocking Prerequisites)

**Purpose**: Archivvermerk im Modell und in der Datenbank; Voraussetzung für beide Stories

**⚠️ CRITICAL**: No user story work can begin until this phase is complete

- [ ] T002 Eigenschaften `IsArchived`, `ArchivedOn`, `ArchiveReason` (von außen nur lesbar, `private set`) an `Project` ergänzen in src/Dockyard.Core/Projects/Project.cs (data-model.md)
- [ ] T003 Länge konfigurieren: `ArchiveReason` „≤ 500“ (`Project.MaxReasonLength`) in src/Dockyard.Data/Configurations/ProjectConfiguration.cs
- [ ] T004 Migration `AddProjectArchive` erzeugen (`dotnet ef migrations add AddProjectArchive --project src/Dockyard.Data --startup-project src/Dockyard.Web`); `IsArchived` mit Standardwert `false` für bestehende Projekte, in src/Dockyard.Data/Migrations/

**Checkpoint**: Modell und Datenbank kennen den Archivvermerk; Verhalten unverändert

---

## Phase 3: User Story 1 - Abgeschlossenes Projekt archivieren (Priority: P1) 🎯 MVP

**Goal**: Abgeschlossene Projekte mit Begründung archivieren; sie verschwinden aus der Projektliste

**Independent Test**: quickstart.md Szenarien 1, 2, 3, 5, 6

### Tests for User Story 1 ⚠️

> **NOTE: Write these tests FIRST, ensure they FAIL before implementation**

- [ ] T005 [P] [US1] Tests für `Project.Archive` in tests/Dockyard.Core.Tests/Projects/ProjectArchiveTests.cs: abgeschlossenes Projekt wird archiviert (Merker, Datum, getrimmte Begründung, Status bleibt `Completed`); geplantes, aktives und storniertes Projekt abgelehnt; bereits archiviertes abgelehnt; leere und zu lange Begründung (> 500 Zeichen) abgelehnt

### Implementation for User Story 1

- [ ] T006 [US1] `Project.Archive(string reason, DateOnly today)` umsetzen, mit der vorhandenen Begründungsprüfung, in src/Dockyard.Core/Projects/Project.cs (data-model.md, Regel und Fehlertexte)
- [ ] T007 [US1] Projektliste: bestehende Abfrage um `.Where(p => !p.IsArchived)` ergänzen; Filter, Suche und `DisplayStatus` bleiben unverändert (FR-010), in src/Dockyard.Web/Components/Pages/Projects.razor
- [ ] T008 [US1] Detailseite: bei abgeschlossenen, nicht archivierten Projekten Karte „Archivieren“ mit Begründung über `ChangeAsync` und `TimeProvider.Today()` und dem Hinweis „Das lässt sich nicht rückgängig machen.“ (FR-001); bei archivierten Hinweis „Archiviert am …“ mit Begründung, in src/Dockyard.Web/Components/Pages/ProjectDetail.razor

**Checkpoint**: User Story 1 ist für sich nutzbar und prüfbar

---

## Phase 4: User Story 2 - Archivierte Projekte einsehen (Priority: P2)

**Goal**: Eigene Ansicht „Archiv“ mit allen archivierten Projekten, Datum und Begründung

**Independent Test**: quickstart.md Szenarien 4 und 7

### Implementation for User Story 2

- [ ] T009 [P] [US2] Neue Seite `Archive.razor` unter `/archiv` (statisch gerendert wie `Home.razor`): Schlüssel (Link zur Detailseite), Titel, Kunde, Schiff, archiviert am, Begründung, sortiert nach Schlüssel, in src/Dockyard.Web/Components/Pages/Archive.razor
- [ ] T010 [US2] Navigationseintrag „Archiv“ nach „Projekte“ in src/Dockyard.Web/Components/Layout/NavMenu.razor

**Checkpoint**: Beide User Stories funktionieren unabhängig

---

## Phase 5: Polish & Cross-Cutting Concerns

**Purpose**: Dokumentation nachziehen (Constitution, Arbeitsweise im Bestand) und Abschlussprüfung

- [ ] T011 [P] Fachkonzept: neuer Abschnitt 4.7 „Archivieren“ (Regeln aus spec.md), R-4.6.1 „alle nicht archivierten Projekte“ in docs/fachkonzept.md
- [ ] T012 [P] CHANGELOG: Eintrag unter „Unveröffentlicht“ (Hinzugefügt: Archivieren, Ansicht „Archiv“) in CHANGELOG.md
- [ ] T013 `dotnet build` ohne Warnungen, `dotnet test` grün
- [ ] T014 quickstart.md Szenarien 1 bis 7 von Hand durchspielen

---

## Dependencies & Execution Order

### Phase Dependencies

- **Setup (Phase 1)**: keine Abhängigkeiten
- **Foundational (Phase 2)**: nach Setup; blockiert beide Stories
- **User Stories (Phase 3–4)**: nach Phase 2; in Reihenfolge P1 → P2 oder parallel
- **Polish (Phase 5)**: nach den Stories

### User Story Dependencies

- **US1 (P1)**: nur Phase 2
- **US2 (P2)**: nur Phase 2; ohne US1 ist das Archiv leer, lässt sich aber mit einem per Datenbank archivierten Projekt prüfen

### Within Each User Story

- Tests zuerst, sie müssen fehlschlagen (T005 vor T006)
- Core vor Oberfläche

### Parallel Opportunities

- T005 parallel zu T007 (andere Dateien)
- T009 parallel zu allen Tasks aus US1
- T011 und T012 parallel

---

## Parallel Example: User Story 1

```bash
Task: "Tests für Project.Archive in tests/Dockyard.Core.Tests/Projects/ProjectArchiveTests.cs"
Task: "Projektliste: Abfrage um !IsArchived ergänzen in src/Dockyard.Web/Components/Pages/Projects.razor"
```

---

## Implementation Strategy

### MVP First (User Story 1 Only)

1. Phase 1 und 2
2. Phase 3 (US1)
3. **STOP and VALIDATE**: quickstart.md Szenarien 1, 2, 3, 5, 6
4. Ausliefern, wenn gewünscht: Die Liste wird schon übersichtlich

### Incremental Delivery

1. Setup + Foundational
2. US1 → prüfen → ausliefern (MVP)
3. US2 → prüfen
4. Polish: Dokumentation, Abschlussprüfung

---

## Notes

- [P] tasks = different files, no dependencies
- [Story] label maps task to specific user story for traceability
- Statusanzeige der Projektliste nicht anfassen (FR-010); der Bug `HFL-PER-02` ist ein eigener Vorgang
- `src/Dockyard.Web/Api/*` nicht anfassen (FR-007)
- Commit after each task or logical group
