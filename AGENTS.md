# AGENTS.md · nous-api-core

Instrucciones para asistentes de IA (Claude Code, GitHub Copilot, Cursor, Codex) que trabajen en este repo.
Las personas también deberían leerlo: resume las reglas que más se rompen.

**Proyecto:** Nous, plataforma de orientación vocacional (estudiante busca carrera → ve universidades y programas).
**Este repo:** C# .NET 10 · ASP.NET Core · EF Core + Npgsql · xUnit · NetArchTest.

## Reglas para todo el proyecto

1. **Lee antes de cambiar código:** [03-arquitectura-hexagonal.md](https://github.com/nous-edu/nous-docs/blob/develop/03-arquitectura-hexagonal.md), [04-equipo-y-responsabilidades.md](https://github.com/nous-edu/nous-docs/blob/develop/04-equipo-y-responsabilidades.md) y [07-convenciones-de-codigo.md](https://github.com/nous-edu/nous-docs/blob/develop/07-convenciones-de-codigo.md).
2. **Solo toca las carpetas del issue en el que trabajas.** Cada carpeta tiene un dueño (ver `.github/CODEOWNERS`). Si hace falta cambiar algo de otro, dilo en vez de hacerlo.
3. **Contratos de API:** respeta los ejemplos de [api/contratos](https://github.com/nous-edu/nous-docs/blob/develop/api/contratos/README.md) (nombres en `camelCase`, fechas ISO UTC, dinero como entero en COP, errores `ProblemDetails`, JWT HS256 con claim `role`). No cambies un contrato sin que el humano lo confirme.
4. **Nunca escribas secretos** (contraseñas, `JWT_SECRET`, API keys, cadenas de conexión reales) en código, pruebas, commits ni documentación. Usa variables de entorno y actualiza `.env.example` con valores falsos.
5. **No edites migraciones ya mergeadas.** Para cambiar la base de datos crea una migración nueva.
6. **Pruebas:** todo caso de uso nuevo lleva su prueba. Antes de terminar, corre los mismos comandos que el CI (abajo) y asegúrate de que pasan.
7. **Git:** rama `feature/<n>-descripcion` desde `develop`; commits con Conventional Commits en español (`feat(catalogo): filtrar programas por ciudad`); PR a `develop` con `Closes #<n>`. No hagas push a `main` ni a `develop`, ni merge de PRs.
8. **No agregues dependencias** sin que el humano lo pida (una dependencia nueva por PR).
9. **No inventes:** si un endpoint, campo o regla no está en la documentación o en el issue, pregunta.
10. Escribe en **español** los mensajes de commit, comentarios y textos de la interfaz.

## Arquitectura de este repo

```
src/Nous.Domain                 Entidades y reglas. SIN paquetes NuGet externos, sin EF Core, sin ASP.NET.
src/Nous.Application            Casos de uso y puertos (Ports/Out). Solo depende de Domain.
src/Nous.Adapters.WebApi        Controladores, middlewares, Program.cs y Modules/<Módulo>/<Módulo>Module.cs
src/Nous.Adapters.Persistence   NousDbContext, Configurations/<Módulo>/, Repositories/, Migrations/
src/Nous.Adapters.External      JWT, BCrypt, cliente HTTP de nous-notifications
tests/                          Domain, Application (puertos falsos), Adapters (Testcontainers), ArchitectureTests
```

- **Regla de dependencias:** Adaptadores → Aplicación → Dominio. `tests/Nous.ArchitectureTests` la verifica en el CI.
- **Módulos verticales:** Auth/Users/Common (CS-1), Catalog (CS-2), Universities/Engagement/Admin (CS-3). Cada uno se registra en su `Modules/<Módulo>/<Módulo>Module.cs`; **`Program.cs` solo tiene una línea por módulo** y no se edita para registrar servicios.
- La entidad de programa se llama `AcademicProgram` (no `Program`, choca con `Program.cs`).
- Tablas en el esquema `core`, configuradas con `IEntityTypeConfiguration` en `Configurations/<Módulo>/`.
- Migraciones: `dotnet ef migrations add <Nombre> -p src/Nous.Adapters.Persistence -s src/Nous.Adapters.WebApi`. Solo una migración en revisión a la vez (el humano avisa al equipo).
- Errores de negocio: lanza `DomainException(code, message)`; el `ErrorHandlingMiddleware` la convierte en 400.
- Paquetes: usa versiones **10.x** (las 11.x son para .NET 11 y no compilan).

## Comandos (los mismos del CI)

```bash
dotnet restore
dotnet format --verify-no-changes
dotnet build -c Release
dotnet test -c Release
```
