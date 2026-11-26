# PRD — Tic-Tac-Toe

## Cel

Umożliwić rozegranie kompletnej, przewidywalnej gry Tic-Tac-Toe w dwóch
trybach: dwóch graczy lokalnie albo gracz przeciwko AI.

## Przebieg użytkownika

1. Użytkownik wybiera tryb gry.
2. W trybie AI użytkownik wybiera symbol `X` albo `O`, a system przydziela AI drugi symbol.
3. System losuje, kto rozpoczyna.
4. Gracz wykonuje ruch, jeśli gra nie jest zakończona i nie trwa ruch AI.
5. Backend waliduje planszę i zwraca wynik albo najlepszy ruch AI.
6. Po zwycięstwie lub remisie system blokuje planszę.
7. Reset rozpoczyna nową grę na pustej planszy.

## Stany interfejsu

- `setup` — wybór symbolu i rozpoczęcie gry;
- `playerTurn` — gracz może wybrać puste pole;
- `aiTurn` — plansza jest zablokowana, widoczny jest stan oczekiwania;
- `finished` — zwycięstwo lub remis, ruchy są zablokowane;
- `disconnected` — brak połączenia z backendem;
- `error` — ostatnie żądanie zakończyło się błędem.
- W trybie `twoPlayers` obaj gracze wykonują ruchy lokalnie, naprzemiennie.

## Wymagania niefunkcjonalne

- Nie wolno wykonać ruchu na zajętym polu.
- Nie wolno wysłać kilku ruchów podczas jednego żądania AI.
- Odpowiedź starej gry nie może zmienić stanu gry po resecie.
- Komunikaty błędów muszą być zrozumiałe dla użytkownika.
- Algorytm AI musi być deterministyczny dla tego samego stanu wejściowego.
