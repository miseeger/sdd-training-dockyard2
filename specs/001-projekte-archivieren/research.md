# Research: Projekte archivieren

## R1: Archiv als Vermerk, nicht als Status

- **Decision:** Drei neue Felder an `Project` (`IsArchived`, `ArchivedOn`, `ArchiveReason`). Der
  Status bleibt „Abgeschlossen“.
- **Rationale:** FR-008 verlangt ein unverändertes Statusmodell, und der Vertrag kennt genau vier
  Statuswerte (docs/api/projects-v1.md, Zusage 3). Ein neuer Status „Archiviert“ würde beides brechen.
- **Alternatives considered:** Neuer Wert in `ProjectStatus` (bricht Vertrag und Statusmodell);
  eigene Tabelle `ProjectArchive` (mehr Aufwand ohne Nutzen, es gibt kein Zurücknehmen).

## R2: Regel im Core nach dem Muster von `Cancel`

- **Decision:** `Project.Archive(string reason, DateOnly today)`. Prüft Status, Merker und
  Begründung; die Begründung nutzt dieselbe Prüfung wie der Stornogrund (`MaxReasonLength` 500).
- **Rationale:** Constitution II und III; `Cancel` hat dieselbe Form (Begründung, Datum von außen).
- **Alternatives considered:** Prüfung in der Seite (verstößt gegen Prinzip II).

## R3: Projektliste nur in der Abfrage ändern

- **Decision:** `Projects.razor` lädt nur Projekte mit `!IsArchived`. Filter, Suche und die
  Statusanzeige (`DisplayStatus`) bleiben unverändert.
- **Rationale:** FR-004 verlangt das Ausblenden auch in Filter und Suche; das erledigt die Abfrage.
  FR-010 verlangt, dass die Statusanzeige bleibt, wie sie ist (Bug `HFL-PER-02` ist ein eigenes
  Thema).
- **Alternatives considered:** Statusanzeige bei dieser Gelegenheit in den Core ziehen (ändert
  sichtbares Verhalten der Liste, verstößt gegen FR-010).

## R4: Ansicht „Archiv“ als eigene Seite

- **Decision:** Neue Seite `Archive.razor` unter `/archiv`, nur lesend, ohne Render-Modus
  (statisch gerendert wie `Home.razor`), Eintrag „Archiv“ in der Navigation nach „Projekte“.
- **Rationale:** FR-005 (eigene Ansicht, über die Navigation erreichbar); zum Lesen braucht die Seite
  keine Interaktion.

## R5: Vertrag nur referenzieren

- **Decision:** `contracts/api-v1-projects.md` verweist auf den verbindlichen Vertrag und sagt,
  was das Feature für ihn bedeutet. Kein neuer Vertrag.
- **Rationale:** Constitution IV; der verbindliche Vertrag steht schon im Repository.
