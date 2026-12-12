using System.Collections;

namespace MauiTrainApp.Controls;

// A virtualized list of card rows (ICardRow), optionally grouped (ICardGroup), with optional
// MAUI header and footer views. On Android it is a native RecyclerView whose rows are plain
// Android views (see CardListHandler): binding a recycled row there costs a fraction of a
// millisecond, where a MAUI CollectionView row costs milliseconds and a lot of garbage.
public sealed class CardList : View
{
    public static readonly BindableProperty ItemsSourceProperty =
        BindableProperty.Create(nameof(ItemsSource), typeof(IEnumerable), typeof(CardList));

    public static readonly BindableProperty IsGroupedProperty =
        BindableProperty.Create(nameof(IsGrouped), typeof(bool), typeof(CardList), false);

    public static readonly BindableProperty HeaderProperty =
        BindableProperty.Create(nameof(Header), typeof(View), typeof(CardList), propertyChanged: OnChildViewChanged);

    public static readonly BindableProperty FooterProperty =
        BindableProperty.Create(nameof(Footer), typeof(View), typeof(CardList), propertyChanged: OnChildViewChanged);

    public event EventHandler<CardTappedEventArgs>? ItemTapped;

    public IEnumerable? ItemsSource
    {
        get => (IEnumerable?)GetValue(ItemsSourceProperty);
        set => SetValue(ItemsSourceProperty, value);
    }

    public bool IsGrouped
    {
        get => (bool)GetValue(IsGroupedProperty);
        set => SetValue(IsGroupedProperty, value);
    }

    public View? Header
    {
        get => (View?)GetValue(HeaderProperty);
        set => SetValue(HeaderProperty, value);
    }

    public View? Footer
    {
        get => (View?)GetValue(FooterProperty);
        set => SetValue(FooterProperty, value);
    }

    internal void RaiseItemTapped(object item) => ItemTapped?.Invoke(this, new CardTappedEventArgs(item));

    // The header and footer are logical children, so they inherit the list's binding context.
    private static void OnChildViewChanged(BindableObject bindable, object oldValue, object newValue)
    {
        var list = (CardList)bindable;

        if (oldValue is View oldView)
        {
            list.RemoveLogicalChild(oldView);
        }

        if (newValue is View newView)
        {
            list.AddLogicalChild(newView);
        }
    }
}

public sealed class CardTappedEventArgs(object item) : EventArgs
{
    public object Item { get; } = item;
}
