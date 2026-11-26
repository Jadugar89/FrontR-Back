# FrontR-Back — Software Design Description

## 1. Cel projektu

FrontR-Back jest aplikacją edukacyjną full-stack, która pokazuje integrację
Next.js, ASP.NET Core i SignalR na przykładzie gry Tic-Tac-Toe przeciwko AI.
Migracja istniejącego frontendu React do Next.js ma zachować obecną funkcję,
ale doprowadzić repozytorium do stanu powtarzalnego, testowalnego i gotowego
do wdrożenia.

## 2. Zakres

### W zakresie

- strona główna, informacyjna i gier;
- gra Tic-Tac-Toe dla dwóch graczy lokalnie lub przeciwko AI;
- komunikacja z backendem przez SignalR;
- wykrywanie zwycięstwa, remisu i reset gry;
- istniejący czat SignalR jako osobny moduł;
- walidacja danych wejściowych po stronie backendu;
- testy logiki gry i testy integracyjne wybranych ścieżek;
- CI dla frontendu i backendu;
- dokumentacja uruchomienia lokalnego i wdrożenia.

## 2.1. Reguły gry

- Gracz wybiera swój symbol: `X` albo `O`.
- Drugi symbol otrzymuje AI.
- Rozpoczęcie gry losuje, kto wykonuje pierwszy ruch.
- AI wybiera ruch wyłącznie algorytmem Minimax.
- Po zwycięstwie albo remisie plansza zostaje zablokowana.
- Reset tworzy nową pustą planszę i nową kolejność rozpoczęcia.
- Podczas oczekiwania na odpowiedź AI ruchy gracza są zablokowane.
- Tryb dwóch graczy nie wymaga połączenia z backendem i nie uruchamia Minimax.

### Poza zakresem pierwszej wersji

- logowanie użytkowników;
- trwałe przechowywanie historii gier;
- ranking i matchmaking;
- wieloosobowa gra wymagająca autoryzacji.

## 3. Decyzje architektoniczne

- Frontend używa Next.js App Router i TypeScript.
- Komponenty interaktywne mają jawne `use client`.
- Logika planszy nie zależy od Reacta i jest testowalna jednostkowo.
- SignalR jest konfigurowany w jednym module klienckim.
- Backend nie ufa planszy przesłanej przez klienta: sprawdza długość,
  dozwolone symbole i spójność stanu.
- Nazwy publicznych metod i modeli stosują konwencje języka, w którym są
  napisane.
- Konfiguracja środowiskowa jest dostarczana przez zmienne środowiskowe;
  do repozytorium trafia wyłącznie bezpieczny przykład konfiguracji.
- Backend jest bezstanowy: każde żądanie zawiera kompletną planszę oraz
  kontekst wymagany do obliczenia odpowiedzi.
- Odpowiedzi backendu zawierają `gameId` i `revision`, aby frontend mógł
  odrzucić odpowiedź po resecie gry albo po nowszym żądaniu.

## 4. Kryteria akceptacji

1. `npm ci` oraz `npm run build` przechodzą w katalogu frontendu.
2. `dotnet test ServerSide/ServerSide.sln` przechodzi bez ręcznej konfiguracji.
3. Strona gry działa bez błędów renderowania po stronie serwera.
4. Ruch AI, zwycięstwo, remis i reset są obsłużone przez testy.
5. Niepoprawna plansza nie powoduje niekontrolowanego wyjątku na hubie.
6. Pipeline uruchamia się przy zmianach w właściwym katalogu projektu.
7. README opisuje instalację, zmienne środowiskowe, testy i uruchomienie.
8. Gracz może wybrać tryb dwóch graczy albo AI; w trybie AI wybiera `X` lub `O`,
    a pierwszy ruch jest losowany.
9. Po końcu gry wszystkie pola oraz akcja ruchu są zablokowane.
10. Niepoprawna kolejność ruchów, sprzeczne zwycięstwa i niezgodny stan są
    odrzucane przez backend.
11. W trakcie obliczania AI nie można wysłać kolejnego ruchu gracza.
12. Utrata połączenia i błąd żądania są widoczne w interfejsie.
13. Odpowiedź odnosząca się do planszy sprzed resetu nie zmienia nowej gry.

## 5. Plan implementacji

1. Uporządkowanie repozytorium i konfiguracji.
2. Migracja komponentów layoutu.
3. Migracja Tic-Tac-Toe do TypeScript.
4. Bezpieczne podłączenie SignalR.
5. Walidacja backendu i refaktoryzacja Minimax.
6. Testy.
7. Pipeline i deploy.
8. Dokumentacja i finalny code review.

Każdy etap kończy się działającym buildem oraz weryfikacją odpowiednich
kryteriów akceptacji. Zmiany funkcjonalne będą poprzedzone testem lub
przypadkiem akceptacyjnym, którego dotyczą.
