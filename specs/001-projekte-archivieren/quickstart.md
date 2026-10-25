# Quickstart: Projekte archivieren prüfen

Voraussetzungen: Dockyard läuft lokal in `Development` mit frischer Datenbank (README,
Schnellstart; vorher `dotnet ef database drop`, damit die Beispieldaten neu entstehen).
`dotnet test` ist grün.

| Nr. | Szenario | Schritte | Erwartet |
|---|---|---|---|
| 1 | Archivieren (US1) | Detailseite `NSL-KOR-01`: Karte „Archivieren“ mit dem Hinweis „Das lässt sich nicht rückgängig machen.“; Begründung „Jahresinspektion 2023, abgerechnet“, „Archivieren“ | Vermerk „Archiviert am …“ mit Begründung, Status „Abgeschlossen“; in der Projektliste fehlt `NSL-KOR-01` (26 statt 27) |
| 2 | Nur abgeschlossene (US1) | Detailseite `NSL-KOR-08` (aktiv) | Keine Aktion „Archivieren“ |
| 3 | Begründung Pflicht (US1) | Detailseite `NSL-KOR-02`, „Archivieren“ ohne Begründung | Meldung „Bitte eine Begründung für die Archivierung angeben.“, nichts archiviert |
| 4 | Archiv (US2) | Navigation „Archiv“ | `NSL-KOR-01` mit Datum und Begründung, Link zur Detailseite |
| 5 | Statusanzeige unverändert (FR-010) | Projektliste, Suche „HFL-PER-02“ | `HFL-PER-02` steht dort wie vor dem Feature mit „Aktiv“ (gemeldeter Bug, nicht Teil des Features) |
| 6 | Vertrag unverändert (FR-007, SC-002) | `Invoke-RestMethod http://localhost:<port>/api/v1/projects \| ConvertTo-Json > vorher.json`, `HFL-PER-02` archivieren, erneut abrufen nach `nachher.json`, `Compare-Object (Get-Content vorher.json) (Get-Content nachher.json)` | Keine Unterschiede; `HFL-PER-02` weiter mit `completed` |
| 7 | Dockbelegung (FR-009) | Detailseite `HFL-PER-02` (archiviert) | Belegung Dock 3, 09.03.–20.03.2026, weiter sichtbar |
