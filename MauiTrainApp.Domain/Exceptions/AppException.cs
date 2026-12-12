using System.Globalization;
using MauiTrainApp.Domain.Localization;

namespace MauiTrainApp.Domain.Exceptions;

public abstract class AppException : Exception
{
    protected AppException(
        string code,
        IReadOnlyList<object?> arguments,
        Exception? innerException = null,
        string? technicalMessage = null)
        : base(technicalMessage ?? ErrorMessages.Format(code, arguments, CultureInfo.InvariantCulture), innerException)
    {
        Code = code;
        Arguments = arguments;
    }

    public string Code { get; }

    public IReadOnlyList<object?> Arguments { get; }

    public string UserMessage => ErrorMessages.Format(Code, Arguments, CultureInfo.CurrentUICulture);
}
