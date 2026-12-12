using System.Windows.Input;
using Microsoft.Maui.Controls.Shapes;

namespace MauiTrainApp.Controls;

public sealed class TagChip : Border
{
    public static readonly BindableProperty TextProperty =
        BindableProperty.Create(nameof(Text), typeof(string), typeof(TagChip), string.Empty, propertyChanged: OnTextChanged);

    public static readonly BindableProperty CommandProperty =
        BindableProperty.Create(nameof(Command), typeof(ICommand), typeof(TagChip), propertyChanged: OnCommandChanged);

    public static readonly BindableProperty CommandParameterProperty =
        BindableProperty.Create(nameof(CommandParameter), typeof(object), typeof(TagChip), propertyChanged: OnCommandParameterChanged);

    public static readonly BindableProperty KindProperty =
        BindableProperty.Create(nameof(Kind), typeof(TagChipKind), typeof(TagChip), TagChipKind.Neutral, propertyChanged: OnKindChanged);

    private static readonly Color AccentBackground = Color.FromArgb("#2B2741");
    private static readonly Color AccentStroke = Color.FromArgb("#5D5294");
    private static readonly Color AccentText = Color.FromArgb("#D2CEFD");
    private static readonly Color OutlineStroke = Color.FromArgb("#2E3140");
    private static readonly Color OutlineText = Color.FromArgb("#B2B6CA");
    private static readonly Color NeutralBackground = Color.FromArgb("#232532");
    private static readonly Color NeutralText = Color.FromArgb("#CFD3E5");

    private readonly Label _label = new() { FontSize = 11 };

    private TapGestureRecognizer? _tap;

    public TagChip()
    {
        Padding = new Thickness(9, 4);
        HorizontalOptions = LayoutOptions.Start;
        StrokeShape = new RoundRectangle { CornerRadius = 999 };
        StrokeThickness = 1;
        Content = _label;

        ApplyKind();
    }

    public string Text
    {
        get => (string)GetValue(TextProperty);
        set => SetValue(TextProperty, value);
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

    private static void OnTextChanged(BindableObject bindable, object oldValue, object newValue)
    {
        ((TagChip)bindable)._label.Text = (string?)newValue;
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
        switch (Kind)
        {
            case TagChipKind.Accent:
                BackgroundColor = AccentBackground;
                Stroke = AccentStroke;
                _label.TextColor = AccentText;
                break;

            case TagChipKind.Outline:
                BackgroundColor = Colors.Transparent;
                Stroke = OutlineStroke;
                _label.TextColor = OutlineText;
                break;

            default:
                BackgroundColor = NeutralBackground;
                Stroke = Colors.Transparent;
                _label.TextColor = NeutralText;
                break;
        }
    }
}
