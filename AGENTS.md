# Katalog — zasady projektu

- Interfejs po polsku, nazwy plików, klas i metod po angielsku.
- Jeden ekran to jeden `UserControl`: plik `.axaml` i plik `.axaml.cs` w folderze `Screens/`.
- Bez bindingu danych — kontrolki wypełniamy wprost w kodzie ekranu.
- Ekrany przełączamy przez `MainWindow.ShowScreen(...)`.
- Bez dodatkowych bibliotek — tylko to, co daje szablon.
- Dane wczytujemy wyłącznie z pliku `dane/pozycje.txt`, format `tytuł;rok;ocena`.
- Wszystkie pliki w UTF-8.
- Nie zmieniaj plików, o które nie było prośby.
- Krótkie metody: jedna rzecz, jedna metoda.
