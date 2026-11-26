# FrontR-Back

FrontR-Back is a Tic-Tac-Toe monorepo with a Next.js frontend and an
ASP.NET Core backend connected through SignalR.

The backend targets .NET 10 LTS.

## Documentation

Project requirements, architectural decisions, and acceptance criteria are
available in [docs/SDD.md](docs/SDD.md).

Additional documentation:

- [docs/PRD.md](docs/PRD.md) — product requirements;
- [docs/API.md](docs/API.md) — SignalR contract;
- [docs/TESTING.md](docs/TESTING.md) — testing guide;
- [docs/STATUS.md](docs/STATUS.md) — current migration status.

## Projects

- `r-next-website` — Next.js frontend;
- `ServerSide` — ASP.NET Core backend and tests.

## Local development

The frontend requires Node.js and a `.env` file created from
`r-next-website/.env.example`.

### Frontend

```powershell
cd r-next-website
npm ci
npm run dev
```

The frontend is available at `http://localhost:3000`.

### Backend

```powershell
dotnet run --project ServerSide/ServerSide/ServerSide.csproj
```

In Development, the frontend uses the local backend at
`http://localhost:5047`, so an HTTPS certificate is not required. Other
environments enforce HTTPS.

## Game modes

- `Player vs Player` — two players take turns locally;
- `Player vs AI` — the AI selects moves using the Minimax algorithm;
- the player can choose `X` or `O` in AI mode;
- the first player is randomized at the start of each game;
- the board is locked after a win or draw;
- Reset clears the board and invalidates previous AI responses.

## Testing

Frontend checks:

```powershell
cd r-next-website
npm run typecheck
npm run lint
npm run build
```

Backend tests:

```powershell
dotnet test ServerSide/ServerSide.sln
```

Before committing changes, also run:

```powershell
git diff --check
```
