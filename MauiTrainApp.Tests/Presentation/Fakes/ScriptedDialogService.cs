using MauiTrainApp.Services.Interfaces;

namespace MauiTrainApp.Tests.Presentation.Fakes;

public sealed class ScriptedDialogService : IDialogService
{
    public bool Answer { get; set; } = true;

    public List<(string Title, string Message)> Asked { get; } = [];

    public Task<bool> ConfirmAsync(string title, string message, string? accept = null, string? cancel = null)
    {
        Asked.Add((title, message));

        return Task.FromResult(Answer);
    }
}
