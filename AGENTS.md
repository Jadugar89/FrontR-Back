# Instrukcje dla agentów i osób pracujących z repozytorium

## Cel aplikacji

To jest monorepo gry Tic-Tac-Toe. Frontend działa w Next.js i TypeScript,
a backend w ASP.NET Core udostępnia bezstanową komunikację przez SignalR.

## Zasady funkcjonalne

- Gracz wybiera `X` albo `O`.
- AI używa Minimax i nie może wykonywać losowych ruchów.
- Pierwszy gracz jest losowany na początku każdej nowej gry.
- Po zwycięstwie lub remisie gra jest zablokowana.
- Reset zeruje planszę i unieważnia wszystkie wcześniejsze odpowiedzi.
- Podczas oczekiwania na AI nie wolno wysyłać ruchu.

## Zasady techniczne

- Nie przenoś logiki gry do komponentów Reacta; trzymaj ją w `src/lib` albo
  po stronie backendu.
- Każdy payload z frontendu waliduj po stronie backendu.
- Nie używaj broadcastu do wszystkich klientów dla odpowiedzi dotyczącej
  pojedynczej gry.
- Zmiany funkcjonalne muszą mieć testy lub aktualizację kryteriów akceptacji.
- Nie dodawaj sekretów do repozytorium. Używaj `.env.example`.
- Zachowuj kompatybilność z istniejącym kontraktem tylko wtedy, gdy jest to
  opisane w `docs/API.md`.

## Weryfikacja

```powershell
cd r-next-website
npm ci
npm run typecheck
npm run lint
npm run build

cd ../
dotnet test ServerSide/ServerSide.sln
```

Przed zakończeniem pracy sprawdź także `git diff --check`.

## Dokumentacja

- wymagania: `docs/PRD.md`;
- architektura i kryteria: `docs/SDD.md`;
- kontrakt SignalR: `docs/API.md`;
- testy: `docs/TESTING.md`;
- bieżący stan: `docs/STATUS.md`.
