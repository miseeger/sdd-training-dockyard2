# Vertrag: `GET /api/v1/projects`

| | |
|---|---|
| Version | 1.0.0, eingefroren seit Dockyard 1.3.0 (2025-09-15) |
| Eigentümer | Dockyard (Tomás Okoye) |
| Konsumenten | Kontor (Zeitbuchung auf Projekte), Controlling |
| Entscheidung | [ADR-0004](../adr/0004-api-v1-eingefroren.md) |

Dieses Dokument ist der **verbindliche Vertrag**. Weicht Dockyard davon ab, ist das ein Fehler in Dockyard. Änderungen nur nach ADR-0004: additiv nach Absprache oder als neue Version.

## Anfrage

```http
GET /api/v1/projects
GET /api/v1/projects?status=active
```

| Parameter | Pflicht | Werte | Bedeutung |
|---|---|---|---|
| `status` | nein | `planned`, `active`, `completed`, `cancelled` (Groß-/Kleinschreibung egal) | Nur Projekte mit diesem Status |

Keine Authentifizierung (nur im Stationsnetz erreichbar), kein Paging.

## Antwort `200 OK`

`Content-Type: application/json; charset=utf-8`. Ein JSON-Array, ein Element je Projekt:

| Feld | Typ | Immer gesetzt | Bedeutung |
|---|---|---|---|
| `key` | string | ja | Projektschlüssel, z. B. `HFL-PER-02` (ändert sich nie) |
| `title` | string | ja | Titel des Projekts |
| `customer` | string | ja | Name des Kunden |
| `ship` | string | ja | Name des Schiffs |
| `status` | string | ja | `planned`, `active`, `completed` oder `cancelled`: der gespeicherte Status (Fachkonzept R-4.2.4) |
| `plannedStart` | string (Datum `yyyy-MM-dd`) | ja | Geplanter Beginn |
| `plannedEnd` | string (Datum `yyyy-MM-dd`) | ja | Geplantes Ende |
| `completedOn` | string (Datum `yyyy-MM-dd`) oder `null` | ja | Abschlussdatum, nur bei `completed` gesetzt |

```json
[
  {
    "key": "HFL-PER-02",
    "title": "Lebenserhaltung prüfen Perihel",
    "customer": "Helix Frachtlinien",
    "ship": "Perihel",
    "status": "completed",
    "plannedStart": "2026-03-09",
    "plannedEnd": "2026-12-15",
    "completedOn": "2026-03-18"
  }
]
```

## Zusagen

1. Ohne `status` liefert die Schnittstelle **alle** Projekte, in jedem Status (Fachkonzept R-6.1). Welche Projekte ein Konsument anzeigt oder bebuchbar macht, entscheidet er selbst.
2. Die Liste ist **aufsteigend nach `key`** sortiert.
3. Feldnamen, Typen, Datumsformat und die vier Statuswerte ändern sich nicht. Neue Statuswerte gibt es in v1 nicht.
4. Ein Projekt verschwindet nie aus der Antwort (Projekte werden nicht gelöscht).
5. Lesend, ohne Seiteneffekte; beliebig oft wiederholbar.

## Fehler

| Fall | Antwort |
|---|---|
| Unbekannter Wert für `status` | `400 Bad Request` mit Problem Details (RFC 9457), `title` = `Unknown status`, `detail` nennt die erlaubten Werte |
| Datenbank nicht erreichbar | `500 Internal Server Error` mit Problem Details |

```json
{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.1",
  "title": "Unknown status",
  "status": 400,
  "detail": "Unknown status 'archived'. Allowed values: planned, active, completed, cancelled."
}
```

## Prüfen

Automatisierte Vertragstests gibt es noch nicht (Architektur, TS-2). Vor jedem Release prüfen wir von Hand:

```powershell
Invoke-RestMethod http://localhost:5000/api/v1/projects | Select-Object -First 3
Invoke-RestMethod "http://localhost:5000/api/v1/projects?status=completed" | Measure-Object
```
