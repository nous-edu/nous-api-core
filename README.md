# nous-api-core
 
API principal de **Nous**: autenticación (emite el JWT), universidades, carreras, programas,
búsqueda, favoritos, solicitudes de información y moderación.
 
| | |
|---|---|
| **Stack** | C# · .NET 10 · ASP.NET Core Web API · EF Core + Npgsql · FluentValidation · xUnit · arquitectura hexagonal |
| **Despliegue** | Azure App Service · Azure Database for PostgreSQL (`.github/workflows/deploy.yml`) |
| **Equipo** | `dotnet` — @ChrisOnfroy (CS-1: arquitectura y auth), @KevinGo24 (CS-2: catálogo y búsqueda), @juanjo2409 (CS-3: universidades y portal) |
| **Puerto local** | 5076 (`dotnet run`) · 5080 (Docker Compose) |
| **Contrato** | [02-arquitectura.md](https://github.com/nous-edu/nous-docs/blob/develop/02-arquitectura.md#nous-api-core) |
 
## Estado actual
Está lista la base hexagonal ([#3](https://github.com/nous-edu/nous-api-core/issues/3)): EF Core con el esquema `core`, registro por módulos, manejo de errores, Swagger, `/health` y pruebas de arquitectura. Auth permite registrar estudiantes, iniciar sesión y consultar el usuario autenticado; también cuenta con la migración de ASP.NET Core Identity. Los endpoints de negocio se agregan en sus respectivos módulos.
 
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

## Autenticación

La API expone estos endpoints:

| Método | Ruta | Descripción |
|---|---|---|
| `POST` | `/api/auth/register` | Registra un estudiante y devuelve un JWT. |
| `POST` | `/api/auth/login` | Inicia sesión y devuelve un JWT. |
| `GET` | `/api/auth/me` | Devuelve el usuario asociado al JWT. Requiere autenticación. |

El registro recibe `email`, `password` y `fullName`; `city` es opcional. Para iniciar sesión se envían `email` y `password`. ASP.NET Core Identity almacena las contraseñas con hash. El registro público asigna el rol `Student`; los roles disponibles son `Student`, `University` y `Admin`.

Los tokens se firman con **HS256** usando `JWT_SECRET` y tienen una duración de ocho horas. El payload incluye:

| Claim | Contenido |
|---|---|
| `sub` | ID del usuario (GUID). |
| `role` | Rol del usuario (`Student`, `University` o `Admin`). |
| `email` | Correo electrónico del usuario. |
| `iss` | Emisor; por defecto, `nous-api-core`. |
| `iat` / `exp` | Instante de emisión y expiración, en segundos Unix. |

Para consultar `/api/auth/me`, los clientes web, Java y Node envían el token en el encabezado estándar `Authorization: Bearer <token>`:

```javascript
// Web (navegador)
const response = await fetch("/api/auth/me", {
  headers: { Authorization: `Bearer ${token}` }
});
```

```java
// Java
HttpRequest request = HttpRequest.newBuilder(URI.create(apiUrl + "/api/auth/me"))
    .header("Authorization", "Bearer " + token)
    .GET()
    .build();
```

```javascript
// Node.js
const response = await fetch(`${apiUrl}/api/auth/me`, {
  headers: { Authorization: `Bearer ${token}` }
});
```

`JWT_SECRET` es un secreto compartido entre los servicios que emiten y validan tokens: no debe incluirse en aplicaciones web, Java o Node que se ejecuten del lado del cliente.

## Correr con Docker
El `Dockerfile` usa una compilación multi-stage: compila con `mcr.microsoft.com/dotnet/sdk:10.0` y ejecuta la API con `mcr.microsoft.com/dotnet/aspnet:10.0`. La aplicación escucha en el puerto **8080 dentro del contenedor**. El archivo `.dockerignore` excluye del contexto archivos locales, artefactos de compilación, pruebas y configuración de desarrollo que no se necesita en la imagen.

Para construir la imagen manualmente, ejecuta desde la raíz de `nous-api-core`:

```bash
docker build -t nous-api-core .
```

### Integración con `nous-infra`
Clona `nous-api-core` y `nous-infra` en carpetas hermanas, como indica el Compose de infraestructura. Desde `nous-infra`, prepara el archivo de entorno y levanta la API:

```bash
cp .env.example .env              # solo la primera vez; configura los valores locales
docker compose --profile all up api-core
```

Compose construye la imagen desde `../nous-api-core`, inicia PostgreSQL como dependencia y conecta la API a la base de datos usando el nombre de servicio `postgres`. El puerto se publica como **5080:8080**: accede a la API en <http://localhost:5080>, Swagger en <http://localhost:5080/swagger> y salud en <http://localhost:5080/health>. El servicio `api-core` se ejecuta dentro del perfil `all`; el comando anterior selecciona la API y sus dependencias.

El comando queda conectado a los logs. Para detenerlo, presiona `Ctrl+C` en esa terminal. Si lo levantaste en segundo plano o cerraste la terminal, detenlo desde `nous-infra` con:

```bash
docker compose --profile all stop api-core postgres
```

Esto detiene los contenedores y conserva los datos del volumen de PostgreSQL.
 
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
 
