namespace DocmanApi.Features.Documents;

public sealed class DocumentCreateRequest
{
    public IFormFile? File { get; set; }
    public Guid CategoryId { get; set; }
    public string? Tags { get; set; }
}

public sealed record DocumentUpdateRequest(Guid CategoryId, string? Tags);
public sealed record DocumentResponse(
    Guid Id,
    string OriginalFileName,
    string ContentType,
    string Extension,
    long SizeInBytes,
    Guid CategoryId,
    string? Tags,
    Guid IdUser,
    DateTimeOffset CreatedAt,
    DateTimeOffset? UpdatedAt);
public sealed record DocumentPage(IReadOnlyList<DocumentResponse> Items, int Page, int PageSize, int TotalItems);
