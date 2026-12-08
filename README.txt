M57 PRO DIAGNOSTIC – Version 1.0 (Frontend-Prototyp)
===================================================

WAS ENTHALTEN IST
- Dunkles Motorsport-Cockpit, responsive für Laptop und Smartphone
- Fahrzeugprofil BMW 535d E61 LCI / M57N2 / 6HP28
- Auswahl: Komplettdiagnose, DDE, EGS, CAS, DSC, FRM/LM, KOMBI, PDC
- Live-Daten-Ansicht als vorbereitete Messwert-Kacheln
- Regelbasierter, lokaler Fehler-Prüfplan für häufige M57-Symptome
- Fahrzeugakte mit Reparatur-/Wartungseinträgen
- Fahrzeugakte bleibt lokal im Browser gespeichert und kann als JSON exportiert werden

STARTEN UNTER WINDOWS 11
1. ZIP-Datei entpacken.
2. index.html doppelklicken. Die Oberfläche öffnet sich im Browser.
3. Für Offline-/PWA-Funktionen und spätere lokale Entwicklung empfiehlt sich ein lokaler Webserver.

WICHTIGE GRENZEN
Diese Version ist ein Frontend-Prototyp. Sie liest NOCH KEINE echten Fahrzeugdaten aus.
Die THOR-WLAN-Verbindung, BMW-spezifische Diagnoseprotokolle, Steuergeräte-Kommunikation,
Fehlercode-Löschung und Live-Messwert-Abfrage sind noch nicht implementiert.

Warum?
Der genaue THOR-Kommunikationsmodus, Netzwerk-Endpunkt, unterstützte Befehle und
BMW-Diagnosezugriff müssen anhand belastbarer Adapter-Dokumentation bzw. Tests verifiziert
werden. Die App darf keine Verbindung oder Messwerte vortäuschen. Insbesondere sind
BMW-spezifische Steuergeräte nicht vollständig über generisches OBD-II erreichbar.

KI-ASSISTENT
Die enthaltene Fehlerhilfe ist eine lokale regelbasierte Demo, kein verbundenes KI-Modell.
Sie gibt Prüfideen, keine sichere Diagnose. Für eine echte KI-Integration braucht es später
einen KI-Dienst/API und eine sichere Weitergabe der relevanten Fehlercodes/Messwerte.

SICHERHEIT
- Fehlercodes nicht blind löschen; zuerst dokumentieren.
- Keine sicherheitsrelevanten Steuergeräte codieren oder Funktionen deaktivieren.
- Kraftstoff-Hochdrucksystem, Airbag-/SRS-Systeme und Antriebsstrang nur fachgerecht prüfen.
- Dies ist ein inoffizielles Projekt und nicht mit BMW AG verbunden.

NÄCHSTE ENTWICKLUNGSSCHRITTE
1. THOR-Adaptermodell und genaue Betriebsart bestätigen.
2. Netzwerk-/Protokollschnittstelle dokumentieren und Verbindung testen.
3. Erst lesenden Zugriff auf generische OBD-Daten implementieren.
4. Danach BMW-spezifische Steuergerätekommunikation einzeln verifizieren.
5. Fehlercode-Datenbank und echte KI-Analyse ergänzen.


IPHONE-INSTALLATION (PWA)
=========================
Diese Version ist für die Installation als Web-App auf dem iPhone vorbereitet
(Manifest, App-Icons, Apple-Meta-Tags und Service Worker). Sie muss zuerst über
eine HTTPS-Adresse veröffentlicht werden; eine lokale ZIP-Datei kann iOS nicht
als eigenständige App installieren.

Nach Veröffentlichung: Auf dem iPhone die HTTPS-Adresse in Safari öffnen,
Teilen antippen und „Zum Home-Bildschirm“ wählen. Danach startet M57 PRO
über ein eigenes Symbol im Vollbild-/Standalone-Modus.

Hinweis: Die Installation als PWA macht aus dem Projekt keine native App und
ermöglicht nicht automatisch den Zugriff auf WLAN-/OBD-Hardware.
