using System.Net.Http.Json;
using System.Text.Json;

using DungeonMaster.Core.Images;
using DungeonMaster.Core.Repositories;
using Microsoft.Extensions.Configuration;

namespace DungeonMaster.Infrastructure.Images;

/// <summary>Image storage implementation backed by local disk and Ollama.</summary>
public sealed class ImageService : IImageService
{
    private const long MaxFileSizeBytes = 5 * 1024 * 1024;
    private static readonly IReadOnlyDictionary<string, string> ContentTypeExtensions =
        new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["image/png"] = "png",
            ["image/jpeg"] = "jpg",
            ["image/webp"] = "webp",
        };

    private readonly IRepository<StoredImage> _repository;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly string _storagePath;

    /// <summary>Initializes a new instance of the <see cref="ImageService"/> class.</summary>
    /// <param name="repository">Stored image repository.</param>
    /// <param name="httpClientFactory">HTTP client factory for Ollama calls.</param>
    public ImageService(IRepository<StoredImage> repository, IHttpClientFactory httpClientFactory)
        : this(repository, httpClientFactory, null)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="ImageService"/> class.</summary>
    /// <param name="repository">Stored image repository.</param>
    /// <param name="httpClientFactory">HTTP client factory for Ollama calls.</param>
    /// <param name="configuration">Application configuration.</param>
    public ImageService(
        IRepository<StoredImage> repository,
        IHttpClientFactory httpClientFactory,
        IConfiguration? configuration)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        _httpClientFactory = httpClientFactory ?? throw new ArgumentNullException(nameof(httpClientFactory));
        _storagePath = ResolveStoragePath(configuration);
        Directory.CreateDirectory(_storagePath);
    }

    /// <inheritdoc/>
    public async Task<StoredImage> StoreUploadAsync(
        string fileName,
        string contentType,
        long fileSizeBytes,
        Stream content,
        CancellationToken cancellationToken = default)
    {
        if (fileSizeBytes > MaxFileSizeBytes)
        {
            throw new ImageValidationException("File size exceeds maximum allowed size");
        }

        var extension = GetExtensionOrThrow(contentType);

        var storedImage = new StoredImage
        {
            Id = Guid.NewGuid(),
            FileName = fileName,
            ContentType = contentType,
            FileSizeBytes = fileSizeBytes,
            StoredAt = DateTime.UtcNow,
            GeneratedByAi = false,
        };

        var filePath = BuildFilePath(storedImage.Id, extension);
        await WriteToFileAsync(filePath, content, cancellationToken);

        await _repository.AddAsync(storedImage, cancellationToken);
        return storedImage;
    }

    /// <inheritdoc/>
    public async Task<StoredImage> GenerateAsync(
        string prompt,
        string modelName,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var client = _httpClientFactory.CreateClient("ollama");
            var request = new OllamaImageGenerateRequest
            {
                Model = modelName,
                Prompt = prompt,
                Stream = false,
            };

            var response = await client.PostAsJsonAsync("/api/generate", request, cancellationToken);
            response.EnsureSuccessStatusCode();

            var responseBody = await response.Content.ReadAsStringAsync(cancellationToken);
            var imageBytes = ParseImageBytes(responseBody);

            var imageId = Guid.NewGuid();
            var fileName = $"generated-{imageId}.png";
            var storedImage = new StoredImage
            {
                Id = imageId,
                FileName = fileName,
                ContentType = "image/png",
                FileSizeBytes = imageBytes.Length,
                StoredAt = DateTime.UtcNow,
                GeneratedByAi = true,
                GenerationPrompt = prompt,
                AiModelUsed = modelName,
            };

            var filePath = BuildFilePath(imageId, "png");
            await File.WriteAllBytesAsync(filePath, imageBytes, cancellationToken);

            await _repository.AddAsync(storedImage, cancellationToken);
            return storedImage;
        }
        catch (HttpRequestException ex)
        {
            throw new ImageGenerationException("Failed to communicate with Ollama service", ex);
        }
        catch (TaskCanceledException ex)
        {
            throw new ImageGenerationException("Ollama request timed out", ex);
        }
        catch (JsonException ex)
        {
            throw new ImageGenerationException("Failed to parse Ollama response", ex);
        }
    }

    /// <inheritdoc/>
    public Task<StoredImage?> GetImageAsync(Guid imageId, CancellationToken cancellationToken = default) =>
        _repository.GetByIdAsync(imageId, cancellationToken);

    /// <inheritdoc/>
    public async Task<Stream> GetImageStreamAsync(Guid imageId, CancellationToken cancellationToken = default)
    {
        var storedImage = await _repository.GetByIdAsync(imageId, cancellationToken);
        if (storedImage is null)
        {
            throw new NotFoundException("Image not found");
        }

        var extension = GetExtensionOrThrow(storedImage.ContentType);
        var filePath = BuildFilePath(storedImage.Id, extension);
        if (!File.Exists(filePath))
        {
            throw new NotFoundException("Image not found");
        }

        return new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read);
    }

    /// <inheritdoc/>
    public async Task DeleteAsync(Guid imageId, CancellationToken cancellationToken = default)
    {
        var storedImage = await _repository.GetByIdAsync(imageId, cancellationToken);
        if (storedImage is null)
        {
            throw new NotFoundException("Image not found");
        }

        var extension = GetExtensionOrThrow(storedImage.ContentType);
        var filePath = BuildFilePath(storedImage.Id, extension);
        if (File.Exists(filePath))
        {
            File.Delete(filePath);
        }

        await _repository.DeleteAsync(imageId, cancellationToken);
    }

    private string ResolveStoragePath(IConfiguration? configuration)
    {
        var configured = configuration?["IMAGE_STORAGE_PATH"]
            ?? Environment.GetEnvironmentVariable("IMAGE_STORAGE_PATH");
        var path = string.IsNullOrWhiteSpace(configured) ? "images" : configured;
        return Path.GetFullPath(path, Directory.GetCurrentDirectory());
    }

    private string BuildFilePath(Guid imageId, string extension) =>
        Path.Combine(_storagePath, $"{imageId}.{extension}");

    private string GetExtensionOrThrow(string contentType)
    {
        if (!ContentTypeExtensions.TryGetValue(contentType, out var extension))
        {
            throw new ImageValidationException("Invalid content type");
        }

        return extension;
    }

    private async Task WriteToFileAsync(string filePath, Stream content, CancellationToken cancellationToken)
    {
        if (content.CanSeek)
        {
            content.Position = 0;
        }

        await using var fileStream = new FileStream(
            filePath,
            FileMode.Create,
            FileAccess.Write,
            FileShare.None);

        await content.CopyToAsync(fileStream, cancellationToken);
    }

    private byte[] ParseImageBytes(string responseBody)
    {
        using var document = JsonDocument.Parse(responseBody);
        if (document.RootElement.TryGetProperty("images", out var imagesElement)
            && imagesElement.ValueKind == JsonValueKind.Array
            && imagesElement.GetArrayLength() > 0)
        {
            var imageBase64 = imagesElement[0].GetString();
            if (!string.IsNullOrWhiteSpace(imageBase64))
            {
                return Convert.FromBase64String(imageBase64);
            }
        }

        throw new JsonException("Ollama response did not include image data");
    }

    private sealed class OllamaImageGenerateRequest
    {
        public string Model { get; set; } = string.Empty;

        public string Prompt { get; set; } = string.Empty;

        public bool Stream { get; set; }
    }
}
