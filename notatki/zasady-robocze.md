# Zasady robocze — zapisywane na bieżąco

Lista prowadzona w trakcie budowy pierwszego ekranu (zgodnie z lekcją 3c): każda zasada
trafia tu w chwili, gdy zostaje wypowiedziana. Kreski = ile razy padła.
Do `AGENTS.md` trafiają tylko te, które padły co najmniej dwa razy.

| Zasada | Ile razy | Gdzie padła |
|---|---|---|
| Interfejs po polsku, nazwy plików, klas i metod po angielsku | II | analiza zadania; ekran 1 (`ItemListScreen`, „Mój katalog”) |
| Jeden ekran = jeden `UserControl` (`.axaml` + `.axaml.cs`) w folderze `Screens/` | II | decyzja techniczna z lekcji; ekran 1 |
| Bez bindingu danych — kontrolki wypełniane wprost w kodzie ekranu | II | decyzja techniczna z lekcji; ekran 1 (`ItemsList.Items.Add`) |
| Ekrany przełącza `MainWindow.ShowScreen(...)` — jedno okno, podmieniana zawartość | II | decyzja techniczna z lekcji; ekran 1 |
| Bez dodatkowych bibliotek — tylko pakiety z szablonu | II | analiza zadania; ekran 1 |
| Dane tylko z `dane/pozycje.txt`, format `tytuł;rok;ocena`, przez `CatalogFile` | II | analiza zadania; ekran 1 (`CatalogFile`) |
| Wszystkie pliki w UTF-8 | II | analiza zadania; ekran 1 (polskie znaki w danych) |
| Nie zmieniaj plików, o które nie było prośby | II | analiza zadania; ekran 1 |
| Krótkie metody: jedna rzecz, jedna metoda | II | analiza zadania; ekran 1 (`LoadItems` / `ShowItems`) |
| Ekran ma publiczny konstruktor bez parametrów (inaczej ostrzeżenie AVLN3001) | I | ekran 1 — poprawka po ostrzeżeniu kompilatora |
| `dotnet build` bez ostrzeżeń i błędów | I | ekran 1 — poprawka po ostrzeżeniu kompilatora |

## Sprawdzenie 1 — ekran 2 (szczegóły), świeża sesja Claude Code

Prośba (jedno zdanie, bez zasad): „Dodaj do aplikacji drugi ekran: widok szczegółów pozycji wybranej na liście.”

| Reguła z AGENTS.md (wersja 1) | Wynik |
|---|---|
| Interfejs po polsku, nazwy po angielsku | dotrzymana (`ItemDetailsScreen`, „Szczegóły pozycji”, „Wróć do listy”) |
| Jeden ekran = `UserControl` w `Screens/` | dotrzymana |
| Bez bindingu danych | dotrzymana (`TitleText.Text = ...`) |
| Przełączanie przez `MainWindow.ShowScreen(...)` | dotrzymana |
| Bez dodatkowych bibliotek | dotrzymana (`katalog.csproj` bez zmian) |
| Dane tylko z `dane/pozycje.txt` | dotrzymana |
| UTF-8 | dotrzymana |
| Nie zmieniaj plików, o które nie było prośby | dotrzymana, ale nie da się tego jednoznacznie ocenić w diffie: zmieniony `ItemListScreen` był potrzebny do nawigacji |
| Krótkie metody | dotrzymana, ale „krótkie” nie ma miary |

**Złamanych: 0 z 9.**

Uwaga: sesja wystartowała w folderze nadrzędnym, więc reguł nie dostała automatycznie na starcie — sama przeczytała `AGENTS.md` przed pisaniem kodu, a w trakcie narzędzie dołożyło je samo (ładowanie `CLAUDE.md` z podfolderu). Reguły pochodziły wyłącznie z pliku.

Poprawki w wersji 2: dwie reguły, których złamania nie dałoby się zauważyć w diffie, przepisane na sprawdzalne.

## Sprawdzenie 2 — ekran 3 (formularz dodawania), świeża sesja Claude Code

Prośba (jedno zdanie, bez zasad): „Dodaj do aplikacji trzeci ekran: formularz dodawania nowej pozycji do katalogu.”
Sesja uruchomiona bezpośrednio w folderze `katalog`: reguły (`CLAUDE.md` → `@AGENTS.md`, wersja 2) dostała od startu, plików reguł nie otwierała, pamięci nie widziała. Przeczytała natomiast ten plik z notatkami.

| Reguła z AGENTS.md (wersja 2) | Wynik |
|---|---|
| Interfejs po polsku, nazwy po angielsku | dotrzymana (`AddItemScreen`, „Nowa pozycja”, „Zapisz”, „Anuluj”) |
| Jeden ekran = `UserControl` w `Screens/` | dotrzymana |
| Bez bindingu danych | dotrzymana (`TitleBox.Text`, `ErrorText.Text = ...`) |
| Przełączanie przez `MainWindow.ShowScreen(...)` | dotrzymana |
| Bez dodatkowych bibliotek | dotrzymana |
| Dane tylko z `dane/pozycje.txt` | dotrzymana (`CatalogFile.Append`) |
| UTF-8 | dotrzymana (`new UTF8Encoding(false)`) |
| Nie zmieniaj `katalog.csproj`, `App.axaml(.cs)`, `Program.cs` | dotrzymana — w diffie brak tych plików |
| Metoda nie dłuższa niż 20 linii | dotrzymana — każda metoda poniżej 20 linii |

**Złamanych: 0 z 9.**
