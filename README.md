# FULL API DATABASE PROJECT
## ASP.NET Core Web API + SQL Server + .NET MAUI Blazor Hybrid

A complete C# training project based on an **invoice / fatture database**:

```text
.NET MAUI Blazor UI
        ↓ HTTP + JWT Bearer token
ASP.NET Core Web API
        ↓ Services + Repository Pattern + EF Core
SQL Server Database
```

The client never connects directly to SQL Server. The API protects the database and exposes controlled endpoints.

## Included projects

```text
FullApiDatabaseProject/
├── src/
│   ├── FullApiDatabaseProject.Shared/       DTOs, validation and shared models
│   ├── FullApiDatabaseProject.Api/          Web API, JWT auth, EF Core, repositories
│   └── FullApiDatabaseProject.MauiBlazor/   Windows MAUI Blazor client UI
├── database/
│   └── schema-reference.sql
├── build-api.ps1
├── build-maui-windows.ps1
├── run-api.ps1
├── docker-compose.yml
└── FullApiDatabaseProject.sln
```

## Database entity: Fattura

The project includes the invoice fields shown in the lesson screenshots:

- `Stato`
- `DataEmissione`
- `DataScadenza`
- `Servizio`
- `PrezzoUnitario`
- `Quantita`
- `NomeCliente`
- `Email`
- `Telefono`

The total is calculated as `PrezzoUnitario × Quantita`.

## Folders and architecture

### API

```text
FullApiDatabaseProject.Api/
├── Controllers/
│   ├── AuthController.cs
│   ├── FattureController.cs
│   └── HealthController.cs
├── Data/
│   ├── AppDbContext.cs
│   └── DbSeeder.cs
├── Entities/
│   ├── Fattura.cs
│   └── Utente.cs
├── Interfaces/
│   ├── IRepository.cs
│   ├── IFatturaRepository.cs
│   ├── IFatturaService.cs
│   ├── IAuthService.cs
│   └── IJwtTokenService.cs
├── Repositories/
│   ├── Repository.cs
│   └── FatturaRepository.cs
├── Services/
│   ├── FatturaService.cs
│   ├── AuthService.cs
│   └── JwtTokenService.cs
├── Configuration/
│   └── JwtOptions.cs
└── Program.cs
```

### MAUI Blazor client

```text
FullApiDatabaseProject.MauiBlazor/
├── Components/
│   ├── Layout/
│   └── Pages/
├── Services/
│   ├── ApiClient.cs
│   └── SessionState.cs
├── ViewModels/
│   ├── LoginViewModel.cs
│   └── FatturaFormViewModel.cs
├── wwwroot/
│   ├── css/app.css
│   └── index.html
├── Main.razor
├── MainPage.xaml
└── MauiProgram.cs
```

## Requirements

- Windows 10 or Windows 11
- .NET 8 SDK
- SQL Server Express, LocalDB, or the supplied Docker SQL Server
- For the MAUI client: Visual Studio with the **.NET Multi-platform App UI development** workload, or:

```powershell
dotnet workload install maui
```

## Option A: use SQL Server Express

The API is configured for your local Windows SQL Server Express by default:

```json
"SqlServer": "Server=.\\SQLEXPRESS;Database=FullApiDatabaseDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true"
```

Change `src\FullApiDatabaseProject.Api\appsettings.json` if your SQL Server instance is named `SQLEXPRESS01` or uses Docker.

## Option B: use Docker SQL Server

Edit the password in `docker-compose.yml` first, then:

```powershell
docker compose up -d
```

Use this connection string in `appsettings.json`:

```json
"SqlServer": "Server=localhost,1433;Database=FullApiDatabaseDb;User Id=sa;Password=ChangeThis_StrongPassword123!;TrustServerCertificate=True;MultipleActiveResultSets=true"
```

## Build and run the API

From PowerShell:

```powershell
cd "C:\Users\User\Downloads\FullApiDatabaseProject"
Set-ExecutionPolicy -Scope Process -ExecutionPolicy Bypass
.\build-api.ps1
.\run-api.ps1
```

Swagger opens at:

```text
http://localhost:5168/swagger
```

The database tables and demo data are created automatically the first time the API starts.

## Demo accounts

For local learning only, startup creates these accounts:

```text
Administrator:
  email: admin@fullapi.local
  password: Admin123!

Standard user:
  email: user@fullapi.local
  password: User123!
```

Change these immediately before using the project outside your own computer.

## JWT API testing in Swagger

1. Start the API.
2. Open Swagger.
3. Run `POST /api/auth/login` with:

```json
{
  "email": "admin@fullapi.local",
  "password": "Admin123!"
}
```

4. Copy the returned token.
5. Press **Authorize** in Swagger.
6. Paste:

```text
Bearer YOUR_TOKEN_HERE
```

7. Use the protected `api/fatture` endpoints.

## Routes

| Method | Route | Permission |
|---|---|---|
| POST | `/api/auth/register` | Public |
| POST | `/api/auth/login` | Public |
| GET | `/api/health` | Public |
| GET | `/api/fatture` | Logged in |
| GET | `/api/fatture/{id}` | Logged in |
| POST | `/api/fatture` | Administrator |
| PUT | `/api/fatture/{id}` | Administrator |
| DELETE | `/api/fatture/{id}` | Administrator |

## Build the MAUI Blazor Windows client

Keep the API running first. Open another PowerShell terminal:

```powershell
cd "C:\Users\User\Downloads\FullApiDatabaseProject"
Set-ExecutionPolicy -Scope Process -ExecutionPolicy Bypass
.\build-maui-windows.ps1
```

Start it from Visual Studio, or after building search for the `.exe`:

```powershell
Get-ChildItem .\src\FullApiDatabaseProject.MauiBlazor\bin -Recurse -Filter "*.exe"
```

The app uses this API address by default:

```text
http://localhost:5168/
```

## Important security note

This project demonstrates JWT creation for your course work and local testing. For a production application, do not store real production secrets in `appsettings.json`, do not keep demo passwords, use HTTPS, and use a production-ready identity/OIDC authentication design.
