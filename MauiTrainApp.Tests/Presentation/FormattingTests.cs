using MauiTrainApp.Formatting;

namespace MauiTrainApp.Tests.Presentation;

public class FormattingTests
{
    [Fact]
    public void WorkoutDayText_FormatsRussianDay() =>
        Assert.Equal("12 сентября", WorkoutDayText.ToText(new DateOnly(2026, 9, 12)));

    [Theory]
    [InlineData(0, "—")]
    [InlineData(90, "1 мин")]
    [InlineData(3900, "1 ч 5 мин")]
    public void DurationText_FormatsDuration(int seconds, string expected) =>
        Assert.Equal(expected, DurationText.ToText(TimeSpan.FromSeconds(seconds)));
}
