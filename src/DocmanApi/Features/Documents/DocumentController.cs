using System.Linq.Expressions;
using DocmanApi.Common;
using DocmanApi.Domain;
using DocmanApi.Infrastructure;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace DocmanApi.Features.Documents;

[ApiController]
[Authorize]
[Route("api/documents")]
public sealed class DocumentController(
    DocmanDbContext db,
    IFileStorage storage,
    IValidator<DocumentCreateRequest> createValidator,
    IValidator<DocumentUpdateRequest> updateValidator,
    IOptions<UploadOptions> uploadOptions) : ControllerBase
{
    [HttpPost]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(DocumentRules.MaximumFileSizeInBytes)]
    public async Task<ActionResult<DocumentResponse>> Create(
        [FromForm] DocumentCreateRequest request,
        CancellationToken cancellationToken)
    {
        var validation = await createValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
        {
            return BadRequest(validation.ToProblemDetails());
        }

        var file = request.File!;
        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!DocumentRules.HasSupportedExtension(extension))
        {
            throw new ApiException(StatusCodes.Status415UnsupportedMediaType, "Unsupported file extension.", "The file extension is not supported.");
        }

        if (!DocumentRules.HasSupportedContentType(extension, file.ContentType))
        {
            throw new ApiException(StatusCodes.Status415UnsupportedMediaType, "Unsupported content type.", "The file content type does not match a supported document type.");
        }

        var maximumSize = uploadOptions.Value.MaximumSizeInBytes;
        if (file.Length > maximumSize)
        {
            throw new ApiException(StatusCodes.Status413PayloadTooLarge, "File too large.", $"The maximum file size is {maximumSize} bytes.");
        }

        var category = await db.Categories.SingleOrDefaultAsync(
            item => item.Id == request.CategoryId, cancellationToken)
            ?? throw CategoryNotFound();
        var userId = User.GetUserId();
        if (await db.Documents.IgnoreQueryFilters().AnyAsync(
                document => !document.IsDeleted && document.OriginalFileName == file.FileName, cancellationToken))
        {
            throw DuplicateFileName();
        }

        string storedFileName;
        try
        {
            storedFileName = await storage.SaveActiveAsync(file, cancellationToken);
        }
        catch (IOException)
        {
            throw new ApiException(StatusCodes.Status500InternalServerError, "File storage failure.", "The file could not be stored.");
        }

        var document = new Document(
            file.FileName, storedFileName, file.ContentType, extension, file.Length,
            category.Id, userId, request.Tags);
        db.Documents.Add(document);
        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch
        {
            try
            {
                await storage.MoveToDeletedAsync(storedFileName, cancellationToken);
            }
            catch (IOException)
            {
                // The original persistence error is more useful to the caller.
            }

            throw;
        }

        return CreatedAtAction(nameof(Get), new { id = document.Id }, ToResponse(document));
    }

    [HttpGet]
    public async Task<ActionResult<DocumentPage>> List(
        [FromQuery] Guid? categoryId,
        [FromQuery] string? extension,
        [FromQuery] string? contentType,
        [FromQuery] string? search,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] bool descending = true,
        CancellationToken cancellationToken = default)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 100);
        var query = db.Documents.AsNoTracking().AsQueryable();
        if (categoryId.HasValue)
        {
            query = query.Where(document => document.CategoryId == categoryId.Value);
        }

        if (!string.IsNullOrWhiteSpace(extension))
        {
            var normalizedExtension = extension.StartsWith('.') ? extension.ToLowerInvariant() : $".{extension.ToLowerInvariant()}";
            query = query.Where(document => document.Extension == normalizedExtension);
        }

        if (!string.IsNullOrWhiteSpace(contentType))
        {
            query = query.Where(document => document.ContentType == contentType);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(document => document.OriginalFileName.Contains(search));
        }

        var total = await query.CountAsync(cancellationToken);
        query = descending
            ? query.OrderByDescending(document => document.CreatedAt)
            : query.OrderBy(document => document.CreatedAt);
        var items = await query.Skip((page - 1) * pageSize).Take(pageSize)
            .Select(ToResponseExpression())
            .ToListAsync(cancellationToken);
        return Ok(new DocumentPage(items, page, pageSize, total));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<DocumentResponse>> Get(Guid id, CancellationToken cancellationToken)
    {
        var document = await db.Documents.AsNoTracking().SingleOrDefaultAsync(
            item => item.Id == id, cancellationToken);
        return document is null ? throw NotFoundException() : Ok(ToResponse(document));
    }

    [HttpGet("{id:guid}/download")]
    public async Task<IActionResult> Download(Guid id, CancellationToken cancellationToken)
    {
        var document = await db.Documents.AsNoTracking().SingleOrDefaultAsync(
            item => item.Id == id, cancellationToken) ?? throw NotFoundException();
        var path = storage.GetActivePath(document.StoredFileName);
        if (!System.IO.File.Exists(path))
        {
            throw new ApiException(StatusCodes.Status404NotFound, "File not found.", "The physical file is no longer available.");
        }

        return PhysicalFile(path, document.ContentType, document.OriginalFileName, enableRangeProcessing: true);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<DocumentResponse>> Update(
        Guid id,
        DocumentUpdateRequest request,
        CancellationToken cancellationToken)
    {
        var validation = await updateValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
        {
            return BadRequest(validation.ToProblemDetails());
        }

        var document = await db.Documents.SingleOrDefaultAsync(item => item.Id == id, cancellationToken)
            ?? throw NotFoundException();
        if (!await db.Categories.AnyAsync(item => item.Id == request.CategoryId, cancellationToken))
        {
            throw CategoryNotFound();
        }

        document.UpdateMetadata(request.CategoryId, request.Tags);
        await db.SaveChangesAsync(cancellationToken);
        return Ok(ToResponse(document));
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var document = await db.Documents.SingleOrDefaultAsync(item => item.Id == id, cancellationToken)
            ?? throw NotFoundException();
        try
        {
            await storage.MoveToDeletedAsync(document.StoredFileName, cancellationToken);
            document.SoftDelete();
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (IOException)
        {
            throw new ApiException(StatusCodes.Status500InternalServerError, "File storage failure.", "The file could not be moved to deleted storage.");
        }

        return NoContent();
    }

    private static DocumentResponse ToResponse(Document document) =>
        new(document.Id, document.OriginalFileName, document.ContentType, document.Extension,
            document.SizeInBytes, document.CategoryId, document.Tags, document.IdUser,
            document.CreatedAt, document.UpdatedAt);

    private static Expression<Func<Document, DocumentResponse>> ToResponseExpression() =>
        document => new DocumentResponse(document.Id, document.OriginalFileName, document.ContentType,
            document.Extension, document.SizeInBytes, document.CategoryId, document.Tags,
            document.IdUser, document.CreatedAt, document.UpdatedAt);

    private static ApiException NotFoundException() =>
        new(StatusCodes.Status404NotFound, "Document not found.", "The requested document does not exist.");

    private static ApiException CategoryNotFound() =>
        new(StatusCodes.Status404NotFound, "Category not found.", "The requested category does not exist or is inactive.");

    private static ApiException DuplicateFileName() =>
        new(StatusCodes.Status409Conflict, "Duplicate filename.", "An active document with this original filename already exists.");
}
