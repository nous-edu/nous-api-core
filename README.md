# nous-api-core
 
API principal de **Nous**: autenticación (emite el JWT), universidades, carreras, programas,
búsqueda, favoritos, solicitudes de información y moderación.
 
| | |
|---|---|
| **Stack** | C# · .NET 10 · ASP.NET Core Web API · EF Core + Npgsql · FluentValidation · xUnit · arquitectura hexagonal |
| **Despliegue** | Azure App Service · Azure Database for PostgreSQL (`.github/workflows/deploy.yml`) |
| **Equipo** | `dotnet` — @ChrisOnfroy (CS-1: arquitectura y auth), @KevinGo24 (CS-2: catálogo y búsqueda), @juanjo2409 (CS-3: universidades y portal) |
| **Puerto local** | 5076 (`dotnet run`) · 5080 (Docker, cuando exista el `Dockerfile`) |
| **Contrato** | [02-arquitectura.md](https://github.com/nous-edu/nous-docs/blob/develop/02-arquitectura.md#nous-api-core) |
 
## Estado actual
Está lista la base hexagonal ([#3](https://github.com/nous-edu/nous-api-core/issues/3)): EF Core con el esquema `core`, registro por módulos, manejo de errores, Swagger, `/health` y pruebas de arquitectura. Todavía no hay endpoints de negocio, autenticación ni migraciones.
 
## Arquitectura hexagonal
```
src/Nous.Domain                   DOMINIO: entidades y reglas (sin dependencias)
src/Nous.Application              CASOS DE USO + PUERTOS (Ports/Out)
src/Nous.Adapters.WebApi          ENTRADA: controladores REST + Program.cs (composición)
src/Nous.Adapters.Persistence     SALIDA: EF Core + PostgreSQL (esquema core) + migraciones
src/Nous.Adapters.External        SALIDA: JWT, hashing, cliente de nous-notifications
tests/                            Domain, Application (fakes), Adapters (Testcontainers), Architecture
```
**Regla de dependencias:** Adaptadores → Aplicación → Dominio, nunca al revés. La verifica `tests/Nous.ArchitectureTests`.
 
Guía completa con ejemplo: [03-arquitectura-hexagonal.md](https://github.com/nous-edu/nous-docs/blob/develop/03-arquitectura-hexagonal.md)
 
### Módulos
Cada módulo registra sus servicios en su propio archivo; `Program.cs` solo tiene una línea por módulo.
 
| Módulo | Archivo | Dueño |
|---|---|---|
| Auth | `Modules/Auth/AuthModule.cs` | @ChrisOnfroy |
| Catalog | `Modules/Catalog/CatalogModule.cs` | @KevinGo24 |
| Universities | `Modules/Universities/UniversitiesModule.cs` | @juanjo2409 |
 
## Correr en local
Requisitos: .NET SDK 10 y Docker. Para crear migraciones, además `dotnet tool install -g dotnet-ef`.
 
```bash
# 1. Base de datos (desde nous-infra)
cp .env.example .env              # solo la primera vez
docker compose up -d postgres
# 2. API (desde nous-api-core)
dotnet run --project src/Nous.Adapters.WebApi
```
 
- API: http://localhost:5076
- Swagger: http://localhost:5076/swagger (desactivado en producción)
- Salud: http://localhost:5076/health (responde `Healthy` si hay conexión a la base)
 
Al iniciar, la API aplica las migraciones pendientes.
 
### Configuración
En local se usa `src/Nous.Adapters.WebApi/appsettings.Development.json`. `dotnet run` **no** carga el archivo `.env`; `.env.example` lista las variables de entorno disponibles, que tienen prioridad sobre `appsettings`.
 
La cadena de conexión de desarrollo usa el puerto **5433**, el mismo en el que `nous-infra` publica PostgreSQL, para no chocar con un PostgreSQL instalado en el equipo. Si ya tenías `nous-infra/.env` con `POSTGRES_PORT=5432`, cámbialo a `5433` y vuelve a ejecutar `docker compose up -d postgres`.
 
## Comandos útiles
Los mismos que corre el CI:
```bash
dotnet restore
dotnet format --verify-no-changes   # para corregir: dotnet format
dotnet build -c Release
dotnet test -c Release
```
Migraciones:
```bash
dotnet ef migrations add NombreMigracion -p src/Nous.Adapters.Persistence -s src/Nous.Adapters.WebApi
```
 
Antes de contribuir lee [CONTRIBUTING.md](CONTRIBUTING.md).
 
