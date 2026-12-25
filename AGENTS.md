# Agent instructions

- Target framework is .NET 10; use `Docman.slnx` for solution-wide commands.
- Never add, install, or upgrade any NuGet package or other library/dependency without consulting the user first; propose the package and wait for explicit approval before changing project files or running install commands.
- Run `dotnet restore` before the first build in a fresh checkout, then verify with `dotnet build Docman.slnx` and `dotnet test Docman.slnx`.
- The only test project is `tests/DocmanTests`; focus it with `dotnet test tests/DocmanTests --filter "FullyQualifiedName~DomainRulesTests"`.
- `Directory.Build.props` enables nullable, latest-recommended analysis, code-style checks, and treats warnings as errors (except the explicitly listed NU1902/NU1903 warnings).
- The API entrypoint is `src/DocmanApi/Program.cs`; feature endpoints are grouped under `src/DocmanApi/Features`, shared domain rules/entities under `Domain`, and persistence/file storage under `Infrastructure`.
- SQLite migrations live in `src/DocmanApi/Infrastructure/Migrations`; the app runs `Database.MigrateAsync()` and seeds default categories at startup, so schema changes require a new EF migration.
- Create/update migrations with `dotnet ef migrations add <Name> --project src/DocmanApi --startup-project src/DocmanApi --output-dir Infrastructure/Migrations`, and apply explicitly with `dotnet ef database update --project src/DocmanApi --startup-project src/DocmanApi`.
- Migration `.cs` files intentionally use UTF-8 BOM and CRLF per `.editorconfig`; other C# uses UTF-8/LF.
- `dotnet run --project src/DocmanApi` creates `docman.db` and `Storage/Documents` relative to the process working directory; uploads are filesystem files while SQLite stores metadata.
- Configuration sections are `ConnectionStrings`, `Jwt`, `Storage`, and `Upload`; production must provide `Jwt__Key` of at least 32 bytes instead of relying on the development value.
- `GET /health` and `/openapi/v1.json` are available when the API runs; launch profiles use `http://localhost:5239` and `https://localhost:7239`.
- Existing tests are unit tests only; integration and end-to-end test infrastructure is not present.
