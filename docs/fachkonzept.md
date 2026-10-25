# Fachkonzept Dockyard

| | |
|---|---|
| Stand | Version 1.4 (April 2026) |
| Verantwortlich | Ilka Brandt (Quartiermeisterin), fachlich · Tomás Okoye (Chefingenieur), technisch |
| Änderungen | Dieses Dokument beschreibt, was Dockyard tun **soll**. Ändert sich eine Regel, ändern wir zuerst dieses Dokument, dann den Code. |

## 1. Zweck

Die GSC wartet und repariert Schiffe für Reedereien und Bergbaugesellschaften. Dockyard hält fest, **für wen** wir arbeiten (Kunden), **woran** (Schiffe), **was** zu tun ist (Projekte) und **wo** ein Schiff dafür liegt (Dockbelegung). Andere Anwendungen der GSC lesen die Projekte über eine Schnittstelle.

Nicht Teil von Dockyard: Zeiterfassung (Kontor), Abwesenheiten (Crewboard), Rechnungen, Material.

## 2. Begriffe und Nutzer

| Begriff | Bedeutung |
|---|---|
| Kunde | Reederei oder Bergbaugesellschaft mit dreistelligem Kürzel, z. B. `HFL` für Helix Frachtlinien |
| Schiff | Gehört genau einem Kunden, hat ein dreistelliges Kürzel, z. B. `PER` für die Perihel |
| Projekt | Ein Wartungsauftrag für genau ein Schiff, z. B. „Lebenserhaltung prüfen Perihel“ |
| Projektschlüssel | Eindeutige Kennung eines Projekts, z. B. `HFL-PER-02` |
| Dock | Einer der vier Liegeplätze der Werft: Dock 1 bis Dock 4 |
| Dockbelegung | Ein Schiff liegt für ein Projekt von einem Tag bis zu einem Tag in einem Dock |

**Nutzer:** Quartiermeisterei, Schichtleitung und Technik der GSC. Dockyard läuft im Stationsnetz und kennt **keine Anmeldung und keine Rollen**; alle Nutzer dürfen alles.

## 3. Kunden und Schiffe

| Nr. | Regel |
|---|---|
| R-3.1 | Das Kürzel eines Kunden besteht aus genau drei Großbuchstaben und ist eindeutig. Es ändert sich nach dem Anlegen nicht. |
| R-3.2 | Das Kürzel eines Schiffs besteht aus genau drei Großbuchstaben oder Ziffern und ist je Kunde eindeutig. Es ändert sich nach dem Anlegen nicht. |
| R-3.3 | Kunden und Schiffe werden nicht gelöscht. |

## 4. Projekte

### 4.1 Projektschlüssel

| Nr. | Regel |
|---|---|
| R-4.1.1 | Der Schlüssel hat die Form `<Kunde>-<Schiff>-<Nr>`, z. B. `HFL-PER-02`. |
| R-4.1.2 | Die Nummer läuft je Schiff, ist zweistellig und wird beim Anlegen vergeben: höchste vorhandene Nummer des Schiffs plus eins. |
| R-4.1.3 | Der Schlüssel ändert sich nie. Andere Anwendungen und Papiere beziehen sich darauf. |

### 4.2 Status

Jedes Projekt hat genau einen Status. Er wird **gespeichert** und ändert sich nur durch eine der Aktionen unten, nie von selbst durch das Datum.

```mermaid
stateDiagram-v2
    [*] --> Geplant : anlegen
    Geplant --> Aktiv : starten
    Aktiv --> Abgeschlossen : abschließen
    Geplant --> Storniert : stornieren
    Aktiv --> Storniert : stornieren
    Abgeschlossen --> [*]
    Storniert --> [*]
```

| Nr. | Regel |
|---|---|
| R-4.2.1 | Ein neues Projekt ist **geplant**. |
| R-4.2.2 | Nur ein geplantes Projekt kann **gestartet** werden; es ist dann **aktiv**. |
| R-4.2.3 | **Abgeschlossen** und **storniert** sind endgültig. Ein Projekt kommt aus diesen Status nicht zurück. |
| R-4.2.4 | Überall, wo Dockyard den Status eines Projekts zeigt (Liste, Detailseite, Schnittstelle), ist es dieser gespeicherte Status. |

### 4.3 Abschließen

| Nr. | Regel |
|---|---|
| R-4.3.1 | Nur ein aktives Projekt kann abgeschlossen werden. |
| R-4.3.2 | Beim Abschließen wird das **Abschlussdatum** erfasst. Es liegt nicht in der Zukunft und nicht vor dem geplanten Beginn. |
| R-4.3.3 | Ein Projekt darf **vor dem geplanten Ende** abgeschlossen werden. Das geplante Ende bleibt dann, wie es war (es dokumentiert die Planung). |

### 4.4 Stornieren

| Nr. | Regel |
|---|---|
| R-4.4.1 | Geplante und aktive Projekte können storniert werden. |
| R-4.4.2 | Ein **Grund** ist Pflicht (Freitext, höchstens 500 Zeichen). Dockyard speichert ihn mit dem Datum der Stornierung. |

### 4.5 Bearbeiten

| Nr. | Regel |
|---|---|
| R-4.5.1 | Titel, Beschreibung und geplanter Zeitraum lassen sich ändern, solange das Projekt geplant oder aktiv ist. |
| R-4.5.2 | Abgeschlossene und stornierte Projekte sind **schreibgeschützt**. |
| R-4.5.3 | Das geplante Ende liegt nicht vor dem geplanten Beginn. Der Titel ist Pflicht (höchstens 120 Zeichen). |
| R-4.5.4 | Projekte werden nicht gelöscht. |

### 4.6 Projektliste

| Nr. | Regel |
|---|---|
| R-4.6.1 | Die Projektliste zeigt **alle nicht archivierten** Projekte (4.7), sortiert nach Schlüssel, mit Titel, Kunde, Schiff, geplantem Zeitraum und Status (R-4.2.4). |
| R-4.6.2 | Sie lässt sich nach Status filtern und nach Schlüssel, Titel und Schiff durchsuchen. |

### 4.7 Archivieren

| Nr. | Regel |
|---|---|
| R-4.7.1 | Nur **abgeschlossene** Projekte lassen sich archivieren, eins nach dem anderen. Der Status bleibt „Abgeschlossen“. |
| R-4.7.2 | Eine **Begründung** ist Pflicht (Freitext, höchstens 500 Zeichen). Dockyard speichert sie mit dem Datum der Archivierung. |
| R-4.7.3 | Archivierte Projekte stehen nicht in der Projektliste, sondern in der Ansicht **„Archiv“**. Ihre Detailseite bleibt erreichbar, ihre Dockbelegungen bleiben erhalten. |
| R-4.7.4 | Eine Archivierung lässt sich nicht zurücknehmen. Es wird nichts automatisch archiviert. |
| R-4.7.5 | Die Schnittstelle liefert archivierte Projekte weiter, unverändert (R-6.1). |

## 5. Dockbelegung

| Nr. | Regel |
|---|---|
| R-5.1 | Eine Belegung verbindet ein Dock, ein Projekt und einen Zeitraum aus ganzen Tagen (von und bis jeweils einschließlich). |
| R-5.2 | Belegen lassen sich nur **geplante und aktive** Projekte. |
| R-5.3 | Die Belegungen eines Docks **überschneiden sich nicht**. |
| R-5.4 | Belegungen, die noch nicht begonnen haben, lassen sich entfernen. Laufende und vergangene Belegungen bleiben als Historie erhalten. |
| R-5.5 | Die Übersicht zeigt, welches Dock heute für welches Projekt belegt ist. |

## 6. Schnittstelle für andere Anwendungen

Dockyard stellt die Projekte über `GET /api/v1/projects` bereit. Konsumenten sind Kontor (Zeitbuchung auf Projekte) und das Controlling. Die Schnittstelle ist ein **eingefrorener Vertrag**; Felder, Formate und Verhalten stehen in [api/projects-v1.md](api/projects-v1.md).

| Nr. | Regel |
|---|---|
| R-6.1 | Die Schnittstelle liefert **alle** Projekte mit ihrem gespeicherten Status. Welche Projekte ein Konsument braucht, entscheidet er selbst (z. B. über den Filter `status`). |
| R-6.2 | Änderungen am Vertrag gibt es nur als neue Version (`/api/v2`) oder als additive Erweiterung nach Absprache mit allen Konsumenten. |
