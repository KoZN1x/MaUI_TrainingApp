using System.Text.RegularExpressions;
using System.Xml.Linq;
using MauiTrainApp.Localization;
using MauiTrainApp.Tests.Common;

namespace MauiTrainApp.Tests.Presentation;

public partial class CodeKeysTests
{
    private static readonly string[] Cultures = ["ru-RU", "en-US"];

    private static readonly string[] PluralPrefixes = ["PluralExercise", "PluralWorkingSet", "PluralWorkout"];

    [GeneratedRegex(@"AppText\.(Get|GetList)\(""(\w+)""")]
    private static partial Regex CodeKey();

    [Fact]
    public void Regex_FindsGetAndGetListKeys()
    {
        var keys = CodeKey().Matches("AppText.Get(\"A\", 1) + AppText.GetList(\"B\")")
            .Select(match => match.Groups[2].Value)
            .ToList();

        Assert.Equal(["A", "B"], keys);
    }

    [Fact]
    public void EveryCodeKeyExistsInNeutralResources()
    {
        var defined = DefinedKeys();
        var missing = UsedKeys().Where(x => !defined.Contains(x.Key)).Select(x => x.Key).Distinct();

        Assert.Empty(missing);
    }

    [Fact]
    public void EveryCodeKeyResolvesInBothCultures()
    {
        foreach (var culture in Cultures)
        {
            using var _ = UiCulture.Use(culture);

            foreach (var key in UsedKeys().Select(x => x.Key).Distinct())
            {
                Assert.NotEqual(key, AppText.Get(key));
            }
        }
    }

    [Fact]
    public void ListKeys_HaveSevenWeekdaysOrTwelveMonths_InBothCultures()
    {
        var listKeys = UsedKeys().Where(x => x.IsList).Select(x => x.Key).Distinct().ToList();

        Assert.NotEmpty(listKeys);

        foreach (var culture in Cultures)
        {
            using var _ = UiCulture.Use(culture);

            foreach (var key in listKeys)
            {
                var items = AppText.GetList(key);
                var expected = key.StartsWith("Month", StringComparison.Ordinal) ? 12 : 7;

                Assert.True(items.Length == expected, $"{culture} {key}: {items.Length} items");
                Assert.All(items, item => Assert.False(string.IsNullOrWhiteSpace(item), $"{culture} {key}"));
            }
        }
    }

    [Fact]
    public void PluralKeys_ResolveInBothCultures()
    {
        foreach (var culture in Cultures)
        {
            using var _ = UiCulture.Use(culture);

            foreach (var prefix in PluralPrefixes)
            {
                foreach (var form in new[] { "One", "Few", "Many" })
                {
                    var key = prefix + form;

                    Assert.NotEqual(key, AppText.Get(key));
                    Assert.False(string.IsNullOrWhiteSpace(AppText.Get(key)), $"{culture} {key}");
                }
            }
        }
    }

    [Fact]
    public void PluralPrefixes_MatchPluralSource()
    {
        var source = File.ReadAllText(Path.Combine(
            RepositoryRoot.Path, "MauiTrainApp.Presentation", "Formatting", "Plural.cs"));
        var used = Regex.Matches(source, @"Format\(count, ""(\w+)""\)").Select(m => m.Groups[1].Value);

        Assert.Equal(PluralPrefixes.Order(), used.Order());
    }

    private static HashSet<string?> DefinedKeys() =>
        XDocument.Load(Path.Combine(
                RepositoryRoot.Path, "MauiTrainApp.Presentation", "Resources", "Strings", "AppStrings.resx"))
            .Descendants("data")
            .Select(data => (string?)data.Attribute("name"))
            .ToHashSet();

    private static List<(string Key, bool IsList)> UsedKeys()
    {
        var directory = Path.Combine(RepositoryRoot.Path, "MauiTrainApp.Presentation");
        var result = new List<(string, bool)>();

        foreach (var file in Directory.EnumerateFiles(directory, "*.cs", SearchOption.AllDirectories))
        {
            var segments = Path.GetRelativePath(directory, file).Split(Path.DirectorySeparatorChar);

            if (segments.Contains("obj") || segments.Contains("bin"))
            {
                continue;
            }

            foreach (Match match in CodeKey().Matches(File.ReadAllText(file)))
            {
                result.Add((match.Groups[2].Value, match.Groups[1].Value == "GetList"));
            }
        }

        return result;
    }
}
