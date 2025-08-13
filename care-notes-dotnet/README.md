Care Notes (.NET) - Local Dev

Prerequisites
- .NET 8 SDK
- Docker

Start SQL Server locally
```bash
docker compose -f ../docker-compose.mssql.yml up -d
```

Configure app
- The API reads `ConnectionStrings:Default` from `appsettings.Development.json`.
- Default user: SQL Server `sa`/`YourStrong!Passw0rd` on `localhost,14333`.

Run migrations (first run)
- After opening the solution in Visual Studio/VS Code, run EF Core migrations to create the schema. Example commands:
```bash
# from src/CareNotes.Api directory
# dotnet tool install --global dotnet-ef
# dotnet ef migrations add InitialCreate -p ../CareNotes.Infrastructure/CareNotes.Infrastructure.csproj -s CareNotes.Api.csproj
# dotnet ef database update -p ../CareNotes.Infrastructure/CareNotes.Infrastructure.csproj -s CareNotes.Api.csproj
```

Run API
```bash
# from src/CareNotes.Api
# dotnet run
# Swagger: https://localhost:5001/swagger (or shown port)
```

Run tests
```bash
# from care-notes-dotnet
# dotnet test
```
