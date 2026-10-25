# Vertrag: GET /api/v1/projects (unverändert)

**Verbindlich ist** [docs/api/projects-v1.md](../../../docs/api/projects-v1.md), Eigentümer
Dockyard (ADR-0004). Dieses Feature ändert den Vertrag **nicht** und legt keinen neuen an
(FR-007, Constitution IV).

| Zusage im Vertrag | Bedeutung für archivierte Projekte |
|---|---|
| 1. Ohne `status` alle Projekte | Archivierte Projekte sind weiter enthalten |
| 3. Nur vier Statuswerte | Archivierte Projekte haben weiter `completed` |
| 4. Ein Projekt verschwindet nie | Archivieren entfernt kein Projekt aus der Antwort |
| Feldliste | Kein neues Feld (`isArchived` o. Ä. gibt es in v1 nicht) |

Prüfung: [quickstart.md](../quickstart.md), Szenario 6.
