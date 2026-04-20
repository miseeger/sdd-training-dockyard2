# ADR-0004: `/api/v1/projects` als eingefrorener Vertrag

- **Status:** angenommen (2025-08-25), umgesetzt in 1.3.0
- **Beteiligt:** Tomás Okoye

## Kontext

Kontor (die neue Zeitbuchung) und das Controlling brauchen die Projekte aus Dockyard. Beide werden von anderen Leuten und in einem anderen Takt entwickelt. Ändert sich die Schnittstelle unbemerkt, bucht morgen niemand mehr auf Projekte.

## Entscheidung

- Dockyard stellt `GET /api/v1/projects` bereit, beschrieben in [docs/api/projects-v1.md](../api/projects-v1.md). **Dieses Dokument ist der verbindliche Vertrag**; Dockyard ist sein Eigentümer.
- Version 1 ist **eingefroren**: Felder, Namen, Formate, Statuswerte, Sortierung und Verhalten (welche Projekte geliefert werden) ändern sich nicht.
- Erweiterungen nur **additiv** nach Absprache mit allen Konsumenten oder als neue Version `/api/v2`.

## Folgen

- Konsumenten können sich auf den Vertrag verlassen.
- `ProjectDto` ist bewusst vom Fachmodell getrennt; interne Umbauten müssen auf das Format von v1 abgebildet werden.
