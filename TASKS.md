# Docman Implementation Tasks

This backlog describes the planned implementation. It is intentionally unimplemented.

## Phase 0 — Project Foundation

- [x] Confirm the approved `SPECIFICATION.md`.
- [x] Create `Docman.slnx`.
- [x] Create `src/DocmanApi`.
- [x] Create `tests/DocmanTests`.
- [x] Configure .NET 10 and C# project settings.
- [x] Enable nullable reference types.
- [x] Enable implicit usings.
- [x] Add and configure `.editorconfig`.
- [x] Configure analyzers and warning policy.
- [x] Add the approved NuGet packages only.
- [x] Establish project namespaces and folder conventions.

## Phase 1 — Application Bootstrap

- [x] Configure the ASP.NET Core application.
- [x] Configure MVC Controllers.
- [x] Configure JSON serialization conventions.
- [x] Configure Problem Details.
- [x] Configure application logging.
- [x] Add health-check endpoint.
- [x] Add OpenAPI documentation.
- [x] Define configuration sections for database, JWT, file storage, upload limits, and administrator seeding.
- [x] Add development configuration without committing secrets.

## Phase 2 — Domain Model

- [x] Create the `User` domain model.
- [x] Create the `Document` domain model.
- [x] Create the `Category` domain model.
- [x] Define user roles.
- [x] Define document and category soft-delete behavior.
- [x] Define document metadata validation rules.
- [x] Define category validation rules.
- [x] Define comma-separated tag normalization rules.
- [x] Define supported file extensions.
- [x] Define the 20 MB upload limit.
- [x] Define active filename uniqueness rules.
- [x] Define active category-name uniqueness rules.

## Phase 3 — Persistence

- [x] Configure EF Core SQLite.
- [x] Create the database context.
- [x] Configure entity mappings.
- [x] Configure `Guid` identifiers.
- [x] Configure indexes for active filename uniqueness.
- [x] Configure indexes for active category-name uniqueness.
- [x] Configure relationships between documents, categories, and users.
- [x] Add query filters or equivalent active-record filtering for soft deletion.
- [x] Create the initial migration.
- [x] Configure migration execution policy.
- [x] Seed the initial categories:
  - [x] `Saúde`
  - [x] `Financeiro`
  - [x] `Notas`
  - [x] `Contratos`
- [x] Implement configuration-based initial administrator seeding.
- [x] Ensure administrator credentials are not committed to source control.

## Phase 4 — File Storage

- [x] Define a file-storage abstraction.
- [x] Implement local filesystem storage.
- [x] Configure the active documents directory.
- [x] Configure the deleted documents directory.
- [x] Generate internal stored filenames.
- [x] Validate file extension and content type.
- [x] Validate the 20 MB limit before persistence.
- [x] Implement active file saving.
- [x] Implement moving deleted files to `deleted/`.
- [x] Ensure document deletion does not leave an active metadata record.
- [x] Handle filesystem failures without exposing internal paths.

## Phase 5 — Authentication

- [x] Implement public user registration.
- [x] Hash passwords using `PasswordHasher<TUser>`.
- [x] Validate unique active email addresses.
- [x] Implement credential verification.
- [x] Generate JWT access tokens.
- [x] Add `sub`, `email`, `name`, and `role` claims.
- [x] Configure JWT authentication middleware.
- [x] Configure authorization policies.
- [x] Add the `Administrator` role policy.
- [x] Obtain `IdUser` from the authenticated JWT subject claim.
- [x] Reject inactive or soft-deleted users.
- [x] Ensure public registration cannot assign the administrator role.

## Phase 6 — Category Vertical Slices

- [x] Implement category creation for administrators.
- [x] Implement category listing for authenticated users.
- [x] Implement category retrieval by ID.
- [x] Implement category update for administrators.
- [x] Implement category soft deletion for administrators.
- [x] Validate duplicate active category names.
- [x] Prevent invalid category deletion when active documents depend on it.
- [x] Add category request validators.
- [x] Add category response models.

## Phase 7 — Document Vertical Slices

- [x] Implement document creation with `multipart/form-data`.
- [x] Persist only document metadata in SQLite.
- [x] Persist file contents only in local filesystem storage.
- [x] Assign the authenticated user's ID.
- [x] Validate supported extensions.
- [x] Validate file size.
- [x] Validate active original filename uniqueness.
- [x] Validate category existence and active state.
- [x] Normalize document tags.
- [x] Implement paginated document listing.
- [x] Implement category filtering.
- [x] Implement extension/content-type filtering.
- [x] Implement original filename search.
- [x] Implement creation-date ordering.
- [x] Implement document retrieval by ID.
- [x] Implement document download.
- [x] Implement metadata-only updates.
- [x] Prevent file replacement.
- [x] Implement document soft deletion.
- [x] Move deleted physical files to the `deleted/` directory.
- [x] Exclude deleted documents from normal queries.

## Phase 8 — Unit Tests

- [x] Configure xUnit test execution.
- [x] Configure Moq usage where abstraction mocking is required.
- [x] Add tests for user rules.
- [x] Add tests for password and role-related domain behavior where applicable.
- [x] Add tests for document metadata validation.
- [x] Add tests for supported file extensions.
- [x] Add tests for the 20 MB file-size rule.
- [x] Add tests for active filename uniqueness.
- [x] Add tests for category validation.
- [x] Add tests for active category-name uniqueness.
- [x] Add tests for soft-delete behavior.
- [x] Add tests for tag normalization.
- [x] Add tests for authorization-related application rules where they can be isolated.
- [ ] Do not add integration tests in the initial version.
- [ ] Do not add FluentAssertions.

## Phase 9 — Documentation and Quality

- [x] Document local configuration requirements.
- [x] Document JWT configuration requirements.
- [x] Document administrator seed configuration.
- [x] Document filesystem storage configuration.
- [x] Document migration commands.
- [x] Document API authentication flow.
- [x] Document supported file types and upload limits.
- [x] Review dependency list against the approved specification.
- [x] Review secrets and generated files before the first commit.
- [x] Run formatting and analyzers.
- [x] Run unit tests.

## Explicitly Deferred

- [ ] Integration tests.
- [ ] End-to-end tests.
- [ ] Document versioning.
- [ ] File replacement.
- [ ] Tag registration and management.
- [ ] External object storage.
- [ ] Refresh tokens.
- [ ] Password recovery.
- [ ] Email verification.
- [ ] Content extraction and indexing.
- [ ] OCR.
- [ ] Virus scanning.
- [ ] Audit trail.
