# Architekturentscheidungen (ADRs)

Ein ADR (Architecture Decision Record) hält **eine** Entscheidung fest, die man später nicht aus dem Code ablesen kann: was wir entschieden haben, warum und was es kostet. Wir schreiben ADRs seit Anfang 2024; ältere Grundentscheidungen (Blazor, EF Core) stehen in der [Architektur](../architektur.md), Abschnitt 1. Eine Entscheidung wird nicht gelöscht; wird sie abgelöst, verweist sie auf die neue.

| Nr. | Titel | Status | Datum |
|---|---|---|---|
| [0001](0001-zentrale-build-einstellungen.md) | Zentrale Build- und Paketeinstellungen | angenommen | 2024-01-08 |
| [0002](0002-fachregeln-im-core.md) | Fachregeln gehören in Dockyard.Core | angenommen | 2024-05-21 |
| [0003](0003-tests-fuer-den-core.md) | Tests für den Core: MSTest, keine Mock-Bibliotheken | angenommen | 2024-05-21 |
| [0004](0004-api-v1-eingefroren.md) | `/api/v1/projects` als eingefrorener Vertrag | angenommen | 2025-08-25 |
