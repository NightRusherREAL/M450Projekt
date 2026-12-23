# language: de
Funktionalität: Mediensuche (A01)
  Als Mitglied der Bibliothek
  möchte ich Medien nach Titel oder Autor suchen,
  damit ich schnell finde, was ich ausleihen möchte.

  Szenariogrundriss: Suche nach Titel oder Autor
    Wenn ich nach "<Suchbegriff>" suche
    Dann erhalte ich <Anzahl> Treffer
    Und der erste Treffer ist "<Erster Treffer>"

    Beispiele:
      | Suchbegriff | Anzahl | Erster Treffer            | Bemerkung                        |
      | heidi       | 2      | Heidi                     | Titel, klein geschrieben         |
      | DÜRRENMATT  | 3      | Der Besuch der alten Dame | Autor, gross geschrieben         |
      | frisch      | 2      | Andorra                   | Teil des Autors                  |
      |             | 15     | Andorra                   | leerer Suchbegriff = alle Medien |
