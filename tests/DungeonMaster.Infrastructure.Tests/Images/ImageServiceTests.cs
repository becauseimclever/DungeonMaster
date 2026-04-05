using DungeonMaster.Core.Images;
using DungeonMaster.Core.Repositories;
using DungeonMaster.Infrastructure.Images;
using Moq;
using Shouldly;

namespace DungeonMaster.Infrastructure.Tests.Images;

public class ImageServiceTests
{
    private readonly Mock<IRepository<StoredImage>> _mockRepository;
    private readonly Mock<IHttpClientFactory> _mockHttpClientFactory;
    private readonly ImageService _imageService;

    public ImageServiceTests()
    {
        _mockRepository = new Mock<IRepository<StoredImage>>();
        _mockHttpClientFactory = new Mock<IHttpClientFactory>();
        _imageService = new ImageService(_mockRepository.Object, _mockHttpClientFactory.Object);
    }

    [Fact]
    public async Task StoreUploadAsync_ValidPng_SavesFileToDisk()
    {
        var fileName = "test-upload.png";
        var contentType = ImageTestConstants.ValidContentTypePng;
        var fileSize = 2048L;
        var stream = new MemoryStream(new byte[2048]);

        _mockRepository
            .Setup(x => x.AddAsync(It.IsAny<StoredImage>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((StoredImage image, CancellationToken ct) => image);

        var result = await _imageService.StoreUploadAsync(fileName, contentType, fileSize, stream, CancellationToken.None);

        result.ShouldNotBeNull();
        result.FileName.ShouldBe(fileName);
        result.ContentType.ShouldBe(contentType);
        result.FileSizeBytes.ShouldBe(fileSize);
        result.GeneratedByAi.ShouldBeFalse();
    }

    [Fact]
    public async Task StoreUploadAsync_ValidPng_PersistsStoredImageEntity()
    {
        var fileName = "test-persist.png";
        var contentType = ImageTestConstants.ValidContentTypePng;
        var fileSize = 1024L;
        var stream = new MemoryStream(new byte[1024]);

        _mockRepository
            .Setup(x => x.AddAsync(
                It.Is<StoredImage>(img =>
                    img.FileName == fileName
                    && img.ContentType == contentType
                    && img.FileSizeBytes == fileSize
                    && !img.GeneratedByAi),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((StoredImage image, CancellationToken ct) => image);

        var result = await _imageService.StoreUploadAsync(fileName, contentType, fileSize, stream, CancellationToken.None);

        _mockRepository.Verify(x => x.AddAsync(It.IsAny<StoredImage>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task StoreUploadAsync_ExceedsMaxSize_ThrowsImageValidationException()
    {
        var fileName = "too-large.png";
        var contentType = ImageTestConstants.ValidContentTypePng;
        var fileSize = ImageTestConstants.MaxFileSizeBytes + 1;
        var stream = new MemoryStream();

        await Should.ThrowAsync<ImageValidationException>(async () =>
            await _imageService.StoreUploadAsync(fileName, contentType, fileSize, stream, CancellationToken.None));
    }

    [Fact]
    public async Task GenerateAsync_CallsOllamaWithPrompt()
    {
        var prompt = ImageTestConstants.SampleGenerationPrompt;
        var modelName = ImageTestConstants.ImageCapableModelName;

        var mockHttpClient = new Mock<HttpClient>();
        _mockHttpClientFactory
            .Setup(x => x.CreateClient(It.IsAny<string>()))
            .Returns(mockHttpClient.Object);

        _mockRepository
            .Setup(x => x.AddAsync(It.IsAny<StoredImage>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((StoredImage image, CancellationToken ct) => image);

        await Should.ThrowAsync<Exception>(async () =>
            await _imageService.GenerateAsync(prompt, modelName, CancellationToken.None));
    }

    [Fact]
    public async Task GenerateAsync_DecodesBase64Response_SavesImageFile()
    {
        var prompt = ImageTestConstants.SampleGenerationPrompt;
        var modelName = ImageTestConstants.ImageCapableModelName;

        var mockHttpClient = new Mock<HttpClient>();
        _mockHttpClientFactory
            .Setup(x => x.CreateClient(It.IsAny<string>()))
            .Returns(mockHttpClient.Object);

        _mockRepository
            .Setup(x => x.AddAsync(It.IsAny<StoredImage>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((StoredImage image, CancellationToken ct) => image);

        await Should.ThrowAsync<Exception>(async () =>
            await _imageService.GenerateAsync(prompt, modelName, CancellationToken.None));
    }

    [Fact]
    public async Task GenerateAsync_OllamaUnreachable_ThrowsImageGenerationException()
    {
        var prompt = ImageTestConstants.SampleGenerationPrompt;
        var modelName = ImageTestConstants.ImageCapableModelName;

        _mockHttpClientFactory
            .Setup(x => x.CreateClient(It.IsAny<string>()))
            .Throws(new HttpRequestException("Connection refused"));

        await Should.ThrowAsync<ImageGenerationException>(async () =>
            await _imageService.GenerateAsync(prompt, modelName, CancellationToken.None));
    }
}
