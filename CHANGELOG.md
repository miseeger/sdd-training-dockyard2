# Changelog

Alle nennenswerten Änderungen an Dockyard. Format nach [Keep a Changelog](https://keepachangelog.com/de/1.1.0/), Versionen nach [Semantic Versioning](https://semver.org/lang/de/).

Bis Version 1.3.x lag Dockyard in TFVC; die Historie dort ist archiviert. Seit 1.4.0 liegt Dockyard in Git.

## [Unveröffentlicht]

### Hinzugefügt
- Abgeschlossene Projekte lassen sich mit Begründung archivieren. Archivierte Projekte stehen nicht mehr in der Projektliste, sondern in der neuen Ansicht „Archiv“. Die Schnittstelle `/api/v1/projects` bleibt unverändert.

## [1.4.1] – 2026-05-06

### Behoben
- Die Suche in der Projektliste fand Schiffe nur bei exakter Groß- und Kleinschreibung („perihel“ fand die Perihel nicht).

## [1.4.0] – 2026-04-20

### Hinzugefügt
- Suche in der Projektliste nach Schlüssel, Titel und Schiff.

### Geändert
- Umstellung auf .NET 10 und EF Core 10.
- Kunden und Schiffe auf einer Seite.
- Repository von TFVC nach Git migriert.

## [1.3.0] – 2025-09-15

### Hinzugefügt
- Schnittstelle `GET /api/v1/projects` für Kontor und das Controlling (ADR-0004, Vertrag in `docs/api/projects-v1.md`).

## [1.2.1] – 2024-09-02

### Behoben
- Ein Projekt ließ sich mit einem Abschlussdatum in der Zukunft abschließen.

## [1.2.0] – 2024-06-10

### Geändert
- Der Projektstatus wird gespeichert statt aus dem geplanten Zeitraum abgeleitet. Neue Aktionen auf der Detailseite: Starten, Abschließen, Stornieren. Bestehende Projekte wurden per Migration übernommen.
- Fachregeln wandern in `Dockyard.Core` (ADR-0002).
- Umstellung auf .NET 8 und die Blazor Web App mit Interactive Server.

### Hinzugefügt
- Stornierungen brauchen einen Grund.
- Erste automatisierte Tests für den Core (ADR-0003).

## [1.1.1] – 2024-01-15

### Geändert
- Zentrale Build- und Paketeinstellungen, Warnungen als Fehler (ADR-0001).

## [1.1.0] – 2023-11-06

### Hinzugefügt
- Dockbelegung für Dock 1 bis Dock 4, mit Prüfung auf Überschneidungen.

## [1.0.0] – 2023-05-08

### Hinzugefügt
- Erste Version: Kunden, Schiffe, Projekte mit Projektschlüssel. Der Status eines Projekts ergibt sich aus dem geplanten Zeitraum; Projekte können storniert werden.
