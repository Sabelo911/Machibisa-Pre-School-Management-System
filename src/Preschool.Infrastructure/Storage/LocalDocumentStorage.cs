using Preschool.Application.Common;

namespace Preschool.Infrastructure.Storage;

public class LocalDocumentStorage : IDocumentStorage
{
    private readonly string _rootPath;

    public LocalDocumentStorage(string rootPath)
    {
        _rootPath = rootPath;
    }

    public async Task<string> SaveAsync(
        Stream content,
        string originalFileName,
        string folder,
        CancellationToken cancellationToken = default)
    {
        var extension = Path.GetExtension(originalFileName).ToLowerInvariant();
        var storedFileName = $"{Guid.NewGuid():N}{extension}";

        var folderPath = Path.Combine(_rootPath, folder);
        Directory.CreateDirectory(folderPath);

        var fullPath = Path.Combine(folderPath, storedFileName);
        using var fileStream = File.Create(fullPath);
        await content.CopyToAsync(fileStream, cancellationToken);

        return storedFileName;
    }

    public Task<Stream?> OpenReadAsync(
        string folder,
        string storedFileName,
        CancellationToken cancellationToken = default)
    {
        var fullPath = Path.Combine(_rootPath, folder, storedFileName);

        if (!File.Exists(fullPath))
            return Task.FromResult<Stream?>(null);

        Stream stream = File.OpenRead(fullPath);
        return Task.FromResult<Stream?>(stream);
    }

    public Task DeleteAsync(
        string folder,
        string storedFileName,
        CancellationToken cancellationToken = default)
    {
        var fullPath = Path.Combine(_rootPath, folder, storedFileName);

        if (File.Exists(fullPath))
            File.Delete(fullPath);

        return Task.CompletedTask;
    }
}