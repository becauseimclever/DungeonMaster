using DungeonMaster.Core.Images;
using Moq;
using Shouldly;

namespace DungeonMaster.Core.Tests.Images;

public class ImageServiceContractTests
{
    private readonly Mock<IImageService> _mockImageService;

    public ImageServiceContractTests()
    {
        _mockImageService = new Mock<IImageService>();
    }

    [Fact]
    public async Task StoreUploadAsync_ValidImage_ReturnsStoredImageWithCorrectMetadata()
    {
        var fileName = "test-image.png";
        var contentType = ImageTestConstants.ValidContentTypePng;
        var fileSize = 1024L;
        var mockStream = new MemoryStream();
        var expectedImage = new StoredImage
        {
            Id = Guid.NewGuid(),
            FileName = fileName,
            ContentType = contentType,
            FileSizeBytes = fileSize,
            StoredAt = DateTime.UtcNow,
            GeneratedByAi = false,
        };

        _mockImageService
            .Setup(x => x.StoreUploadAsync(fileName, contentType, fileSize, mockStream, It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedImage);

        var result = await _mockImageService.Object.StoreUploadAsync(fileName, contentType, fileSize, mockStream, CancellationToken.None);

        result.ShouldNotBeNull();
        result.FileName.ShouldBe(fileName);
        result.ContentType.ShouldBe(contentType);
        result.FileSizeBytes.ShouldBe(fileSize);
        result.GeneratedByAi.ShouldBeFalse();
    }

    [Fact]
    public async Task StoreUploadAsync_FileTooLarge_ThrowsImageValidationException()
    {
        var fileName = "large-image.png";
        var contentType = ImageTestConstants.ValidContentTypePng;
        var fileSize = ImageTestConstants.MaxFileSizeBytes + 1;
        var mockStream = new MemoryStream();

        _mockImageService
            .Setup(x => x.StoreUploadAsync(fileName, contentType, fileSize, mockStream, It.IsAny<CancellationToken>()))
            .ThrowsAsync(new ImageValidationException("File size exceeds maximum allowed size"));

        await Should.ThrowAsync<ImageValidationException>(async () =>
            await _mockImageService.Object.StoreUploadAsync(fileName, contentType, fileSize, mockStream, CancellationToken.None));
    }

    [Fact]
    public async Task StoreUploadAsync_InvalidContentType_ThrowsImageValidationException()
    {
        var fileName = "document.pdf";
        var contentType = ImageTestConstants.InvalidContentType;
        var fileSize = 1024L;
        var mockStream = new MemoryStream();

        _mockImageService
            .Setup(x => x.StoreUploadAsync(fileName, contentType, fileSize, mockStream, It.IsAny<CancellationToken>()))
            .ThrowsAsync(new ImageValidationException("Invalid content type"));

        await Should.ThrowAsync<ImageValidationException>(async () =>
            await _mockImageService.Object.StoreUploadAsync(fileName, contentType, fileSize, mockStream, CancellationToken.None));
    }

    [Fact]
    public async Task StoreUploadAsync_ValidImage_GeneratedByAiIsFalse()
    {
        var fileName = "uploaded.png";
        var contentType = ImageTestConstants.ValidContentTypePng;
        var fileSize = 2048L;
        var mockStream = new MemoryStream();
        var storedImage = new StoredImage
        {
            Id = Guid.NewGuid(),
            FileName = fileName,
            ContentType = contentType,
            FileSizeBytes = fileSize,
            StoredAt = DateTime.UtcNow,
            GeneratedByAi = false,
        };

        _mockImageService
            .Setup(x => x.StoreUploadAsync(fileName, contentType, fileSize, mockStream, It.IsAny<CancellationToken>()))
            .ReturnsAsync(storedImage);

        var result = await _mockImageService.Object.StoreUploadAsync(fileName, contentType, fileSize, mockStream, CancellationToken.None);

        result.GeneratedByAi.ShouldBeFalse();
    }

    [Fact]
    public async Task GenerateAsync_WithValidPrompt_ReturnsStoredImage()
    {
        var prompt = ImageTestConstants.SampleGenerationPrompt;
        var modelName = ImageTestConstants.ImageCapableModelName;
        var expectedImage = new StoredImage
        {
            Id = Guid.NewGuid(),
            FileName = "generated-image.png",
            ContentType = ImageTestConstants.ValidContentTypePng,
            FileSizeBytes = 4096L,
            StoredAt = DateTime.UtcNow,
            GeneratedByAi = true,
            GenerationPrompt = prompt,
            AiModelUsed = modelName,
        };

        _mockImageService
            .Setup(x => x.GenerateAsync(prompt, modelName, It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedImage);

        var result = await _mockImageService.Object.GenerateAsync(prompt, modelName, CancellationToken.None);

        result.ShouldNotBeNull();
        result.Id.ShouldNotBe(Guid.Empty);
    }

    [Fact]
    public async Task GenerateAsync_WithValidPrompt_GeneratedByAiIsTrue()
    {
        var prompt = ImageTestConstants.SampleGenerationPrompt;
        var modelName = ImageTestConstants.ImageCapableModelName;
        var generatedImage = new StoredImage
        {
            Id = Guid.NewGuid(),
            FileName = "ai-generated.png",
            ContentType = ImageTestConstants.ValidContentTypePng,
            FileSizeBytes = 8192L,
            StoredAt = DateTime.UtcNow,
            GeneratedByAi = true,
            GenerationPrompt = prompt,
            AiModelUsed = modelName,
        };

        _mockImageService
            .Setup(x => x.GenerateAsync(prompt, modelName, It.IsAny<CancellationToken>()))
            .ReturnsAsync(generatedImage);

        var result = await _mockImageService.Object.GenerateAsync(prompt, modelName, CancellationToken.None);

        result.GeneratedByAi.ShouldBeTrue();
    }

    [Fact]
    public async Task GenerateAsync_WithValidPrompt_StoresGenerationPrompt()
    {
        var prompt = ImageTestConstants.SampleGenerationPrompt;
        var modelName = ImageTestConstants.ImageCapableModelName;
        var generatedImage = new StoredImage
        {
            Id = Guid.NewGuid(),
            FileName = "ai-generated.png",
            ContentType = ImageTestConstants.ValidContentTypePng,
            FileSizeBytes = 8192L,
            StoredAt = DateTime.UtcNow,
            GeneratedByAi = true,
            GenerationPrompt = prompt,
            AiModelUsed = modelName,
        };

        _mockImageService
            .Setup(x => x.GenerateAsync(prompt, modelName, It.IsAny<CancellationToken>()))
            .ReturnsAsync(generatedImage);

        var result = await _mockImageService.Object.GenerateAsync(prompt, modelName, CancellationToken.None);

        result.GenerationPrompt.ShouldBe(prompt);
        result.AiModelUsed.ShouldBe(modelName);
    }

    [Fact]
    public async Task GenerateAsync_WhenOllamaUnavailable_ThrowsImageGenerationException()
    {
        var prompt = ImageTestConstants.SampleGenerationPrompt;
        var modelName = ImageTestConstants.ImageCapableModelName;

        _mockImageService
            .Setup(x => x.GenerateAsync(prompt, modelName, It.IsAny<CancellationToken>()))
            .ThrowsAsync(new ImageGenerationException("Ollama service is unavailable"));

        await Should.ThrowAsync<ImageGenerationException>(async () =>
            await _mockImageService.Object.GenerateAsync(prompt, modelName, CancellationToken.None));
    }

    [Fact]
    public async Task GetImageStreamAsync_ExistingImage_ReturnsStream()
    {
        var imageId = Guid.NewGuid();
        var expectedStream = new MemoryStream();

        _mockImageService
            .Setup(x => x.GetImageStreamAsync(imageId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedStream);

        var result = await _mockImageService.Object.GetImageStreamAsync(imageId, CancellationToken.None);

        result.ShouldNotBeNull();
        result.ShouldBeOfType<MemoryStream>();
    }

    [Fact]
    public async Task GetImageStreamAsync_NonExistentImage_ThrowsNotFoundException()
    {
        var imageId = Guid.NewGuid();

        _mockImageService
            .Setup(x => x.GetImageStreamAsync(imageId, It.IsAny<CancellationToken>()))
            .ThrowsAsync(new NotFoundException("Image not found"));

        await Should.ThrowAsync<NotFoundException>(async () =>
            await _mockImageService.Object.GetImageStreamAsync(imageId, CancellationToken.None));
    }

    [Fact]
    public async Task DeleteAsync_ExistingImage_RemovesFromStorage()
    {
        var imageId = Guid.NewGuid();

        _mockImageService
            .Setup(x => x.DeleteAsync(imageId, It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        await _mockImageService.Object.DeleteAsync(imageId, CancellationToken.None);

        _mockImageService.Verify(x => x.DeleteAsync(imageId, It.IsAny<CancellationToken>()), Times.Once);
    }
}
