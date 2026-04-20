# ADR-0002: Fachregeln gehören in Dockyard.Core

- **Status:** angenommen (2024-05-21), umgesetzt ab 1.2.0
- **Beteiligt:** Tomás Okoye, Ilka Brandt

## Kontext

In Version 1.0 und 1.1 standen Regeln dort, wo sie gebraucht wurden: in den Razor-Seiten. Mit dem gespeicherten Projektstatus (1.2.0) kommen Regeln dazu, die an mehreren Stellen gelten. Regeln in Seiten lassen sich nicht testen und laufen auseinander.

## Entscheidung

- **Neue und geänderte Fachregeln** stehen in `Dockyard.Core`: als Methoden der Entitäten (z. B. `Project.Complete(...)`) oder als statische Regelklassen (`ShipRules`).
- Der Core hat **keine Abhängigkeiten** (kein EF Core, kein ASP.NET Core) und liest nie selbst die Uhr; „heute“ kommt als Parameter.
- Verstöße meldet der Core mit `DomainRuleException`; die Nachricht ist für Anwender:innen formuliert.

## Folgen

- Regeln sind testbar (ADR-0003) und gelten überall gleich.
- Ältere Seiten rechnen zum Teil noch selbst. Das räumen wir nicht in einem großen Umbau auf (Architektur, TS-1).
