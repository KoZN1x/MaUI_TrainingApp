using MauiTrainApp.Formatting;
using MauiTrainApp.Tests.Common;

namespace MauiTrainApp.Tests.Presentation;

public class PluralTests
{
    [Theory]
    [InlineData(1, "1 упражнение", "1 подход", "1 тренировка")]
    [InlineData(2, "2 упражнения", "2 подхода", "2 тренировки")]
    [InlineData(5, "5 упражнений", "5 подходов", "5 тренировок")]
    [InlineData(11, "11 упражнений", "11 подходов", "11 тренировок")]
    [InlineData(0, "0 упражнений", "0 подходов", "0 тренировок")]
    [InlineData(12, "12 упражнений", "12 подходов", "12 тренировок")]
    [InlineData(13, "13 упражнений", "13 подходов", "13 тренировок")]
    [InlineData(14, "14 упражнений", "14 подходов", "14 тренировок")]
    [InlineData(111, "111 упражнений", "111 подходов", "111 тренировок")]
    [InlineData(112, "112 упражнений", "112 подходов", "112 тренировок")]
    [InlineData(21, "21 упражнение", "21 подход", "21 тренировка")]
    [InlineData(22, "22 упражнения", "22 подхода", "22 тренировки")]
    [InlineData(25, "25 упражнений", "25 подходов", "25 тренировок")]
    public void Russian_ChoosesForm(int count, string exercises, string sets, string workouts)
    {
        using var _ = UiCulture.Use("ru-RU");

        Assert.Equal(exercises, Plural.Exercises(count));
        Assert.Equal(sets, Plural.WorkingSets(count));
        Assert.Equal(workouts, Plural.Workouts(count));
    }

    [Theory]
    [InlineData(0, "0 exercises", "0 sets", "0 workouts")]
    [InlineData(1, "1 exercise", "1 set", "1 workout")]
    [InlineData(2, "2 exercises", "2 sets", "2 workouts")]
    [InlineData(11, "11 exercises", "11 sets", "11 workouts")]
    [InlineData(21, "21 exercises", "21 sets", "21 workouts")]
    public void English_ChoosesForm(int count, string exercises, string sets, string workouts)
    {
        using var _ = UiCulture.Use("en-US");

        Assert.Equal(exercises, Plural.Exercises(count));
        Assert.Equal(sets, Plural.WorkingSets(count));
        Assert.Equal(workouts, Plural.Workouts(count));
    }
}
