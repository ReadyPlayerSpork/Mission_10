# Backend configuration (appsettings.json)

This file explains the settings used by the .NET API and how they affect **communication between frontend, backend, and database**.

## ConnectionStrings:BowlingConnection

- **What it does:** Tells Entity Framework Core how to connect to the database. Used in `Program.cs` when we call `AddDbContext<BowlingDbContext>(options => options.UseSqlite(...))`.
- **Default (SQLite):** `"Data Source=bowling_league.sqlite"` — the path is relative to the application’s working directory (usually the project folder when you run `dotnet run`). Place the `bowling_league.sqlite` file there, or use an absolute path.
- **To customize:**
  - **Different SQLite path:** e.g. `"Data Source=C:\Data\bowling_league.sqlite"`.
  - **SQL Server:** e.g. `"Server=.;Database=BowlingLeague;Trusted_Connection=True;"` (and add `UseSqlServer` in Program.cs instead of UseSqlite).
- **Production:** Override in `appsettings.Production.json` or with environment variable `ConnectionStrings__BowlingConnection`.

## Cors:Origins (optional)

- **What it does:** When set, the API sends CORS headers that allow **only** these origins to call the API from the browser. If not set, the API uses the "AllowAll" policy (any origin) — fine for local development, not for production.
- **Format:** A single string; multiple origins are separated by semicolons, e.g. `"https://myapp.com;https://www.myapp.com"`.
- **To customize:** In `appsettings.Production.json` add:
  ```json
  "Cors": {
    "Origins": "https://your-frontend-domain.com"
  }
  ```
  Or set environment variable `Cors__Origins=https://your-frontend-domain.com`.

## Flow summary

1. **Database → Backend:** `BowlingDbContext` uses `ConnectionStrings:BowlingConnection` to connect to SQLite (or another provider).
2. **Backend → Frontend:** Controllers (e.g. `BowlersController`) read from the DbContext and return JSON. CORS is applied so the browser allows the frontend (different origin) to read that response.
3. **Frontend → Backend:** The React app calls `GET {baseUrl}/Bowlers`. The base URL is set by the frontend (see Frontend `.env.example` and `api/bowlers.ts`).
