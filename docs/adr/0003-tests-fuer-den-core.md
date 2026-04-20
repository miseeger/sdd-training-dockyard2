# ADR-0003: Tests für den Core: MSTest, keine Mock-Bibliotheken

- **Status:** angenommen (2024-05-21), umgesetzt ab 1.2.0
- **Beteiligt:** Tomás Okoye

## Kontext

Bis Version 1.1 hatte Dockyard keine automatisierten Tests. Mit ADR-0002 wandern die Fachregeln in einen Core ohne Abhängigkeiten; dort lassen sie sich einfach testen.

## Entscheidung

- **MSTest** wie in den anderen .NET-Projekten der GSC, Projekt `tests/Dockyard.Core.Tests`.
- **Pflicht:** Jede neue oder geänderte Fachregel im Core bekommt Tests. Testnamen nach `Methode_Situation_Ergebnis`.
- **Keine Mock-Bibliotheken.** Wo etwas zu ersetzen ist, schreiben wir ein Test-Double selbst.
- Oberfläche, Datenzugriff und Schnittstelle prüfen wir vor jedem Release von Hand.

## Folgen

- Die Fachregeln sind abgesichert, die Tests laufen in Millisekunden.
- Fehler in Seiten und Abfragen fallen erst beim Prüfen von Hand auf (Architektur, TS-2).
