# Architektur Dockyard

| | |
|---|---|
| Stand | Version 1.4 (April 2026) |
| Verantwortlich | Tomás Okoye |

## 1. Ziele und Grundentscheidungen

- **Wartbar durch ein kleines Team:** drei Projekte, eine Datenbank, keine Frameworks, die wir nicht brauchen.
- **Blazor Web App mit Interactive Server** (seit 1.2.0, vorher Blazor Server): Oberfläche und Schnittstelle in einer Anwendung, das Team schreibt C# statt JavaScript.
- **EF Core mit SQL Server** (in der Entwicklung LocalDB), Schema über Migrationen. Seiten erzeugen über `IDbContextFactory<DockyardDbContext>` **einen Kontext pro Vorgang**; einen Repository-Layer gibt es nicht.
- **Fachregeln im Core** und dort getestet (ADR-0002, ADR-0003).
- **Stabile Schnittstelle** für andere Anwendungen der GSC (ADR-0004).
- Plattform: .NET 10, EF Core 10. Betrieb auf IIS im Stationsnetz, keine Anmeldung.

## 2. Kontext

```mermaid
flowchart LR
    U["Quartiermeisterei,<br/>Schichtleitung, Technik"] -->|Browser| D["Dockyard"]
    D -->|EF Core| DB[("SQL Server<br/>DockyardDb")]
    K["Kontor<br/><small>Zeitbuchung</small>"] -->|"GET /api/v1/projects"| D
    C["Controlling"] -->|"GET /api/v1/projects"| D
```

## 3. Bausteine

| Projekt | Aufgabe | Hängt ab von |
|---|---|---|
| `Dockyard.Core` | Entitäten (`Customer`, `Ship`, `Project`, `Dock`, `DockAssignment`) mit ihren Fachregeln, `ProjectKey`, `ShipRules`, `DomainRuleException` | nichts |
| `Dockyard.Data` | `DockyardDbContext`, Konfigurationen, Migrationen, Beispieldaten für Development | Core, EF Core |
| `Dockyard.Web` | Seiten (Razor-Komponenten), Schnittstelle `/api/v1` | Core, Data |
| `Dockyard.Core.Tests` | MSTest für den Core | Core |

| Seite | Route | Inhalt |
|---|---|---|
| `Home.razor` | `/` | Übersicht: Kennzahlen, Docks heute |
| `Projects.razor` | `/projekte` | Projektliste mit Filter und Suche |
| `ProjectDetail.razor` | `/projekte/{Key}` | Details, Starten, Abschließen, Stornieren, Belegungen |
| `ProjectEdit.razor` | `/projekte/neu`, `/projekte/{Key}/bearbeiten` | Projekt anlegen und bearbeiten |
| `DockSchedule.razor` | `/dockbelegung` | Belegungen ansehen, eintragen, entfernen |
| `CustomersAndShips.razor` | `/kunden` | Kunden und ihre Schiffe |

Die Schnittstelle steht in `Dockyard.Web/Api/ProjectsApiV1.cs`, ihr Antwortformat in `ProjectDto.cs`.

## 4. Datenmodell

```mermaid
erDiagram
    Customers ||--o{ Ships : hat
    Ships ||--o{ Projects : hat
    Docks ||--o{ DockAssignments : hat
    Projects ||--o{ DockAssignments : hat
```

| Migration | Version | Inhalt |
|---|---|---|
| `InitialCreate` | 1.0.0 | Kunden, Schiffe, Projekte |
| `AddDockSchedule` | 1.1.0 | Docks und Belegungen |
| `ExplicitProjectStatus` | 1.2.0 | Gespeicherter Status mit Abschluss- und Stornodaten; bestehende Projekte übernommen |

## 5. So läuft eine Statusänderung

1. Die Seite (z. B. `ProjectDetail.razor`) erzeugt einen neuen `DockyardDbContext`.
2. Sie lädt das Projekt, ruft die Methode der Entität auf (`Start()`, `Complete(...)`, `Cancel(...)`) und speichert.
3. Verletzt der Aufruf eine Fachregel, wirft der Core eine `DomainRuleException`; die Seite zeigt deren Nachricht, gespeichert wird nichts.

## 6. Bekannte technische Schulden

| Nr. | Schuld | Was das heißt |
|---|---|---|
| TS-1 | **Ältere Seiten rechnen noch selbst.** `Projects.razor` bereitet die Anzeige selbst auf, `DockSchedule.razor` prüft Überschneidungen selbst, obwohl `DockAssignment.Overlaps` im Core steht. | Diese Logik ist nicht getestet und steht zum Teil an zwei Stellen |
| TS-2 | **Tests gibt es nur für den Core.** | Seiten, Abfragen und die Schnittstelle prüfen wir von Hand |
