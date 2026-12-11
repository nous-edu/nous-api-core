# nous-api-core

API principal de **Nous**: autenticación (emite el JWT), universidades, carreras, programas,
búsqueda, favoritos, solicitudes de información y moderación.

| | |
|---|---|
| **Stack** | C# · .NET 10 · ASP.NET Core Web API · EF Core + Npgsql · FluentValidation · xUnit · arquitectura hexagonal |
| **Despliegue** | Azure App Service · Azure Database for PostgreSQL (`.github/workflows/deploy.yml`) |
| **Equipo** | `dotnet` — @ChrisOnfroy (CS-1: arquitectura y auth), @KevinGo24 (CS-2: catálogo y búsqueda), @juanjo2409 (CS-3: universidades y portal) |
| **Puerto local** | 5080 (Docker) · Swagger en `/swagger` |
| **Contrato** | [02-arquitectura.md](https://github.com/rumbo-edu/nous-docs/blob/develop/02-arquitectura.md#nous-api-core) |

## Arquitectura hexagonal
```
src/Nous.Domain                   DOMINIO: entidades y reglas (sin dependencias)
src/Nous.Application              CASOS DE USO + PUERTOS (Ports/Out)
src/Nous.Adapters.WebApi          ENTRADA: controladores REST + Program.cs (composición)
src/Nous.Adapters.Persistence     SALIDA: EF Core + PostgreSQL (esquema core) + migraciones
src/Nous.Adapters.External        SALIDA: JWT, hashing, cliente de nous-notifications
tests/                             Domain, Application (fakes), Adapters (Testcontainers), Architecture
```
Guía completa con ejemplo: [03-arquitectura-hexagonal.md](https://github.com/rumbo-edu/nous-docs/blob/develop/03-arquitectura-hexagonal.md)

## Correr en local
```bash
# 1. Base de datos (desde nous-infra)
docker compose up -d postgres
# 2. API
cp .env.example .env
dotnet run --project src/Nous.Adapters.WebApi
```

## Comandos útiles
```bash
dotnet build
dotnet test
dotnet format
dotnet ef migrations add NombreMigracion -p src/Nous.Adapters.Persistence -s src/Nous.Adapters.WebApi
```

Antes de contribuir lee [CONTRIBUTING.md](CONTRIBUTING.md).
