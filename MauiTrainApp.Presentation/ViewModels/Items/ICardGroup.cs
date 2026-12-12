using System.Collections;

namespace MauiTrainApp.ViewModels.Items;

// A titled group of card rows; the group itself enumerates its rows.
public interface ICardGroup : IEnumerable
{
    string Title { get; }

    string SummaryText { get; }
}
