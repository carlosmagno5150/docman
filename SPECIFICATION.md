# Docman API Specification

## 1. Purpose

Docman is a document catalog API. It stores document metadata in SQLite and stores the physical files in a configurable local filesystem location.

The system does not store document contents in the database.

## 2. Technology and Architecture

- .NET 10
- C#
- ASP.NET Core MVC Controllers
- Clean Code principles
- Vertical Slicing Architecture
- Entity Framework Core
- SQLite
- EF Core Code First migrations
- JWT Bearer authentication
- Problem Details for HTTP errors
- FluentValidation
- xUnit and Moq for unit tests
- No MediatR
- No AutoMapper
- No FluentAssertions
- No additional libraries without explicit approval

## 3. Solution Structure

```text
Docman.slnx
├── src/
│   └── DocmanApi/
│       ├── Features/
│       │   ├── Authentication/
│       │   ├── Documents/
│       │   └── Categories/
│       ├── Domain/
│       ├── Infrastructure/
│       ├── Common/
│       └── Program.cs
└── tests/
    └── DocmanTests/
```

The application has one production project and one unit-test project. Features are organized vertically inside `DocmanApi`.

## 4. Authentication and Authorization

### Public endpoints

Only these endpoints are public:

```text
POST /api/auth/register
POST /api/auth/login
```

All other endpoints require a valid JWT.

### Users

The `User` concept contains:

- `Id` (`Guid`)
- `Name`
- `Email`
- `PasswordHash`
- `Role`
- `IsActive`
- `IsDeleted`
- `CreatedAt`
- `UpdatedAt`

Supported roles:

- `User`
- `Administrator`

Public registration always creates a regular `User`. The client cannot select or assign an administrator role.

An initial administrator is created by configuration-based seeding. Initial administrator credentials must be supplied through secure configuration, preferably environment variables, rather than committed source files.

### JWT

JWT configuration:

- HMAC SHA-256 signing
- Configurable signing key
- Configurable expiration, with an initial recommendation of 60 minutes
- Claims: `sub`, `email`, `name`, and `role`

The authenticated user's `sub` claim is the source of `Document.IdUser`.

## 5. Domain Model

### Document

`Document` catalogs one physical document file and its metadata.

Fields:

- `Id` (`Guid`)
- `OriginalFileName`
- `StoredFileName`
- `ContentType`
- `Extension`
- `SizeInBytes`
- `CategoryId`
- `IdUser`
- `Tags`
- `CreatedAt`
- `UpdatedAt`
- `IsDeleted`

Supported extensions:

```text
.txt
.pdf
.doc
.docx
.xls
.xlsx
.csv
```

Rules:

- Maximum file size is 20 MB.
- The physical file is stored outside the database.
- The physical file cannot be replaced after upload.
- Only document metadata can be updated.
- `OriginalFileName` must be unique among active documents.
- A filename used by a soft-deleted document may be reused.
- The authenticated user's ID is assigned by the server.
- Tags are stored as a simple comma-separated text value.
- Document listing excludes soft-deleted documents by default.
- Document deletion is soft deletion.
- When deleted, the physical file is moved to a `deleted/` directory.

### Category

`Category` classifies documents.

Fields:

- `Id` (`Guid`)
- `Name`
- `CreatedAt`
- `UpdatedAt`
- `IsDeleted`

Initial categories:

```text
Saúde
Financeiro
Notas
Contratos
```

Rules:

- Category names are unique among active categories.
- Category uniqueness is case-insensitive.
- Categories use soft deletion.
- Only administrators may create, update, or delete categories.
- Authenticated users may list and retrieve active categories.
- Categories with active documents should not be physically removed.

### Tags

Tags are not an independent domain entity.

- There is no tag table.
- There is no tag registration endpoint.
- There is no tag management feature.
- Tags are stored in `Document.Tags` as comma-separated text.
- Tag input should be normalized for surrounding whitespace.
- Empty tag values should be rejected or removed during validation.
- The total tags field size should be bounded.

## 6. File Storage

The file storage root is configurable, with an initial structure similar to:

```text
Storage/
└── Documents/
    ├── active/
    └── deleted/
```

The application stores a generated internal filename in `StoredFileName`. The original filename is metadata only.

File storage must be abstracted behind an application service/interface so that the storage provider can be replaced in the future.

## 7. API Contract

### Authentication

```text
POST /api/auth/register
POST /api/auth/login
```

### Documents

```text
POST   /api/documents
GET    /api/documents
GET    /api/documents/{id}
GET    /api/documents/{id}/download
PUT    /api/documents/{id}
DELETE /api/documents/{id}
```

Document creation uses `multipart/form-data`.

Document listing supports:

- category filtering;
- extension or content-type filtering;
- original filename search;
- pagination;
- ordering by creation date.

### Categories

```text
GET    /api/categories
GET    /api/categories/{id}
POST   /api/categories
PUT    /api/categories/{id}
DELETE /api/categories/{id}
```

Category mutation endpoints require the `Administrator` role.

## 8. Error Handling

The API uses ASP.NET Core Problem Details responses.

Expected cases include:

- invalid request;
- unsupported file extension;
- file larger than 20 MB;
- duplicate active filename;
- duplicate active category name;
- resource not found;
- inactive or deleted user;
- invalid credentials;
- insufficient permissions;
- filesystem failure;
- database failure.

## 9. Persistence

- SQLite is the initial database provider.
- EF Core is used for persistence.
- The application uses Code First migrations.
- Soft-deleted records remain in the database.
- Active-record queries must exclude soft-deleted records by default.
- Migrations are versioned in the repository.

## 10. Testing Scope

Only unit tests are required initially.

Tests focus on domain rules, including:

- document metadata validation;
- supported file extensions;
- file size validation;
- filename uniqueness rules;
- category rules;
- soft-delete behavior;
- tag normalization and validation;
- user and role rules.

Integration tests and end-to-end tests are explicitly out of scope for the initial version.

## 11. Non-Goals for the Initial Version

- Storing file contents in SQLite;
- document versioning;
- replacing an uploaded file;
- tag entity management;
- advanced permissions;
- integration tests;
- external object storage;
- content indexing or text extraction;
- OCR;
- virus scanning;
- audit trail;
- refresh tokens;
- password recovery;
- email verification.
