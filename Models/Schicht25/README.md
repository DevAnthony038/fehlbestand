# FEHLBESTAND · Modellquellen

In diesem Ordner liegen 15 bearbeitbare Blender-Dateien mit 110 Einzelobjekten. **Bestand.csv** nennt für jede Datei das zugehörige Skript, die Objekt- und Dreieckszahl sowie den SHA-256-Wert. Maßeinheit ist ein Meter. Modelliert wurde mit Blender 5.3.

## Orientierung

| Bereich | Datei |
| --- | --- |
| Fahrkorb, Scherengitter, rußgeschwärzte Beschläge und Taster | Lastenaufzug25.blend |
| Drehsteller, Prüfhebel, Schieberiegel und Gegenlager | Schrankbeschlag25.blend |
| Verteilung 06, Instrumente, Sicherungen und Schaltfelder | Stromverteilung25.blend |
| Rohrbogen, rote Rückleitung und Wandbefestigungen | Rueckleitung25.blend |
| Ärmel, Handschuhe, Oberkörper und Lampengriff | Dienstkleidung25.blend |
| Beinkleid und Arbeitsstiefel | Arbeitszeug24.blend |
| Holztür hinter dem Pausenmenü | Kanzleituer25.blend |
| Historischer Wandguss im Gang | Wandguss25.blend |
| Empfang, Krankenstube, Werkstatt | Wachstube24.blend, Station24.blend, Schlosserei24.blend |
| Schlafplätze und Wäscherei | Wirtschaft24.blend |
| Wachmann, Mantel, Tasche und Hände | Nachtwache24.blend |
| Schleuse, Abgangsbuch und Schalter | Schleusensatz23.blend |
| Hof und Ausgang | Morgenhof24.blend |

## Weiterarbeiten

Die .blend-Dateien lassen sich direkt öffnen. Die Teile sitzen um ihre Montage- oder Drehpunkte. Ihre endgültige Lage und Animation liegen in der Unity-Szene. Die Arbeitsfarben in Blender dienen der Zuordnung. Der Unity-Shader mischt Holz, lackiertes Blech, Stoff, Abrieb und Beleuchtung im Spiel.

Die Generatoren erzeugen Geometrie in Metern. Die Koordinate (x, y, z) des Spiels wird in Blender zu (x, −z, y). Jeder Dateiname in der Spalte „Skript“ verweist auf den Erzeuger der entsprechenden Szene. Für Änderungen am Skript eine Kopie dieses Ordners einschließlich mesh verwenden. Beispiel für die Ausführung mit Blender im Suchpfad

    blender --background --factory-startup --python-exit-code 1 --python korb25.py

Das Skript schreibt Lastenaufzug25.blend, Lastenaufzug25.json und die zugehörigen .bin-Dateien neu. Manuelle Änderungen an der gleichnamigen .blend-Datei würden dabei überschrieben. Die .json-Dateien protokollieren unter anderem offene Kanten, verworfene Flächen, UV-Degeneration und Volumen. Normalen.txt dokumentiert zusätzlich den Abgleich von Flächenrichtung und Ecknormalen an den hier abgelegten Exporten.

Unity nutzt die bereits importierten Mesh-Assets und Prefabs unter Assets/R19. Ein Speichern in Blender ändert den lokalen Windows-Build nicht automatisch. Die Binärdateien entsprechen dem projektspezifischen Import in Assets/Editor/Ausbau19.cs. Die vollständige Produktionsablage unter work/R19/source enthält auch ältere Bauteile. Die Szenengenerierung liest von dort. Für einen Spieltest der fertigen Szene ist keine Neugenerierung nötig.
