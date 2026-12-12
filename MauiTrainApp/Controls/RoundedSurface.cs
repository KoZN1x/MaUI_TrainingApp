namespace MauiTrainApp.Controls;

// A rounded, filled Grid for virtualized list rows. Being the Grid itself, and painting its
// rounded background natively instead of wrapping content in a Border, keeps a row to as few
// views as possible: every view in a row is bound and measured again each time the list
// recycles that row. Keep content inside the padding: nothing is clipped to the corners.
public class RoundedSurface : Grid
{
    public static readonly BindableProperty FillColorProperty =
        BindableProperty.Create(nameof(FillColor), typeof(Color), typeof(RoundedSurface), Colors.Transparent, propertyChanged: OnAppearanceChanged);

    public static readonly BindableProperty StrokeColorProperty =
        BindableProperty.Create(nameof(StrokeColor), typeof(Color), typeof(RoundedSurface), Colors.Transparent, propertyChanged: OnAppearanceChanged);

    public static readonly BindableProperty CornerRadiusProperty =
        BindableProperty.Create(nameof(CornerRadius), typeof(double), typeof(RoundedSurface), 0d, propertyChanged: OnAppearanceChanged);

    public Color FillColor
    {
        get => (Color)GetValue(FillColorProperty);
        set => SetValue(FillColorProperty, value);
    }

    public Color StrokeColor
    {
        get => (Color)GetValue(StrokeColorProperty);
        set => SetValue(StrokeColorProperty, value);
    }

    public double CornerRadius
    {
        get => (double)GetValue(CornerRadiusProperty);
        set => SetValue(CornerRadiusProperty, value);
    }

    protected override void OnHandlerChanged()
    {
        base.OnHandlerChanged();

        ApplyAppearance();
    }

    private static void OnAppearanceChanged(BindableObject bindable, object oldValue, object newValue)
    {
        ((RoundedSurface)bindable).ApplyAppearance();
    }

    private void ApplyAppearance() => RoundedBackground.Apply(this, FillColor, StrokeColor, CornerRadius);
}
