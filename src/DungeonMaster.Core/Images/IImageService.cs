namespace DungeonMaster.Core.Images;

/// <summary>Provides image storage operations.</summary>
public interface IImageService
{
    /// <summary>Stores an uploaded image.</summary>
    /// <param name="fileName">File name.</param>
    /// <param name="contentType">Content type.</param>
    /// <param name="fileSizeBytes">File size.</param>
    /// <param name="content">Image content stream.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The stored image metadata.</returns>
    Task<StoredImage> StoreUploadAsync(
        string fileName,
        string contentType,
        long fileSizeBytes,
        Stream content,
        CancellationToken cancellationToken = default);

    /// <summary>Generates an image from a prompt.</summary>
    /// <param name="prompt">Generation prompt.</param>
    /// <param name="modelName">AI model name.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The stored image metadata.</returns>
    Task<StoredImage> GenerateAsync(
        string prompt,
        string modelName,
        CancellationToken cancellationToken = default);

    /// <summary>Gets an image metadata record.</summary>
    /// <param name="imageId">Image identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The stored image, or <c>null</c> if not found.</returns>
    Task<StoredImage?> GetImageAsync(Guid imageId, CancellationToken cancellationToken = default);

    /// <summary>Gets an image stream.</summary>
    /// <param name="imageId">Image identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The image stream.</returns>
    Task<Stream> GetImageStreamAsync(Guid imageId, CancellationToken cancellationToken = default);

    /// <summary>Deletes an image.</summary>
    /// <param name="imageId">Image identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A task representing the async operation.</returns>
    Task DeleteAsync(Guid imageId, CancellationToken cancellationToken = default);
}
