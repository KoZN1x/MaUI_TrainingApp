using MauiTrainApp.Controls;

namespace MauiTrainApp.ViewModels.Items;

// What a card list row shows: an optional leading caption, a title with a subtitle under it
// and a tag chip on the right. The native Android list draws rows from this shape alone.
public interface ICardRow
{
    string? LeadingText { get; }

    string Title { get; }

    string Subtitle { get; }

    string ChipText { get; }

    TagChipKind ChipKind { get; }
}
