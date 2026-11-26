# Strategia testów

## Backend

Testy jednostkowe obejmują:

- planszę pustą, pełną i częściową;
- zwycięstwa w wierszach, kolumnach i przekątnych;
- remis;
- wybór ruchu Minimax;
- zły rozmiar planszy i nieznane symbole;
- nielegalną kolejność ruchów;
- sprzeczne zwycięstwa;
- ruch po zakończeniu gry.

## Frontend

Testy komponentów obejmują:

- wybór symbolu i losowanie pierwszego gracza;
- blokadę planszy podczas ruchu AI;
- blokadę po zwycięstwie i remisie;
- reset oraz unieważnienie starej odpowiedzi;
- komunikat utraty połączenia;
- komunikat błędu żądania.

## Kryterium ukończenia

Zmiana jest gotowa, gdy testy jednostkowe i integracyjne przechodzą,
`npm run build` przechodzi, a ręczny scenariusz gry obejmuje oba symbole,
oba warianty pierwszego ruchu, zwycięstwo, remis i reset w trakcie żądania.
