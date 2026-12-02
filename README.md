# COMP2139

ASP.NET Core MVC project for COMP2139 Labs 1–9 and In-Class Exercise 2.

## What's included

- Home, About and Project pages from ICE1.
- Project and task CRUD, plus search by name or description.
- ProjectManagement area, display templates, partial views and the ProjectSummary view component.
- AJAX project comments, a custom HTTP 404 page and Serilog HTTP request logging.
- PostgreSQL with the original ICE1 migration and additive migrations for tasks and comments.

## Running the project

You'll need .NET 9 and PostgreSQL installed.

1. Open `COMP2139.sln` in Rider.
2. Use your existing PostgreSQL database, or create a database named `ProjectManagementDB` with a role allowed to modify its schema.
3. Open a terminal in this project folder and run:

   ```powershell
   dotnet restore
   dotnet tool restore
   dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=ProjectManagementDB;Username=postgres;Password=YOUR_PASSWORD"
   dotnet ef database update
   dotnet run --launch-profile http
   ```

4. Open `http://localhost:5091`.

`CHANGE_ME` in `appsettings.json` is a placeholder. Keep PostgreSQL credentials in .NET User Secrets or environment variables.

To prepare the demonstration on a fresh database, run the same app with sample data enabled after applying the migrations:

```powershell
dotnet run --launch-profile http -- --DemoData:Enabled=true
```

This adds one practice project, **Campus Open House**, with one task if that project is absent. Leave Bingo26 and Bingo27 for the recording.

## Verification and recording

Open Project once before recording to generate today's Serilog file under `Logs/`. The file contains the HTTP method, request path, status and elapsed time. The recording order and the relevant Rider files are in [the ICE2 rehearsal checklist](docs/ICE2_DEMO.md).
