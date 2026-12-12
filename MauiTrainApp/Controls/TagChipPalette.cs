namespace MauiTrainApp.Controls;

// The colors of each tag chip kind, shared by the MAUI TagChip and the native Android card list.
public static class TagChipPalette
{
    private static readonly Color AccentBackground = Color.FromArgb("#2B2741");
    private static readonly Color AccentStroke = Color.FromArgb("#5D5294");
    private static readonly Color AccentText = Color.FromArgb("#D2CEFD");
    private static readonly Color OutlineStroke = Color.FromArgb("#2E3140");
    private static readonly Color OutlineText = Color.FromArgb("#B2B6CA");
    private static readonly Color NeutralBackground = Color.FromArgb("#232532");
    private static readonly Color NeutralText = Color.FromArgb("#CFD3E5");

    public static (Color Fill, Color Stroke, Color Text) For(TagChipKind kind) => kind switch
    {
        TagChipKind.Accent => (AccentBackground, AccentStroke, AccentText),
        TagChipKind.Outline => (Colors.Transparent, OutlineStroke, OutlineText),
        _ => (NeutralBackground, Colors.Transparent, NeutralText)
    };
}
