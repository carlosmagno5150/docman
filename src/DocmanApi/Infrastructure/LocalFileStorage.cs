using Microsoft.Extensions.Options;

namespace DocmanApi.Infrastructure;

public interface IFileStorage
{
    Task<string> SaveActiveAsync(IFormFile file, CancellationToken cancellationToken);
    Task MoveToDeletedAsync(string storedFileName, CancellationToken cancellationToken);
    string GetActivePath(string storedFileName);
}

public sealed class LocalFileStorage(
    IOptions<StorageOptions> options,
    IWebHostEnvironment environment) : IFileStorage
{
    private readonly string _root = Path.GetFullPath(
        Path.IsPathRooted(options.Value.RootPath)
            ? options.Value.RootPath
            : Path.Combine(environment.ContentRootPath, options.Value.RootPath));

    public async Task<string> SaveActiveAsync(IFormFile file, CancellationToken cancellationToken)
    {
        var activeDirectory = GetDirectory("active");
        Directory.CreateDirectory(activeDirectory);
        var storedFileName = $"{Guid.NewGuid():N}{Path.GetExtension(file.FileName).ToLowerInvariant()}";
        var path = Path.Combine(activeDirectory, storedFileName);
        await using var stream = File.Create(path);
        await file.CopyToAsync(stream, cancellationToken);
        return storedFileName;
    }

    public Task MoveToDeletedAsync(string storedFileName, CancellationToken cancellationToken)
    {
        var activePath = GetActivePath(storedFileName);
        var deletedDirectory = GetDirectory("deleted");
        Directory.CreateDirectory(deletedDirectory);
        var deletedPath = Path.Combine(deletedDirectory, storedFileName);
        if (File.Exists(activePath))
        {
            File.Move(activePath, deletedPath, overwrite: false);
        }

        return Task.CompletedTask;
    }

    public string GetActivePath(string storedFileName) =>
        Path.Combine(GetDirectory("active"), Path.GetFileName(storedFileName));

    private string GetDirectory(string name) => Path.Combine(_root, name);
}
