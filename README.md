# rumbo-api-core

API principal de **Rumbo**: autenticación (emite el JWT), universidades, carreras, programas,
búsqueda, favoritos, solicitudes de información y moderación.

| | |
|---|---|
| **Stack** | C# · .NET 10 · ASP.NET Core Web API · EF Core + Npgsql · FluentValidation · xUnit · arquitectura hexagonal |
| **Despliegue** | Azure App Service · Azure Database for PostgreSQL (`.github/workflows/deploy.yml`) |
| **Equipo** | `dotnet` — CS-1 (auth, arquitectura), CS-2 (catálogo y búsqueda), CS-3 (universidades y portal) |
| **Puerto local** | 5080 (Docker) · Swagger en `/swagger` |
| **Contrato** | [02-arquitectura.md](https://github.com/rumbo-edu/rumbo-docs/blob/develop/02-arquitectura.md#rumbo-api-core) |

## Arquitectura hexagonal
```
src/Rumbo.Domain                   DOMINIO: entidades y reglas (sin dependencias)
src/Rumbo.Application              CASOS DE USO + PUERTOS (Ports/Out)
src/Rumbo.Adapters.WebApi          ENTRADA: controladores REST + Program.cs (composición)
src/Rumbo.Adapters.Persistence     SALIDA: EF Core + PostgreSQL (esquema core) + migraciones
src/Rumbo.Adapters.External        SALIDA: JWT, hashing, cliente de rumbo-notifications
tests/                             Domain, Application (fakes), Adapters (Testcontainers), Architecture
```
Guía completa con ejemplo: [03-arquitectura-hexagonal.md](https://github.com/rumbo-edu/rumbo-docs/blob/develop/03-arquitectura-hexagonal.md)

## Correr en local
```bash
# 1. Base de datos (desde rumbo-infra)
docker compose up -d postgres
# 2. API
cp .env.example .env
dotnet run --project src/Rumbo.Adapters.WebApi
```

## Comandos útiles
```bash
dotnet build
dotnet test
dotnet format
dotnet ef migrations add NombreMigracion -p src/Rumbo.Adapters.Persistence -s src/Rumbo.Adapters.WebApi
```

Antes de contribuir lee [CONTRIBUTING.md](CONTRIBUTING.md).
