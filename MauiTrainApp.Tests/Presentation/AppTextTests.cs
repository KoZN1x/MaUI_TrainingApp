using MauiTrainApp.Localization;
using MauiTrainApp.Tests.Common;

namespace MauiTrainApp.Tests.Presentation;

public class AppTextTests
{
    [Fact]
    public void RussianUiCulture_ResolvesRussianText()
    {
        using var _ = UiCulture.Use("ru-RU");

        Assert.Equal("Удалить", AppText.DeleteAction);
    }

    [Fact]
    public void EnglishUiCulture_ResolvesNeutralText()
    {
        using var _ = UiCulture.Use("en-US");

        Assert.Equal("Delete", AppText.DeleteAction);
    }
}
