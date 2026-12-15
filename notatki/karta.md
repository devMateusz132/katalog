# Karta — Budowa 3

Czas liczony z godzin commitów (2026-12-15). Całość robiona z agentem AI.

| Etap | Od–do | Minuty |
|---|---|---|
| Szablon → ekran 1 + `AGENTS.md` v1 | 13:13–13:17 | ok. 4 |
| Ekran 2 (świeża sesja) + przegląd + `AGENTS.md` v2 | 13:17–13:21 | ok. 4 |
| Ekran 3 (świeża sesja) + przegląd | 13:21–13:23 | ok. 3 |
| Własną ręką: zdarzenie — przycisk „Policz” | 13:23–13:24 | ok. 1 (napisał agent) |
| README | 13:24–13:25 | ok. 1 |

Do tego czas przed pierwszym commitem: analiza lekcji, założenie repozytorium, sprawdzenie dokumentacji edytora.

**Co było najtrudniejsze:** uczciwy test „świeżej rozmowy”. Subagenci uruchomieni z głównej sesji
w ogóle nie dostawali reguł (sprawdzone dwa razy), a pierwsza nowa sesja wystartowała w folderze
nadrzędnym, więc reguł nie dostała automatycznie i przeczytała `AGENTS.md` sama. Dopiero sesja
uruchomiona bezpośrednio w folderze projektu dostała reguły od pierwszej wiadomości — dokładnie tak,
jak opisuje dokumentacja (plik reguł ładuje się z folderu roboczego i folderów nad nim).

Trzy budowy, trzy konstrukcje — ta budowa: **zdarzenie** (`Click="OnCountClick"` → metoda z `sender` i `e`).
