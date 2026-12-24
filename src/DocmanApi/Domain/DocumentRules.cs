namespace DocmanApi.Domain;

public static class DocumentRules
{
    public const long MaximumFileSizeInBytes = 20 * 1024 * 1024;

    public static readonly IReadOnlySet<string> SupportedExtensions =
        new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            ".txt", ".pdf", ".doc", ".docx", ".xls", ".xlsx", ".csv"
        };

    public static bool HasSupportedExtension(string extension) =>
        SupportedExtensions.Contains(extension.Trim().ToLowerInvariant());

    public static bool HasSupportedContentType(string extension, string contentType)
    {
        var normalizedExtension = extension.Trim().ToLowerInvariant();
        var normalizedContentType = contentType.Trim().ToLowerInvariant();
        return normalizedExtension switch
        {
            ".txt" => normalizedContentType is "text/plain" or "application/octet-stream",
            ".pdf" => normalizedContentType == "application/pdf",
            ".doc" => normalizedContentType is "application/msword" or "application/octet-stream",
            ".docx" => normalizedContentType is
                "application/vnd.openxmlformats-officedocument.wordprocessingml.document"
                or "application/octet-stream",
            ".xls" => normalizedContentType is "application/vnd.ms-excel" or "application/octet-stream",
            ".xlsx" => normalizedContentType is
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"
                or "application/octet-stream",
            ".csv" => normalizedContentType is "text/csv" or "application/vnd.ms-excel"
                or "application/octet-stream",
            _ => false
        };
    }
}

public static class TagRules
{
    public const int MaximumLength = 1000;

    public static string? Normalize(string? tags)
    {
        if (string.IsNullOrWhiteSpace(tags))
        {
            return null;
        }

        var normalized = string.Join(",",
            tags.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Where(static tag => !string.IsNullOrWhiteSpace(tag))
                .Distinct(StringComparer.OrdinalIgnoreCase));

        return normalized.Length == 0 ? null : normalized;
    }
}
