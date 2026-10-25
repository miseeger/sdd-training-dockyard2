# Feature Specification: Projekte archivieren

**Feature Branch**: `001-projekte-archivieren`

**Created**: 2026-10-25

**Status**: Draft

**Input**: User description: "Ergänze Dockyard um das Archivieren von Projekten. Die Quartiermeisterei findet in der Projektliste nichts mehr, weil dort alle Projekte seit 2023 stehen. Abgeschlossene Projekte sollen sich mit einer Begründung archivieren lassen. Archivierte Projekte verschwinden aus der Projektliste, bleiben aber einsehbar. Was bleibt, wie es ist: Der Vertrag GET /api/v1/projects (docs/api/projects-v1.md). Das Statusmodell: Geplant, Aktiv, Abgeschlossen, Storniert (docs/fachkonzept.md, 4.2). Bestehende Dockbelegungen. Die Statusanzeige in der Projektliste (Meldung zu HFL-PER-02) ist ein eigener Bug und nicht Teil dieses Features."

## Clarifications

### Session 2026-10-25

- Q: Wo sollen archivierte Projekte einsehbar sein: über einen Schalter in der Projektliste oder in einer eigenen Ansicht? → A: In einer eigenen Ansicht „Archiv“, erreichbar über die Navigation.
- Q: Was passiert, wenn ein Projekt versehentlich archiviert wurde: Soll sich eine Archivierung zurücknehmen lassen? → A: Nicht Teil dieses Features; archiviert wird nur, was wirklich erledigt ist. Archivieren ist damit endgültig, und die Seite sagt das vor dem Archivieren.
- Q: Gelten für die Begründung dieselben Grenzen wie für den Stornogrund (Pflicht, höchstens 500 Zeichen)? → A: Ja.

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Abgeschlossenes Projekt archivieren (Priority: P1)

Die Quartiermeisterin öffnet ein abgeschlossenes Projekt, archiviert es mit einer Begründung,
und es erscheint danach nicht mehr in der Projektliste. So wird die Liste Schritt für Schritt
wieder übersichtlich.

**Why this priority**: Das ist der Kern der Meldung „Die Projektliste ist voll mit alten
Projekten“. Ohne Archivieren gibt es keinen Nutzen.

**Independent Test**: Ein abgeschlossenes Projekt archivieren und prüfen, dass es in der
Projektliste fehlt, während alle anderen Projekte unverändert dort stehen.

**Acceptance Scenarios**:

1. **Given** das Projekt `NSL-KOR-01` ist abgeschlossen, **When** die Quartiermeisterin es mit
   der Begründung „Jahresinspektion 2023, abgerechnet“ archiviert, **Then** ist es archiviert,
   sein Status bleibt „Abgeschlossen“, und es erscheint nicht mehr in der Projektliste.
2. **Given** das Projekt `NSL-KOR-08` ist aktiv, **When** jemand versucht, es zu archivieren,
   **Then** lehnt Dockyard das ab und nennt den Grund: Nur abgeschlossene Projekte lassen sich
   archivieren.
3. **Given** das Projekt `NSL-KOR-02` ist abgeschlossen, **When** jemand es ohne Begründung
   archivieren will, **Then** lehnt Dockyard das ab und verlangt eine Begründung.

---

### User Story 2 - Archivierte Projekte einsehen (Priority: P2)

Wer ein archiviertes Projekt sucht, etwa für eine Rückfrage des Kunden, findet es weiterhin
und sieht alle Angaben, dazu wann und warum es archiviert wurde.

**Why this priority**: Archivieren darf keine Information verlieren; sonst traut sich niemand,
es zu benutzen.

**Independent Test**: Ein Projekt archivieren, es in der Ansicht „Archiv“ wiederfinden und
seine Detailseite öffnen.

**Acceptance Scenarios**:

1. **Given** `NSL-KOR-01` ist archiviert, **When** die Ansicht „Archiv“ geöffnet wird, **Then**
   erscheint `NSL-KOR-01` dort mit Datum und Begründung der Archivierung und einem Link zur
   Detailseite.
2. **Given** `NSL-KOR-01` ist archiviert, **When** seine Detailseite geöffnet wird, **Then**
   zeigt sie alle bisherigen Angaben und den Hinweis „archiviert“ mit Datum und Begründung.

---

### Edge Cases

- Ein archiviertes Projekt hat Dockbelegungen: Sie bleiben erhalten und erscheinen weiter auf
  seiner Detailseite und in der Historie der Dockbelegung.
- Ein bereits archiviertes Projekt wird erneut archiviert: Dockyard lehnt das ab.
- Ein storniertes Projekt soll archiviert werden: Dockyard lehnt das ab (nur abgeschlossene
  Projekte).
- Der Statusfilter „Abgeschlossen“ und die Suche in der Projektliste zeigen nur nicht
  archivierte Projekte.
- Eine Begründung, die nur aus Leerzeichen besteht oder länger als 500 Zeichen ist, wird
  abgelehnt.

## Requirements *(mandatory)*

### Functional Requirements

- **FR-001**: Nutzer MÜSSEN ein abgeschlossenes Projekt archivieren können. Vor dem Archivieren
  MUSS Dockyard darauf hinweisen, dass sich die Archivierung nicht rückgängig machen lässt.
- **FR-002**: Dockyard MUSS für das Archivieren eine Begründung verlangen (Pflicht, höchstens
  500 Zeichen, wie beim Stornogrund) und sie zusammen mit dem Datum der Archivierung speichern.
- **FR-003**: Dockyard MUSS das Archivieren von Projekten ablehnen, die nicht abgeschlossen
  oder bereits archiviert sind, und den Grund nennen.
- **FR-004**: Die Projektliste MUSS archivierte Projekte ausblenden, auch in Statusfilter und
  Suche.
- **FR-005**: Dockyard MUSS eine eigene Ansicht „Archiv“ bieten, erreichbar über die Navigation,
  die alle archivierten Projekte mit Datum und Begründung der Archivierung zeigt.
- **FR-006**: Die Detailseite eines archivierten Projekts MUSS alle Angaben zeigen sowie Datum
  und Begründung der Archivierung.

### Was bleibt, wie es ist

- **FR-007**: Die Schnittstelle `GET /api/v1/projects` DARF sich NICHT ändern: dieselben Felder,
  Formate und Statuswerte, und sie liefert weiterhin alle Projekte, auch archivierte
  (Vertrag docs/api/projects-v1.md).
- **FR-008**: Archivieren DARF den Status eines Projekts und die Übergänge des Statusmodells
  NICHT ändern; ein archiviertes Projekt ist weiterhin „Abgeschlossen“ (Fachkonzept 4.2).
- **FR-009**: Bestehende Dockbelegungen eines archivierten Projekts MÜSSEN erhalten bleiben.
- **FR-010**: Die Statusanzeige in der Projektliste bleibt, wie sie ist; die Meldung zu
  `HFL-PER-02` wird als eigener Bug behandelt und ist nicht Teil dieses Features.

### Key Entities *(include if feature involves data)*

- **Projekt**: bestehender Wartungsauftrag (Fachkonzept Abschnitt 4). Neu: ein
  Archivierungsvermerk mit Datum und Begründung; ein Projekt ist entweder archiviert oder nicht.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: Nach dem Archivieren aller abgeschlossenen Projekte im heutigen Bestand zeigt die
  Projektliste nur noch die 7 nicht archivierten statt 27 Projekte.
- **SC-002**: Die Antwort von `GET /api/v1/projects` ist vor und nach dem Archivieren beliebiger
  Projekte inhaltlich identisch.
- **SC-003**: Jedes archivierte Projekt lässt sich mit höchstens zwei Klicks von der
  Projektliste aus wiederfinden.

## Assumptions

- Archiviert wird einzeln, Projekt für Projekt; ein Massenarchivieren ist nicht Teil dieses
  Features.
- Archivieren dürfen alle Nutzer; Dockyard kennt keine Anmeldung und keine Rollen
  (Fachkonzept Abschnitt 2).
- Eine Archivierung zurückzunehmen ist nicht Teil dieses Features.
- Es wird nichts automatisch archiviert; auch der Bestand wird nur von Hand archiviert.
- Stornierte Projekte sind von diesem Feature nicht betroffen und bleiben in der Liste.
