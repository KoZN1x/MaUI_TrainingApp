using MauiTrainApp.Localization;
using MauiTrainApp.Tests.Common;
using MauiTrainApp.ViewModels;

namespace MauiTrainApp.Tests.Presentation;

public class SettingsViewModelTests
{
    [Fact]
    public async Task Appearing_SelectsStoredLanguage()
    {
        await using var harness = await ViewModelHarness.CreateAsync();
        var vm = harness.Create<SettingsViewModel>();
        harness.Settings.Language = AppLanguage.English;

        await vm.AppearingAsync();

        Assert.Equal([AppLanguage.English], vm.Languages.Where(x => x.IsSelected).Select(x => x.Language));
    }

    [Fact]
    public async Task SelectLanguage_StoresChoice_AndAppliesOnce()
    {
        using var _ = UiCulture.Use("en-US");
        await using var harness = await ViewModelHarness.CreateAsync();
        var vm = harness.Create<SettingsViewModel>();
        var russian = vm.Languages.Single(x => x.Language == AppLanguage.Russian);

        vm.SelectLanguageCommand.Execute(russian);

        Assert.Equal(AppLanguage.Russian, harness.Settings.Language);
        Assert.Equal([AppLanguage.Russian], harness.Languages.Applied);
        Assert.Equal([AppLanguage.Russian], vm.Languages.Where(x => x.IsSelected).Select(x => x.Language));
    }

    [Fact]
    public async Task SelectLanguage_ResolvingToCurrentCulture_StoresButDoesNotRebuild()
    {
        using var _ = UiCulture.Use("ru-RU");
        await using var harness = await ViewModelHarness.CreateAsync();
        var vm = harness.Create<SettingsViewModel>();
        var russian = vm.Languages.Single(x => x.Language == AppLanguage.Russian);

        vm.SelectLanguageCommand.Execute(russian);

        Assert.Equal(AppLanguage.Russian, harness.Settings.Language);
        Assert.Empty(harness.Languages.Applied);
        Assert.Equal([AppLanguage.Russian], vm.Languages.Where(x => x.IsSelected).Select(x => x.Language));
    }

    [Fact]
    public async Task SelectCurrentLanguage_DoesNothing()
    {
        await using var harness = await ViewModelHarness.CreateAsync();
        harness.Settings.Language = AppLanguage.English;
        var vm = harness.Create<SettingsViewModel>();

        vm.SelectLanguageCommand.Execute(vm.Languages.Single(x => x.Language == AppLanguage.English));

        Assert.Empty(harness.Languages.Applied);
    }

    [Theory]
    [InlineData("en-US", "System")]
    [InlineData("ru-RU", "Как в системе")]
    public async Task Titles_AreEndonymsExceptSystem(string culture, string systemTitle)
    {
        using var _ = UiCulture.Use(culture);
        await using var harness = await ViewModelHarness.CreateAsync();

        var vm = harness.Create<SettingsViewModel>();

        Assert.Equal([systemTitle, "Русский", "English"], vm.Languages.Select(x => x.Title));
    }
}
