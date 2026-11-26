# Status migracji

## Ukończone

- SDD i kryteria akceptacji;
- migracja layoutu do TypeScript;
- typowana plansza i komponenty UI;
- podstawowe połączenie SignalR;
- walidacja rozmiaru i symboli planszy;
- 18 testów backendu;
- frontendowy typecheck, lint i build;
- podstawowa konfiguracja pipeline'ów;
- migracja backendu z .NET 6 do .NET 10 LTS;
- aktualizacja Swashbuckle do 11.0.1;
- wybór trybu dwóch graczy lub gracz kontra AI;
- obsługa AI grającego zarówno `X`, jak i `O`;

## Następne zadania

- pełna walidacja legalności historii ruchów;
- wersjonowanie żądań i ignorowanie odpowiedzi sprzed resetu;
- stabilne stany `aiTurn`, `disconnected` i `error`;
- testy komponentów frontendu;
- finalny deploy i test end-to-end.
