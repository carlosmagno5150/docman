# Docman Glossary

## Document

A cataloged file and its associated metadata. The document content is stored in the filesystem, while its metadata is stored in the database.

## Document Metadata

Information describing a document without containing its file contents. It includes the original filename, content type, extension, size, category, owner, tags, and timestamps.

## Original File Name

The filename supplied by the user when the document is uploaded. It is metadata and is not used as the physical storage filename.

## Stored File Name

The internal filename assigned by Docman for filesystem storage. It is independent of the original filename.

## Category

A classification assigned to a document. The initial categories are Saúde, Financeiro, Notas, and Contratos.

## Tag

A free-form label stored as part of a document's metadata. Tags are represented as comma-separated text and are not independently registered or managed.

## User

A person who can authenticate and interact with Docman.

## Administrator

A user role authorized to create, update, and soft-delete document categories.

## Active Record

A document, category, or user that has not been soft-deleted and is available in normal queries.

## Soft Delete

Marking a record as deleted without physically removing its database row. Soft-deleted records are excluded from normal queries.

## Deleted File

A physical document file moved from the active storage directory to the `deleted/` directory after document deletion.

## IdUser

The identifier of the authenticated user who owns or created a document. It is obtained from the JWT `sub` claim.

## Document Versioning

The ability to preserve and access previous file contents for a document. Document versioning is not part of the initial Docman scope.
