using System.Text.RegularExpressions;
using System.Xml.Linq;
using MauiTrainApp.Tests.Common;

namespace MauiTrainApp.Tests.Presentation;

public partial class XamlKeysTests
{
    [GeneratedRegex(@"\{loc:Tr\s+(?:Key=)?(\w+)\s*\}")]
    private static partial Regex TrKey();

    [Fact]
    public void Regex_FindsPositionalAndNamedKeys()
    {
        var keys = TrKey().Matches("Text=\"{loc:Tr TodayTitle}\" Title=\"{loc:Tr Key=CommonCancel }\"")
            .Select(match => match.Groups[1].Value)
            .ToList();

        Assert.Equal(["TodayTitle", "CommonCancel"], keys);
    }

    [Fact]
    public void EveryXamlKeyExistsInNeutralResources()
    {
        var neutralPath = Path.Combine(
            RepositoryRoot.Path, "MauiTrainApp.Presentation", "Resources", "Strings", "AppStrings.resx");
        var defined = XDocument.Load(neutralPath)
            .Descendants("data")
            .Select(data => (string?)data.Attribute("name"))
            .ToHashSet();

        var clientDirectory = Path.Combine(RepositoryRoot.Path, "MauiTrainApp");
        var missing = new List<string>();

        foreach (var file in Directory.EnumerateFiles(clientDirectory, "*.xaml", SearchOption.AllDirectories))
        {
            var relative = Path.GetRelativePath(clientDirectory, file);
            var segments = relative.Split(Path.DirectorySeparatorChar);

            if (segments.Contains("obj") || segments.Contains("bin"))
            {
                continue;
            }

            foreach (Match match in TrKey().Matches(File.ReadAllText(file)))
            {
                if (!defined.Contains(match.Groups[1].Value))
                {
                    missing.Add($"{relative}: {match.Groups[1].Value}");
                }
            }
        }

        Assert.Empty(missing);
    }
}
