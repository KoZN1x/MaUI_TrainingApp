using System.Windows.Input;

namespace MauiTrainApp.Controls;

// A pill-shaped tag: a single Label with a native rounded background, so a list row pays for
// one view per chip instead of a container and a label inside it.
public sealed class TagChip : Label
{
    public static readonly BindableProperty CommandProperty =
        BindableProperty.Create(nameof(Command), typeof(ICommand), typeof(TagChip), propertyChanged: OnCommandChanged);

    public static readonly BindableProperty CommandParameterProperty =
        BindableProperty.Create(nameof(CommandParameter), typeof(object), typeof(TagChip), propertyChanged: OnCommandParameterChanged);

    public static readonly BindableProperty KindProperty =
        BindableProperty.Create(nameof(Kind), typeof(TagChipKind), typeof(TagChip), TagChipKind.Neutral, propertyChanged: OnKindChanged);

    private Color _fill = TagChipPalette.For(TagChipKind.Neutral).Fill;
    private Color _stroke = Colors.Transparent;

    private TapGestureRecognizer? _tap;

    public TagChip()
    {
        FontSize = 11;
        // One more than the old Border padding, which also inset the text by its 1-unit stroke.
        Padding = new Thickness(10, 5);
        HorizontalOptions = LayoutOptions.Start;

        ApplyKind();
    }

    public ICommand? Command
    {
        get => (ICommand?)GetValue(CommandProperty);
        set => SetValue(CommandProperty, value);
    }

    public object? CommandParameter
    {
        get => GetValue(CommandParameterProperty);
        set => SetValue(CommandParameterProperty, value);
    }

    public TagChipKind Kind
    {
        get => (TagChipKind)GetValue(KindProperty);
        set => SetValue(KindProperty, value);
    }

    protected override void OnHandlerChanged()
    {
        base.OnHandlerChanged();

        RoundedBackground.Apply(this, _fill, _stroke, 999);
    }

    private static void OnCommandChanged(BindableObject bindable, object oldValue, object newValue)
    {
        var chip = (TagChip)bindable;

        // Only an interactive chip carries a gesture recognizer.
        if (chip._tap is null && newValue is not null)
        {
            chip._tap = new TapGestureRecognizer { CommandParameter = chip.CommandParameter };
            chip.GestureRecognizers.Add(chip._tap);
        }

        if (chip._tap is not null)
        {
            chip._tap.Command = (ICommand?)newValue;
        }
    }

    private static void OnCommandParameterChanged(BindableObject bindable, object oldValue, object newValue)
    {
        var chip = (TagChip)bindable;

        if (chip._tap is not null)
        {
            chip._tap.CommandParameter = newValue;
        }
    }

    private static void OnKindChanged(BindableObject bindable, object oldValue, object newValue)
    {
        ((TagChip)bindable).ApplyKind();
    }

    private void ApplyKind()
    {
        (_fill, _stroke, var text) = TagChipPalette.For(Kind);

        TextColor = text;

        RoundedBackground.Apply(this, _fill, _stroke, 999);
    }
}
