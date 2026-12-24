# Docman

API de catálogo de documentos conforme `SPECIFICATION.md`.

## Requisitos

- .NET SDK 10
- SQLite

## Executar

```powershell
dotnet restore
dotnet run --project src/DocmanApi
```

O banco SQLite (`docman.db`) e os arquivos (`Storage/Documents`) são criados na
inicialização. A API disponibiliza `GET /health` e o documento OpenAPI em
`/openapi/v1.json`.

## Configuração

As seções `ConnectionStrings`, `Jwt`, `Storage` e `Upload` podem ser definidas
por `appsettings`, variáveis de ambiente ou outro provider de configuração. Em
produção, defina `Jwt__Key` com pelo menos 32 bytes.

## Migrations

```powershell
dotnet ef migrations add NomeDaMigration --project src/DocmanApi --startup-project src/DocmanApi --output-dir Infrastructure/Migrations
dotnet ef database update --project src/DocmanApi --startup-project src/DocmanApi
```

A migration inicial já está versionada em
`src/DocmanApi/Infrastructure/Migrations`.

## Autenticação

1. Use `POST /api/auth/register` para criar o primeiro usuário administrador.
   Os usuários registrados posteriormente recebem o papel regular.
2. Use `POST /api/auth/login` para obter um JWT.
3. Envie `Authorization: Bearer <token>` nos demais endpoints.

Uploads usam `multipart/form-data`, aceitam `.txt`, `.pdf`, `.doc`, `.docx`,
`.xls`, `.xlsx` e `.csv`, com limite de 20 MB. O conteúdo do arquivo fica no
filesystem; o SQLite armazena apenas os metadados.

## Validação local

```powershell
dotnet build Docman.slnx
dotnet test Docman.slnx
```

Os testes iniciais são unitários; testes de integração e end-to-end estão fora
do escopo inicial.
