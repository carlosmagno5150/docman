namespace DocmanApi.Infrastructure;

public sealed class StorageOptions
{
    public const string SectionName = "Storage";
    public string RootPath { get; set; } = "Storage/Documents";
}

public sealed class UploadOptions
{
    public const string SectionName = "Upload";
    public long MaximumSizeInBytes { get; set; } = Domain.DocumentRules.MaximumFileSizeInBytes;
}
