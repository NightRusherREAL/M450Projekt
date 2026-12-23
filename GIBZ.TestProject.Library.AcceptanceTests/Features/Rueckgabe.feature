# language: de
Funktionalität: Rückgabe und Mahngebühren (A06, A08)
  Als Mitarbeiterin der Bibliothek
  möchte ich Medien zurücknehmen und allfällige Mahngebühren verrechnen,
  damit die Medien wieder ausgeliehen werden können.

  Szenariogrundriss: Mahngebühr bei der Rückgabe
    Angenommen Mitglied <Mitglied> hat das Medium <Medium> ausgeliehen und die Rückgabefrist war vor <Tage> Tagen
    Wenn das Medium <Medium> zurückgegeben wird
    Dann beträgt die Mahngebühr CHF <Gebühr>
    Und das Medium <Medium> ist wieder verfügbar

    Beispiele:
      | Mitglied | Kategorie | Medium | Typ  | Tage | Gebühr |
      | 1        | Erwachsen | 101    | Buch | 0    | 0.00   |
      | 1        | Erwachsen | 101    | Buch | 4    | 2.00   |
      | 1        | Erwachsen | 201    | DVD  | 3    | 3.00   |
      | 2        | Kind      | 201    | DVD  | 3    | 1.50   |
      | 5        | Erwachsen | 202    | DVD  | 50   | 20.00  |
