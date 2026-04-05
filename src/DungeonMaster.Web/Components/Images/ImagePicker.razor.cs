using Microsoft.AspNetCore.Components;

namespace DungeonMaster.Web.Components.Images;

/// <summary>
/// Displays an image preview or placeholder with optional generation controls.
/// </summary>
public partial class ImagePicker
{
    [Parameter]
    public Guid? ImageId { get; set; }

    [Parameter]
    public EventCallback<Guid?> ImageIdChanged { get; set; }

    [Parameter]
    public bool ShowGenerateButton { get; set; }

    [Parameter]
    public string? GenerationPrompt { get; set; }

    private bool IsGenerating { get; set; }

    private string ImageSource => $"/images/{ImageId}";

    private void StartGeneration()
    {
        IsGenerating = true;
        StateHasChanged();
    }
}
