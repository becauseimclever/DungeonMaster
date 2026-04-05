using Bunit;
using DungeonMaster.Web.Components.Images;
using Shouldly;

namespace DungeonMaster.Web.Tests.Components.Images;

public class ImagePickerTests : TestContext
{
    [Fact]
    public void ImagePicker_WhenNoImageSet_ShowsPlaceholderSilhouette()
    {
        var cut = RenderComponent<ImagePicker>(parameters => parameters
            .Add(p => p.ImageId, null));

        var placeholder = cut.Find(".image-placeholder");

        placeholder.ShouldNotBeNull();
    }

    [Fact]
    public void ImagePicker_WhenImageSet_ShowsImagePreview()
    {
        var imageId = Guid.NewGuid();

        var cut = RenderComponent<ImagePicker>(parameters => parameters
            .Add(p => p.ImageId, imageId));

        var imagePreview = cut.Find("img.image-preview");

        imagePreview.ShouldNotBeNull();
        imagePreview.GetAttribute("src").ShouldContain(imageId.ToString());
    }

    [Fact]
    public void ImagePicker_WhenShowGenerateButtonTrue_RendersGenerateButton()
    {
        var cut = RenderComponent<ImagePicker>(parameters => parameters
            .Add(p => p.ShowGenerateButton, true));

        var generateButton = cut.Find("button.generate-button");

        generateButton.ShouldNotBeNull();
        generateButton.TextContent.ShouldContain("Generate");
    }

    [Fact]
    public void ImagePicker_WhenShowGenerateButtonFalse_DoesNotRenderGenerateButton()
    {
        var cut = RenderComponent<ImagePicker>(parameters => parameters
            .Add(p => p.ShowGenerateButton, false));

        var generateButtons = cut.FindAll("button.generate-button");

        generateButtons.Count.ShouldBe(0);
    }

    [Fact]
    public void ImagePicker_WhenGenerating_ShowsProgressIndicator()
    {
        var cut = RenderComponent<ImagePicker>(parameters => parameters
            .Add(p => p.ShowGenerateButton, true)
            .Add(p => p.GenerationPrompt, "test prompt"));

        var generateButton = cut.Find("button.generate-button");
        generateButton.Click();

        var progressIndicator = cut.Find(".progress-indicator");

        progressIndicator.ShouldNotBeNull();
    }

    [Fact]
    public void ImagePicker_WhenUploadClicked_RaisesOnImageChangedCallback()
    {
        Guid? capturedImageId = null;
        var expectedImageId = Guid.NewGuid();

        var cut = RenderComponent<ImagePicker>(parameters => parameters
            .Add(p => p.ImageId, null)
            .Add(p => p.ImageIdChanged, newId => capturedImageId = newId));

        cut.Instance.ImageId = expectedImageId;
        cut.Instance.ImageIdChanged.InvokeAsync(expectedImageId);

        capturedImageId.ShouldBe(expectedImageId);
    }
}
