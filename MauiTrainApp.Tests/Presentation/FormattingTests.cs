using System.Globalization;
using MauiTrainApp.Domain.Enums;
using MauiTrainApp.Domain.ValueObjects;
using MauiTrainApp.Formatting;
using MauiTrainApp.Tests.Common;

namespace MauiTrainApp.Tests.Presentation;

public class FormattingTests
{
    private static readonly DateOnly Saturday = new(2026, 9, 12);

    [Fact]
    public void WorkoutDayText_Russian()
    {
        using var _ = UiCulture.Use("ru-RU");

        Assert.Equal("12 сентября", WorkoutDayText.ToText(Saturday));
        Assert.Equal("12 сен", WorkoutDayText.ToShortText(Saturday));
        Assert.Equal("сб", WorkoutDayText.ToWeekday(Saturday));
        Assert.Equal("Сентябрь 2026", WorkoutDayText.ToMonthText(Saturday));
    }

    [Fact]
    public void WorkoutDayText_English()
    {
        using var _ = UiCulture.Use("en-US");

        Assert.Equal("September 12", WorkoutDayText.ToText(Saturday));
        Assert.Equal("Sep 12", WorkoutDayText.ToShortText(Saturday));
        Assert.Equal("Sat", WorkoutDayText.ToWeekday(Saturday));
        Assert.Equal("September 2026", WorkoutDayText.ToMonthText(Saturday));
    }

    [Theory]
    [InlineData(0, "—")]
    [InlineData(45, "45 с")]
    [InlineData(90, "1 мин")]
    [InlineData(3600, "1 ч")]
    [InlineData(3900, "1 ч 5 мин")]
    public void DurationText_Russian(int seconds, string expected)
    {
        using var _ = UiCulture.Use("ru-RU");

        Assert.Equal(expected, DurationText.ToText(TimeSpan.FromSeconds(seconds)));
    }

    [Theory]
    [InlineData(0, "—")]
    [InlineData(45, "45 s")]
    [InlineData(90, "1 min")]
    [InlineData(3600, "1 h")]
    [InlineData(3900, "1 h 5 min")]
    public void DurationText_English(int seconds, string expected)
    {
        using var _ = UiCulture.Use("en-US");

        Assert.Equal(expected, DurationText.ToText(TimeSpan.FromSeconds(seconds)));
    }

    [Theory]
    [InlineData("ru-RU", 0, "0 кг")]
    [InlineData("ru-RU", 999.4, "999 кг")]
    [InlineData("ru-RU", 12500, "12,5 т")]
    [InlineData("en-US", 0, "0 kg")]
    [InlineData("en-US", 999.4, "999 kg")]
    [InlineData("en-US", 12500, "12.5 t")]
    public void VolumeText_UsesUnitOfUiCulture(string culture, double volume, string expected)
    {
        using var _ = UiCulture.Use(culture);
        var previous = CultureInfo.CurrentCulture;
        CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo(culture);

        try
        {
            Assert.Equal(expected, VolumeText.ToText(volume));
        }
        finally
        {
            CultureInfo.CurrentCulture = previous;
        }
    }

    [Theory]
    [InlineData("ru-RU", "Грудь", "Спина", "Ноги", "Плечи", "Руки", "Корпус", "Другое")]
    [InlineData("en-US", "Chest", "Back", "Legs", "Shoulders", "Arms", "Core", "Other")]
    public void MuscleGroupText_ByCulture(string culture, params string[] expected)
    {
        using var _ = UiCulture.Use(culture);
        MuscleGroup[] groups =
        [
            MuscleGroup.Chest, MuscleGroup.Back, MuscleGroup.Legs, MuscleGroup.Shoulders,
            MuscleGroup.Arms, MuscleGroup.Core, MuscleGroup.Other
        ];

        Assert.Equal(expected, groups.Select(MuscleGroupText.ToName));
        Assert.Equal(expected[^1], MuscleGroupText.Unknown);
    }

    [Fact]
    public void WeekDays_Russian()
    {
        using var _ = UiCulture.Use("ru-RU");

        Assert.Equal("Пн", WeekDays.ToShort(DayOfWeek.Monday));
        Assert.Equal("Вс", WeekDays.ToShort(DayOfWeek.Sunday));
        Assert.Equal("во вторник", WeekDays.ToAccusative(DayOfWeek.Tuesday));
        Assert.Equal("в среду", WeekDays.ToAccusative(DayOfWeek.Wednesday));
        Assert.Equal("Без расписания", WeekDays.Describe(WeekSchedule.From([])));
        Assert.Equal("Пн · Ср", WeekDays.Describe(WeekSchedule.From([DayOfWeek.Monday, DayOfWeek.Wednesday])));
    }

    [Fact]
    public void WeekDays_English()
    {
        using var _ = UiCulture.Use("en-US");

        Assert.Equal("Mon", WeekDays.ToShort(DayOfWeek.Monday));
        Assert.Equal("on Tuesday", WeekDays.ToAccusative(DayOfWeek.Tuesday));
        Assert.Equal("No schedule", WeekDays.Describe(WeekSchedule.From([])));
        Assert.Equal("Mon · Wed", WeekDays.Describe(WeekSchedule.From([DayOfWeek.Monday, DayOfWeek.Wednesday])));
    }

    [Theory]
    [InlineData("ru-RU", 0.256, "+26 %")]
    [InlineData("ru-RU", -0.1, "−10 %")]
    [InlineData("ru-RU", 0, "0 %")]
    [InlineData("en-US", 0.256, "+26%")]
    [InlineData("en-US", -0.1, "−10%")]
    [InlineData("en-US", 0, "0%")]
    public void PercentText_UsesCultureFormat(string culture, double ratio, string expected)
    {
        using var _ = UiCulture.Use(culture);

        Assert.Equal(expected, PercentText.ToText(ratio));
    }

    [Theory]
    [InlineData("ru-RU", "50 %")]
    [InlineData("en-US", "50%")]
    public void PercentText_Format_UsesCultureFormat(string culture, string expected)
    {
        using var _ = UiCulture.Use(culture);

        Assert.Equal(expected, PercentText.Format(50));
    }
}
