using System.Globalization;
using System.Resources;
using MauiTrainApp.Domain.Exceptions;
using MauiTrainApp.Domain.Localization;
using MauiTrainApp.Tests.Common;
using Xunit;

namespace MauiTrainApp.Tests.Domain;

public class ErrorMessagesTests
{
    [Fact]
    public void EveryErrorCode_HasNeutralAndRussianText()
    {
        var codes = typeof(ErrorCodes)
            .GetFields(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static)
            .Where(field => field.IsLiteral && field.FieldType == typeof(string))
            .Select(field => (string)field.GetRawConstantValue()!)
            .ToList();

        Assert.NotEmpty(codes);

        var manager = new ResourceManager("MauiTrainApp.Domain.Resources.ErrorMessages", typeof(ErrorCodes).Assembly);
        var russian = manager.GetResourceSet(CultureInfo.GetCultureInfo("ru"), createIfNotExists: true, tryParents: false);

        Assert.NotNull(russian);

        foreach (var code in codes)
        {
            Assert.NotEqual(code, ErrorMessages.Format(code, new object?[4], CultureInfo.InvariantCulture));
            Assert.NotNull(russian.GetString(code));
        }
    }

    [Fact]
    public void UserMessage_FollowsUiCulture()
    {
        var exception = new ValidationException(new InvariantException(ErrorCodes.ExerciseNameEmpty));

        Assert.Equal("Exercise name couldn't be empty", exception.Message);

        using (UiCulture.Use("ru-RU"))
        {
            Assert.Equal("Введите название упражнения.", exception.UserMessage);
        }

        using (UiCulture.Use("en-US"))
        {
            Assert.Equal("Exercise name couldn't be empty", exception.UserMessage);
        }
    }

    [Fact]
    public void Arguments_AreFormattedIntoUserMessage()
    {
        var exception = new ValidationException(new InvariantException(ErrorCodes.ExerciseAlreadyExists, "Жим {узкий}"));

        using (UiCulture.Use("ru-RU"))
        {
            Assert.Equal("Упражнение «Жим {узкий}» уже есть в каталоге.", exception.UserMessage);
        }
    }
}
