using System.Text.RegularExpressions;
using System.Xml.Linq;
using Xunit;

namespace MauiTrainApp.Tests.Common;

public class ResourceFilesTests
{
    private static readonly Regex Placeholder = new(@"\{(\d+)(?:[,:][^}]*)?\}", RegexOptions.Compiled);

    // Every X.resx under the repository (bin/obj excluded) must have X.ru.resx with the same key set,
    // and no value may be empty.
    [Fact]
    public void EveryNeutralResourceHasARussianTwinWithTheSameKeys()
    {
        var pairs = NeutralFiles().ToList();

        Assert.NotEmpty(pairs);

        foreach (var neutralPath in pairs)
        {
            var russianPath = RussianPath(neutralPath);

            Assert.True(File.Exists(russianPath), $"Missing Russian twin for {neutralPath}");

            var neutral = Read(neutralPath);
            var russian = Read(russianPath);

            Assert.Equal(neutral.Keys.Order(), russian.Keys.Order());
            Assert.All(neutral, pair => Assert.False(string.IsNullOrWhiteSpace(pair.Value), $"{neutralPath}: {pair.Key} is empty"));
            Assert.All(russian, pair => Assert.False(string.IsNullOrWhiteSpace(pair.Value), $"{russianPath}: {pair.Key} is empty"));
        }
    }

    // For each key: ru placeholder indices are a subset of en placeholder indices; both templates pass
    // string.Format(template, new object[maxEnIndex + 1]) without FormatException.
    [Fact]
    public void Templates_FormatWithTheirArguments()
    {
        foreach (var neutralPath in NeutralFiles())
        {
            var neutral = Read(neutralPath);
            var russian = Read(RussianPath(neutralPath));

            foreach (var (key, template) in neutral)
            {
                var neutralIndices = Indices(template);
                var russianIndices = Indices(russian[key]);

                Assert.True(russianIndices.IsSubsetOf(neutralIndices), $"{neutralPath}: {key} ru uses a placeholder missing in en");

                var arguments = new object?[neutralIndices.Count == 0 ? 1 : neutralIndices.Max() + 1];

                _ = string.Format(template, arguments);
                _ = string.Format(russian[key], arguments);
            }
        }
    }

    private static IEnumerable<string> NeutralFiles() =>
        Directory.EnumerateFiles(RepositoryRoot.Path, "*.resx", SearchOption.AllDirectories)
            .Where(path => !path.Split(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)
                .Any(part => part is "bin" or "obj" or ".git" or "node_modules"))
            .Where(path => !Path.GetFileNameWithoutExtension(path).Contains('.'));

    private static string RussianPath(string neutralPath) =>
        Path.Combine(Path.GetDirectoryName(neutralPath)!, Path.GetFileNameWithoutExtension(neutralPath) + ".ru.resx");

    private static Dictionary<string, string> Read(string path) =>
        XDocument.Load(path).Root!.Elements("data")
            .ToDictionary(x => (string)x.Attribute("name")!, x => (string?)x.Element("value") ?? string.Empty);

    private static HashSet<int> Indices(string template) =>
        Placeholder.Matches(template.Replace("{{", "").Replace("}}", "")).Select(m => int.Parse(m.Groups[1].Value)).ToHashSet();
}
