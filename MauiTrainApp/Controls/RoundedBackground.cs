#if ANDROID
using Microsoft.Maui.Platform;
#endif

namespace MauiTrainApp.Controls;

// Paints a rounded rectangle as the native background of a view. A Border would also clip its
// content to that shape, which on Android costs a stencil clip on the GPU in every frame; a
// native background (GradientDrawable on Android) is drawn like any other background and clips
// nothing, so content must stay inside the view's padding.
internal static class RoundedBackground
{
    public static void Apply(VisualElement element, Color fill, Color stroke, double cornerRadius)
    {
#if ANDROID
        if (element.Handler?.PlatformView is not Android.Views.View view)
        {
            return;
        }

        var density = view.Context?.Resources?.DisplayMetrics?.Density ?? 1f;

        if (view.Background is not Android.Graphics.Drawables.GradientDrawable drawable)
        {
            drawable = new Android.Graphics.Drawables.GradientDrawable();
            view.Background = drawable;
        }

        drawable.SetColor(fill.ToPlatform());
        drawable.SetCornerRadius((float)cornerRadius * density);
        drawable.SetStroke(stroke == Colors.Transparent ? 0 : (int)Math.Ceiling(density), stroke.ToPlatform());
#else
        element.BackgroundColor = fill;
#endif
    }
}
