# Kontrakt API gry

Hub SignalR: `${NEXT_PUBLIC_API_URL}/hubs/TicTacToe`

## `GetNextMove`

Żądanie:

```json
{
  "gameId": "5d5a1db8-2c62-4a57-9b3e-8d1f17d847aa",
  "revision": 2,
  "board": ["X", "", "O", "", "X", "", "", "", ""],
  "playerSymbol": "X",
  "aiSymbol": "O",
  "startingPlayer": "X"
}
```

Odpowiedź zawiera `gameId`, `revision` oraz indeks pola `0..8`, albo `-1`,
jeśli gra jest zakończona lub nie ma legalnego ruchu.

## `GetGameStatus`

Żądanie ma taki sam format jak `GetNextMove`.

Odpowiedź:

```json
{
  "gameId": "5d5a1db8-2c62-4a57-9b3e-8d1f17d847aa",
  "revision": 2,
  "winner": "X",
  "isFinished": true
}
```

`winner` może przyjmować `X`, `O` albo `null`.

## Walidacja backendu

Backend odrzuca planszę, gdy:

- nie ma dokładnie 9 pól;
- zawiera symbol inny niż `X`, `O` lub pusty string;
- liczba ruchów nie odpowiada kolejności tur;
- gracz wykonał ruch po zakończeniu gry;
- występują jednocześnie zwycięstwa obu stron;
- zwycięstwo nie wynika z legalnej sekwencji ruchów;
- plansza jest niespójna z wybranym symbolem i turą.

Błąd żądania nie może zmienić stanu klienta ani stanu innej gry.

Tryb `twoPlayers` jest obsługiwany lokalnie przez frontend i nie wywołuje AI.
Tryb `ai` używa pól `playerSymbol` i `aiSymbol`; backend dobiera ruch AI
algorytmem Minimax dla wskazanego symbolu.

Frontend akceptuje odpowiedź tylko wtedy, gdy `gameId` odpowiada bieżącej
grze, a `revision` jest nadal aktualna. Reset generuje nowy `gameId`.
