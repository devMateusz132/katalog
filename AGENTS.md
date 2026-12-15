# Katalog — zasady projektu

- Interfejs po polsku, nazwy plików, klas i metod po angielsku.
- Jeden ekran to jeden `UserControl`: plik `.axaml` i plik `.axaml.cs` w folderze `Screens/`.
- Bez bindingu danych — kontrolki wypełniamy wprost w kodzie ekranu.
- Ekrany przełączamy przez `MainWindow.ShowScreen(...)`.
- Bez dodatkowych bibliotek — tylko to, co daje szablon.
- Dane wczytujemy wyłącznie z pliku `dane/pozycje.txt`, format `tytuł;rok;ocena`.
- Wszystkie pliki w UTF-8.
- Nie zmieniaj `katalog.csproj`, `App.axaml`, `App.axaml.cs` ani `Program.cs`, jeśli prośba ich nie wymienia.
- Metoda nie dłuższa niż 20 linii; jedna rzecz, jedna metoda.
