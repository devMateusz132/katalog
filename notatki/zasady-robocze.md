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
