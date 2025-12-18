# Programmierprojekt: <Themenname oder Fancy-Projekttitel>

* Teammitglieder:
1. El-Rabah, Ali
2. Al-Qah, Amgad
3. Al-Swaidi, Ahmed

	
* Team: Team Löwe
* Semester: WiSe 25/26

An dieser Stelle fügen Sie bitte eine kurze Beschreibung Ihres Projektes ein (2-3 Sätze). Außerdem sollten Sie das Logo ändern, in dem Sie die Datei ``img/teaser.png`` austauschen.

<img src="img/teaser.png" alt="Project Logo" width="408">

## Übersicht

- ``concept/`` - Pflichtenheft/Spezifikation des Projektes
- ``program/`` - Visual Studio Projekt
- ``.gitignore`` - bereits erstelltes Git-Ignore (muss evtl. aktualisiert werden)

## Installationsanweisungen

Wie installiert man die Software? Was benötigt man? 

## Erste Schritte

Wie verwendet man das Programm? Hier genügt eine Beschreibung der ersten Schritte.

## Links & Hinweise

1. Markdown Syntax im Gitlab: https://docs.gitlab.com/ee/user/markdown.html (das HTW Gitlab unterstützt nicht alles)
2. Git für Windows: https://git-scm.com/download/win
3. PlantUML: https://plantuml.com/ (falls Sie nicht gerne klicken und Diagramme auch gern im Git verwalten)
4. Gitlab bietet auch eine Kanban-Funktionalität (siehe Boards & Issues) - nutzen Sie dies für Ihr Projektmanagement



## Datenbank einrichten (wichtig!)

Damit das Spiel bei allen Gruppenmitgliedern korrekt funktioniert,
muss die lokale Datenbank einmalig eingerichtet werden.

### Schritte:

1. Projekt von GitLab pullen
2. Visual Studio öffnen
3. Ansicht  Server-Explorer
4. SQL Server  (localdb)\MSSQLLocalDB öffnen
5. Neue Datenbank erstellen:
   Name: Memory_Game_GroupDB
6. SQL-Skript Create_Highscores.sql ausführen
7. Projekt starten
