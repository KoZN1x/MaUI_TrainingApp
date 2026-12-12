using System.Globalization;
using MauiTrainApp.Domain.Localization;

namespace MauiTrainApp.Domain.Exceptions;

public sealed class InvariantException : Exception
{
    public InvariantException(string code, params object?[] arguments)
        : base(ErrorMessages.Format(code, arguments, CultureInfo.InvariantCulture))
    {
        Code = code;
        Arguments = arguments;
    }

    public string Code { get; }

    public IReadOnlyList<object?> Arguments { get; }
}
