# Bowling League — Full-Stack Example (Vite + React + .NET)

This project is a small full-stack web app: a **React frontend** (Vite) that displays bowler data from an **ASP.NET Core API**, which reads from a **SQLite database**. The code includes comments aimed at students learning how these three layers connect and how to configure them.

## How the three layers connect

```
┌─────────────────┐     HTTP GET /Bowlers      ┌─────────────────────┐     SQL query      ┌──────────────┐
│  React (Vite)   │  ───────────────────────► │  ASP.NET Core API   │  ─────────────────► │  SQLite DB   │
│  Frontend       │  ◄───────────────────────  │  (BowlersController) │  ◄─────────────────  │  (bowling_   │
│  (port 5173)    │     JSON array of bowlers   │  (port 5023)         │     Bowlers + Teams  │   league)    │
└─────────────────┘                            └─────────────────────┘                     └──────────────┘
```

1. **Frontend → Backend:** The React app calls `fetchBowlers()` in `Frontend/src/api/bowlers.ts`, which sends `GET {baseUrl}/Bowlers`. The base URL is set via `VITE_API_URL` (see `Frontend/.env.example`) or defaults to `http://localhost:5023` in development.
2. **Backend → Database:** The API uses Entity Framework Core and `BowlingDbContext` to query the database. The connection string is in `Backend/mission_10_backend/appsettings.json` under `ConnectionStrings:BowlingConnection`.
3. **Backend → Frontend:** The API returns JSON (camelCase). The frontend maps that in `api/bowlers.ts` to the `Bowler` type and passes the list to `BowlerTable` via `App.tsx`.

## What to configure and where

| What you want to change | Where to look |
|-------------------------|----------------|
| **Frontend: API base URL** (different backend host/port) | `Frontend/.env` or `Frontend/.env.production` — set `VITE_API_URL`. See `Frontend/.env.example` and comments in `Frontend/src/api/bowlers.ts`. |
| **Backend: Database connection** (path to SQLite or different DB) | `Backend/mission_10_backend/appsettings.json` → `ConnectionStrings:BowlingConnection`. See `Backend/mission_10_backend/CONFIGURATION.md`. |
| **Backend: Allowed frontend origins** (for production CORS) | `Backend/mission_10_backend/appsettings.Production.json` → `Cors:Origins`. See `Backend/mission_10_backend/CONFIGURATION.md` and `Program.cs` comments. |
| **Backend: Port in development** | `Backend/mission_10_backend/Properties/launchSettings.json` → `applicationUrl`. If you change it, set `VITE_API_URL` in the frontend to match. |

## Key files to read (in order)

1. **Frontend:** `Frontend/src/api/bowlers.ts` — how the frontend decides the API URL and calls the backend.
2. **Frontend:** `Frontend/src/App.tsx` — how the app fetches on load and passes data to the table.
3. **Backend:** `Backend/mission_10_backend/Program.cs` — how CORS, controllers, and the database are configured.
4. **Backend:** `Backend/mission_10_backend/Controllers/BowlersController.cs` — the GET /Bowlers endpoint and its database query.
5. **Backend:** `Backend/mission_10_backend/Data/BowlingDbContext.cs` — how the API talks to the database.
6. **Backend:** `Backend/mission_10_backend/CONFIGURATION.md` — detailed explanation of connection strings and CORS.

## Running the app

1. **Database:** Ensure `bowling_league.sqlite` is in `Backend/mission_10_backend` (or update the connection string).
2. **Backend:** From `Backend/mission_10_backend` run `dotnet run` (API at http://localhost:5023 by default).
3. **Frontend:** From `Frontend` run `npm install` then `npm run dev` (app at http://localhost:5173). Open that URL; the table will load bowlers from the API.
