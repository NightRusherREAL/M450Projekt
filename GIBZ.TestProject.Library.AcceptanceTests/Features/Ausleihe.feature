# language: de
Funktionalität: Ausleihe (A02, A03, A04, A07)
  Als Mitarbeiterin der Bibliothek
  möchte ich Medien an Mitglieder ausleihen,
  damit die Mitglieder die Medien nach Hause nehmen können.

  Szenario: Verfügbares Buch ausleihen
    Wenn Mitglied 1 das Medium 103 ausleiht
    Dann wird die Ausleihe ausgeführt
    Und die Rückgabefrist ist in 28 Tagen

  Szenario: Bereits ausgeliehenes Medium kann nicht ausgeliehen werden
    Angenommen Mitglied 5 hat das Medium 101 ausgeliehen
    Wenn Mitglied 1 das Medium 101 ausleiht
    Dann wird die Ausleihe abgelehnt

  Szenariogrundriss: Ausleihlimit für Erwachsene und Kinder
    Angenommen Mitglied <Mitglied> hat <Anzahl> Medien ausgeliehen
    Wenn Mitglied <Mitglied> das Medium 110 ausleiht
    Dann wird die Ausleihe <Ergebnis>

    Beispiele:
      | Mitglied | Kategorie | Anzahl | Ergebnis   |
      | 5        | Erwachsen | 4      | ausgeführt |
      | 5        | Erwachsen | 5      | abgelehnt  |
      | 6        | Kind      | 2      | ausgeführt |
      | 6        | Kind      | 3      | abgelehnt  |

  Szenariogrundriss: Mitglieder mit offenen Gebühren ab CHF 10.00 sind gesperrt
    Wenn Mitglied <Mitglied> das Medium 101 ausleiht
    Dann wird die Ausleihe <Ergebnis>

    Beispiele:
      | Mitglied | Name           | Offene Gebühren | Ergebnis   |
      | 7        | Lea Zimmermann | 2.00            | ausgeführt |
      | 4        | Sara Iten      | 10.00           | abgelehnt  |
      | 3        | Peter Odermatt | 12.50           | abgelehnt  |
