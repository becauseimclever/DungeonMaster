using DungeonMaster.Core.Images;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DungeonMaster.Api.Controllers;

/// <summary>Image management endpoints.</summary>
[ApiController]
[Route("api/images")]
public sealed class ImageController : ControllerBase
{
    private readonly IImageService _imageService;

    /// <summary>Initializes a new instance of the <see cref="ImageController"/> class.</summary>
    /// <param name="imageService">Image service.</param>
    public ImageController(IImageService imageService) => _imageService = imageService;

    /// <summary>Uploads an image.</summary>
    /// <param name="image">Uploaded file.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The stored image metadata.</returns>
    [HttpPost("upload")]
    [Authorize(Policy = "RequirePlayer")]
    public async Task<IActionResult> UploadImage(
        [FromForm] IFormFile? image,
        CancellationToken cancellationToken)
    {
        if (image is null || image.Length == 0)
        {
            return BadRequest("Image file is required.");
        }

        try
        {
            await using var stream = image.OpenReadStream();
            var storedImage = await _imageService.StoreUploadAsync(
                image.FileName,
                image.ContentType,
                image.Length,
                stream,
                cancellationToken);

            return Ok(MapToResponse(storedImage));
        }
        catch (ImageValidationException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    /// <summary>Generates an image using Ollama.</summary>
    /// <param name="request">Generation request.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The stored image metadata.</returns>
    [HttpPost("generate")]
    [Authorize(Policy = "RequireDungeonMaster")]
    public async Task<IActionResult> GenerateImage(
        [FromBody] GenerateImageRequest request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Prompt))
        {
            return BadRequest("Prompt is required.");
        }

        if (string.IsNullOrWhiteSpace(request.ModelId))
        {
            return BadRequest("ModelId is required.");
        }

        try
        {
            var storedImage = await _imageService.GenerateAsync(
                request.Prompt,
                request.ModelId,
                cancellationToken);

            return Ok(MapToResponse(storedImage));
        }
        catch (ImageGenerationException ex)
        {
            return StatusCode(StatusCodes.Status503ServiceUnavailable, ex.Message);
        }
    }

    /// <summary>Gets an image stream.</summary>
    /// <param name="id">Image identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The image stream.</returns>
    [HttpGet("{id:guid}")]
    [Authorize(Policy = "RequirePlayer")]
    public async Task<IActionResult> GetImage(Guid id, CancellationToken cancellationToken)
    {
        var storedImage = await _imageService.GetImageAsync(id, cancellationToken);
        if (storedImage is null)
        {
            return NotFound();
        }

        try
        {
            var stream = await _imageService.GetImageStreamAsync(id, cancellationToken);
            return File(stream, storedImage.ContentType);
        }
        catch (NotFoundException)
        {
            return NotFound();
        }
    }

    /// <summary>Deletes an image.</summary>
    /// <param name="id">Image identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>No content.</returns>
    [HttpDelete("{id:guid}")]
    [Authorize(Policy = "RequireDungeonMaster")]
    public async Task<IActionResult> DeleteImage(Guid id, CancellationToken cancellationToken)
    {
        try
        {
            await _imageService.DeleteAsync(id, cancellationToken);
            return NoContent();
        }
        catch (NotFoundException)
        {
            return NotFound();
        }
    }

    private static ImageResponse MapToResponse(StoredImage storedImage) =>
        new(
            storedImage.Id,
            $"/api/images/{storedImage.Id}",
            storedImage.FileName,
            storedImage.ContentType,
            storedImage.FileSizeBytes,
            storedImage.GeneratedByAi,
            storedImage.GenerationPrompt,
            storedImage.AiModelUsed);

    public sealed record GenerateImageRequest(string Prompt, string ModelId);

    private sealed record ImageResponse(
        Guid Id,
        string Url,
        string FileName,
        string ContentType,
        long FileSizeBytes,
        bool GeneratedByAi,
        string? GenerationPrompt,
        string? AiModelUsed);
}
