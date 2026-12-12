using MauiTrainApp.Localization;
using MauiTrainApp.Services.Interfaces;
using Microsoft.Maui.ApplicationModel;

namespace MauiTrainApp.Services
{
    internal sealed class DialogService : IDialogService
    {
        public Task<bool> ConfirmAsync(string title, string message, string? accept = null, string? cancel = null)
        {
            return MainThread.InvokeOnMainThreadAsync(() =>
            {
                var page = Microsoft.Maui.Controls.Application.Current?.Windows.FirstOrDefault()?.Page;

                return page is null
                    ? Task.FromResult(false)
                    : page.DisplayAlertAsync(title, message, accept ?? AppText.ConfirmAccept, cancel ?? AppText.ConfirmCancel);
            });
        }
    }
}
