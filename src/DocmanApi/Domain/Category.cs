namespace DocmanApi.Domain;

public sealed class Category
{
    private Category() { }

    public Category(string name)
    {
        Id = Guid.NewGuid();
        Name = name.Trim();
        CreatedAt = DateTimeOffset.UtcNow;
    }

    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset? UpdatedAt { get; private set; }
    public bool IsDeleted { get; private set; }
    public ICollection<Document> Documents { get; private set; } = new List<Document>();

    public void Rename(string name)
    {
        Name = name.Trim();
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public void SoftDelete()
    {
        IsDeleted = true;
        UpdatedAt = DateTimeOffset.UtcNow;
    }
}
