# TechDesk

TechDesk is an ASP.NET Core MVC starter for an IT support and asset management system. The project targets .NET 10 and uses Razor Views and Bootstrap. It contains only the initial application structure; business workflows have not been implemented.

## Project structure

- `Controllers/` — MVC and future API request handling.
- `Models/` — domain and view data models.
- `Data/` — future persistence configuration and database access.
- `Services/` — future application services.
- `ViewModels/` — data shaped for Razor Views.
- `Views/` — Razor pages and shared layout.
- `wwwroot/` — static files, including the local Bootstrap assets.

## Run locally

Install the .NET 10 SDK, then run these commands from this directory:

```powershell
dotnet restore
dotnet run
```

Open the local URL printed by `dotnet run`. In Development, the generated OpenAPI document is available at `/openapi/v1.json`.
