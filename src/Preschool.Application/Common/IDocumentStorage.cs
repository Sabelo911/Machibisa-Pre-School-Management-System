namespace Preschool.Application.Common;

public interface IDocumentStorage
{
    /// <summary>
    /// Saves a file to storage and returns the stored file name (GUID-based).
    /// </summary>
    Task<string> SaveAsync(Stream content, string originalFileName, string folder, CancellationToken cancellationToken = default);

    /// <summary>
    /// Opens a file for reading. Returns null if the file doesn't exist.
    /// </summary>
    Task<Stream?> OpenReadAsync(string folder, string storedFileName, CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes a file. Silent no-op if the file doesn't exist.
    /// </summary>
    Task DeleteAsync(string folder, string storedFileName, CancellationToken cancellationToken = default);
}