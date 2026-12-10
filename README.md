# rumbo-api-core

API principal de **Rumbo**: autenticación (emite el JWT), universidades, carreras, programas,
búsqueda, favoritos, solicitudes de información y moderación.

| | |
|---|---|
| **Stack** | C# · .NET 10 · ASP.NET Core Web API · EF Core + Npgsql · FluentValidation · xUnit |
| **Equipo** | `dotnet` — CS-1 (auth, arquitectura), CS-2 (catálogo y búsqueda), CS-3 (universidades y portal) |
| **Puerto local** | 5080 (Docker) · Swagger en `/swagger` |
| **Contrato** | [02-arquitectura.md](https://github.com/rumbo-edu/rumbo-docs/blob/develop/02-arquitectura.md#rumbo-api-core) |

## Estructura esperada
```
src/Rumbo.Api             controllers, middlewares, Program.cs
src/Rumbo.Application     casos de uso, DTOs, validadores
src/Rumbo.Domain          entidades y reglas
src/Rumbo.Infrastructure  EF Core, repositorios, cliente de notifications
tests/Rumbo.UnitTests
tests/Rumbo.IntegrationTests
```

## Correr en local
```bash
# 1. Base de datos (desde rumbo-infra)
docker compose up -d postgres
# 2. API
cp .env.example .env
dotnet run --project src/Rumbo.Api
```

## Comandos útiles
```bash
dotnet build
dotnet test
dotnet format
dotnet ef migrations add NombreMigracion -p src/Rumbo.Infrastructure -s src/Rumbo.Api
```

Antes de contribuir lee [CONTRIBUTING.md](CONTRIBUTING.md).
