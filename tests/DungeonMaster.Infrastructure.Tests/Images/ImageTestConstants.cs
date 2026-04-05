namespace DungeonMaster.Infrastructure.Tests.Images;

internal static class ImageTestConstants
{
    public const long MaxFileSizeBytes = 5 * 1024 * 1024; // 5MB
    public const string ValidContentTypePng = "image/png";
    public const string ValidContentTypeJpeg = "image/jpeg";
    public const string ValidContentTypeWebp = "image/webp";
    public const string InvalidContentType = "application/pdf";
    public const string SampleGenerationPrompt = "Fantasy item artwork, Iron Sword: A sturdy blade";
    public const string ImageCapableModelName = "llava:latest";
    public const string TextOnlyModelName = "llama3:latest";
}
