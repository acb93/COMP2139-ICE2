# COMP2139

Project and task management app for COMP2139 ICE2 (Labs 1–9). It uses ASP.NET Core MVC, Entity Framework Core, and PostgreSQL.

## Run locally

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

## Request logs

Open the Project page to confirm that the application can reach PostgreSQL. Serilog records local requests in `Logs/log-YYYYMMDD.txt` with the HTTP method, request path, status and elapsed time.
