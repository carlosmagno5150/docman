namespace DocmanApi.Domain;

public sealed class Document
{
    private Document() { }

    public Document(
        string originalFileName,
        string storedFileName,
        string contentType,
        string extension,
        long sizeInBytes,
        Guid categoryId,
        Guid idUser,
        string? tags)
    {
        Id = Guid.NewGuid();
        OriginalFileName = originalFileName.Trim();
        StoredFileName = storedFileName;
        ContentType = contentType.Trim();
        Extension = extension.Trim().ToLowerInvariant();
        SizeInBytes = sizeInBytes;
        CategoryId = categoryId;
        IdUser = idUser;
        Tags = TagRules.Normalize(tags);
        CreatedAt = DateTimeOffset.UtcNow;
    }

    public Guid Id { get; private set; }
    public string OriginalFileName { get; private set; } = string.Empty;
    public string StoredFileName { get; private set; } = string.Empty;
    public string ContentType { get; private set; } = string.Empty;
    public string Extension { get; private set; } = string.Empty;
    public long SizeInBytes { get; private set; }
    public Guid CategoryId { get; private set; }
    public Guid IdUser { get; private set; }
    public string? Tags { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset? UpdatedAt { get; private set; }
    public bool IsDeleted { get; private set; }
    public Category? Category { get; private set; }
    public User? User { get; private set; }

    public void UpdateMetadata(Guid categoryId, string? tags)
    {
        CategoryId = categoryId;
        Tags = TagRules.Normalize(tags);
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public void SoftDelete()
    {
        IsDeleted = true;
        UpdatedAt = DateTimeOffset.UtcNow;
    }
}
