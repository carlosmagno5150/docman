namespace DocmanApi.Features.Categories;

public sealed record CategoryRequest(string Name);
public sealed record CategoryResponse(Guid Id, string Name, DateTimeOffset CreatedAt, DateTimeOffset? UpdatedAt);
