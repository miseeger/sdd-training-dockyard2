# Data Model: Projekte archivieren

Bestehendes Modell: docs/architektur.md Abschnitt 4. Dieses Feature erweitert nur `Project`.

## Project (erweitert)

| Feld | Typ | Pflicht | Regel |
|---|---|---|---|
| `IsArchived` | bool | ja, Standard `false` | `true` nach `Archive` |
| `ArchivedOn` | DateOnly? | nein | Datum der Archivierung |
| `ArchiveReason` | string? (≤ 500) | nein | Begründung der Archivierung |

Unverändert: `Status` und alle Übergänge (Fachkonzept 4.2), `IsReadOnly`.

## Regel

| Aktion | Voraussetzung | Wirkung | Fehler (`DomainRuleException`) |
|---|---|---|---|
| `Archive(reason, today)` | `Status == Completed`, `IsArchived == false`, Begründung nicht leer, ≤ 500 Zeichen | `IsArchived = true`, `ArchivedOn = today`, `ArchiveReason = reason.Trim()` | „Nur abgeschlossene Projekte können archiviert werden.“ · „Das Projekt ist bereits archiviert.“ · „Bitte eine Begründung für die Archivierung angeben.“ · „Die Begründung darf höchstens 500 Zeichen lang sein.“ |

## Datenbank

Tabelle `Projects`, Migration `AddProjectArchive`: drei neue Spalten wie oben, `IsArchived` mit
Standardwert `0`, damit bestehende Projekte nicht archiviert sind. Keine Datenübernahme.
