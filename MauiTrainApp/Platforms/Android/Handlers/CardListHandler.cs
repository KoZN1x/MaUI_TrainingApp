using Android.Content;
using Android.Graphics.Drawables;
using Android.Util;
using Android.Views;
using Android.Widget;
using AndroidX.RecyclerView.Widget;
using MauiTrainApp.Controls;
using MauiTrainApp.ViewModels.Items;
using Microsoft.Maui.Handlers;
using Microsoft.Maui.Platform;
using AColor = Android.Graphics.Color;
using ARect = Android.Graphics.Rect;
using AView = Android.Views.View;

namespace MauiTrainApp.Handlers;

// The Android side of CardList: a RecyclerView whose rows are plain Android views built in
// code. Binding a recycled row sets a few TextView texts and colors, with no MAUI binding,
// handler mapping or cross-platform measure, so a fast fling binds rows without dropping frames.
public sealed class CardListHandler : ViewHandler<CardList, RecyclerView>
{
    public static readonly IPropertyMapper<CardList, CardListHandler> Mapper =
        new PropertyMapper<CardList, CardListHandler>(ViewMapper)
        {
            [nameof(CardList.ItemsSource)] = MapEntries,
            [nameof(CardList.IsGrouped)] = MapEntries,
            [nameof(CardList.Header)] = MapEntries,
            [nameof(CardList.Footer)] = MapEntries
        };

    private CardListAdapter? _adapter;

    public CardListHandler()
        : base(Mapper)
    {
    }

    protected override RecyclerView CreatePlatformView()
    {
        var style = new CardStyle(Context);
        var list = new RecyclerView(Context);

        list.SetLayoutManager(new LinearLayoutManager(Context));
        list.SetItemAnimator(null);
        list.AddItemDecoration(new SpacingDecoration(style.Dp(8)));

        // MAUI layouts do not clip their children on Android, so rows scrolled past the list's
        // top would draw over the views above it. A rectangular outline clip is cheap.
        list.OutlineProvider = ViewOutlineProvider.Bounds;
        list.ClipToOutline = true;

        _adapter = new CardListAdapter(style, MauiContext!, item => VirtualView?.RaiseItemTapped(item));
        list.SetAdapter(_adapter);

        return list;
    }

    protected override void DisconnectHandler(RecyclerView platformView)
    {
        platformView.SetAdapter(null);
        _adapter = null;

        base.DisconnectHandler(platformView);
    }

    private static void MapEntries(CardListHandler handler, CardList list)
    {
        handler._adapter?.SetEntries(list);
    }
}

internal sealed class CardListAdapter : RecyclerView.Adapter
{
    private const int HeaderType = 0;
    private const int GroupType = 1;
    private const int RowType = 2;
    private const int FooterType = 3;

    private readonly CardStyle _style;
    private readonly IMauiContext _mauiContext;
    private readonly Action<object> _tapped;
    private readonly List<(int Type, object Item)> _entries = [];

    public CardListAdapter(CardStyle style, IMauiContext mauiContext, Action<object> tapped)
    {
        _style = style;
        _mauiContext = mauiContext;
        _tapped = tapped;
    }

    public override int ItemCount => _entries.Count;

    public void SetEntries(CardList list)
    {
        _entries.Clear();

        if (list.Header is { } header)
        {
            _entries.Add((HeaderType, header));
        }

        foreach (var item in list.ItemsSource ?? Array.Empty<object>())
        {
            if (list.IsGrouped && item is ICardGroup group)
            {
                _entries.Add((GroupType, group));

                foreach (var row in group)
                {
                    if (row is ICardRow)
                    {
                        _entries.Add((RowType, row));
                    }
                }
            }
            else if (item is ICardRow)
            {
                _entries.Add((RowType, item));
            }
        }

        if (list.Footer is { } footer)
        {
            _entries.Add((FooterType, footer));
        }

        NotifyDataSetChanged();
    }

    public override int GetItemViewType(int position) => _entries[position].Type;

    public override RecyclerView.ViewHolder OnCreateViewHolder(ViewGroup parent, int viewType) => viewType switch
    {
        RowType => RowHolder.Create(_style, _tapped),
        GroupType => GroupHolder.Create(_style),
        _ => ContentHolder.Create(_style.Context)
    };

    public override void OnBindViewHolder(RecyclerView.ViewHolder holder, int position)
    {
        var item = _entries[position].Item;

        switch (holder)
        {
            case RowHolder row:
                row.Bind((ICardRow)item);
                break;

            case GroupHolder group:
                group.Bind((ICardGroup)item);
                break;

            case ContentHolder content:
                content.Bind(((IView)item).ToPlatform(_mauiContext));
                break;
        }
    }
}

// Colors and sizes of the card list, read once from the app's MAUI resources.
internal sealed class CardStyle
{
    private readonly Dictionary<TagChipKind, (AColor Fill, AColor Stroke, AColor Text)> _chips = [];

    public CardStyle(Context context)
    {
        Context = context;
        Surface = Resource("Surface");
        TextPrimary = Resource("TextPrimary");
        Muted = Resource("Neutral500");
    }

    public Context Context { get; }

    public AColor Surface { get; }

    public AColor TextPrimary { get; }

    public AColor Muted { get; }

    public int Dp(double value) => (int)Math.Round(Context.ToPixels(value));

    public TextView Text(float sizeSp, AColor color)
    {
        var text = new TextView(Context);

        text.SetTextSize(ComplexUnitType.Sp, sizeSp);
        text.SetTextColor(color);

        return text;
    }

    public (AColor Fill, AColor Stroke, AColor Text) Chip(TagChipKind kind)
    {
        if (!_chips.TryGetValue(kind, out var colors))
        {
            var (fill, stroke, text) = TagChipPalette.For(kind);

            colors = (fill.ToPlatform(), stroke.ToPlatform(), text.ToPlatform());
            _chips[kind] = colors;
        }

        return colors;
    }

    private static AColor Resource(string key)
    {
        var color = Microsoft.Maui.Controls.Application.Current?.Resources.TryGetValue(key, out var value) == true && value is Color resource
            ? resource
            : Colors.White;

        return color.ToPlatform();
    }
}

// Leading caption | title over subtitle | tag chip: the look of the former MAUI row templates.
internal sealed class RowHolder : RecyclerView.ViewHolder
{
    private readonly CardStyle _style;
    private readonly TextView _leading;
    private readonly TextView _title;
    private readonly TextView _subtitle;
    private readonly TextView _chip;
    private readonly GradientDrawable _chipBackground;

    private ICardRow? _row;

    private RowHolder(AView root, CardStyle style, TextView leading, TextView title, TextView subtitle, TextView chip, GradientDrawable chipBackground)
        : base(root)
    {
        _style = style;
        _leading = leading;
        _title = title;
        _subtitle = subtitle;
        _chip = chip;
        _chipBackground = chipBackground;
    }

    public static RowHolder Create(CardStyle style, Action<object> tapped)
    {
        var context = style.Context;
        var padding = style.Dp(15);

        var background = new GradientDrawable();
        background.SetColor(style.Surface);
        background.SetCornerRadius(style.Dp(12));

        var root = new LinearLayout(context)
        {
            Orientation = Orientation.Horizontal,
            LayoutParameters = new RecyclerView.LayoutParams(ViewGroup.LayoutParams.MatchParent, ViewGroup.LayoutParams.WrapContent),
            Background = background
        };
        root.SetGravity(GravityFlags.CenterVertical);
        root.SetPadding(padding, padding, padding, padding);

        var leading = style.Text(12, style.Muted);
        leading.Gravity = GravityFlags.Center;
        root.AddView(leading, new LinearLayout.LayoutParams(style.Dp(44), ViewGroup.LayoutParams.WrapContent) { MarginEnd = style.Dp(11) });

        var column = new LinearLayout(context) { Orientation = Orientation.Vertical };
        var title = style.Text(15, style.TextPrimary);
        var subtitle = style.Text(12, style.Muted);
        column.AddView(title, new LinearLayout.LayoutParams(ViewGroup.LayoutParams.MatchParent, ViewGroup.LayoutParams.WrapContent));
        column.AddView(subtitle, new LinearLayout.LayoutParams(ViewGroup.LayoutParams.MatchParent, ViewGroup.LayoutParams.WrapContent) { TopMargin = style.Dp(3) });
        root.AddView(column, new LinearLayout.LayoutParams(0, ViewGroup.LayoutParams.WrapContent, 1f));

        var chipBackground = new GradientDrawable();
        chipBackground.SetCornerRadius(style.Dp(999));

        var chip = style.Text(11, style.TextPrimary);
        chip.Background = chipBackground;
        chip.SetPadding(style.Dp(10), style.Dp(5), style.Dp(10), style.Dp(5));
        root.AddView(chip, new LinearLayout.LayoutParams(ViewGroup.LayoutParams.WrapContent, ViewGroup.LayoutParams.WrapContent) { MarginStart = style.Dp(8) });

        var holder = new RowHolder(root, style, leading, title, subtitle, chip, chipBackground);

        root.Click += (_, _) =>
        {
            if (holder._row is { } row)
            {
                tapped(row);
            }
        };

        return holder;
    }

    public void Bind(ICardRow row)
    {
        _row = row;

        _leading.Visibility = row.LeadingText is null ? ViewStates.Gone : ViewStates.Visible;
        _leading.Text = row.LeadingText;
        _title.Text = row.Title;
        _subtitle.Text = row.Subtitle;
        _chip.Text = row.ChipText;

        var (fill, stroke, text) = _style.Chip(row.ChipKind);
        _chipBackground.SetColor(fill);
        _chipBackground.SetStroke(stroke.A == 0 ? 0 : _style.Dp(1), stroke);
        _chip.SetTextColor(text);
    }
}

// Month caption on the left, month summary on the right, as the former group header template.
internal sealed class GroupHolder : RecyclerView.ViewHolder
{
    private readonly TextView _title;
    private readonly TextView _summary;

    private GroupHolder(AView root, TextView title, TextView summary)
        : base(root)
    {
        _title = title;
        _summary = summary;
    }

    public static GroupHolder Create(CardStyle style)
    {
        var root = new LinearLayout(style.Context)
        {
            Orientation = Orientation.Horizontal,
            LayoutParameters = new RecyclerView.LayoutParams(ViewGroup.LayoutParams.MatchParent, ViewGroup.LayoutParams.WrapContent)
        };
        root.SetPadding(0, style.Dp(17), 0, style.Dp(8));

        var title = style.Text(12, style.Muted);
        title.SetAllCaps(true);
        // MAUI CharacterSpacing 1.2 of the SectionCaption style, in em as MAUI converts it.
        title.LetterSpacing = 1.2f * 0.0624f;
        root.AddView(title, new LinearLayout.LayoutParams(0, ViewGroup.LayoutParams.WrapContent, 1f));

        var summary = style.Text(12, style.Muted);
        root.AddView(summary, new LinearLayout.LayoutParams(ViewGroup.LayoutParams.WrapContent, ViewGroup.LayoutParams.WrapContent));

        return new GroupHolder(root, title, summary);
    }

    public void Bind(ICardGroup group)
    {
        _title.Text = group.Title;
        _summary.Text = group.SummaryText;
    }
}

// Hosts a MAUI header or footer view inside the native list.
internal sealed class ContentHolder : RecyclerView.ViewHolder
{
    private readonly FrameLayout _frame;

    private ContentHolder(FrameLayout frame)
        : base(frame)
    {
        _frame = frame;
    }

    public static ContentHolder Create(Context context)
    {
        var frame = new FrameLayout(context)
        {
            LayoutParameters = new RecyclerView.LayoutParams(ViewGroup.LayoutParams.MatchParent, ViewGroup.LayoutParams.WrapContent)
        };

        return new ContentHolder(frame);
    }

    public void Bind(AView content)
    {
        if (content.Parent == _frame)
        {
            return;
        }

        (content.Parent as ViewGroup)?.RemoveView(content);

        _frame.RemoveAllViews();
        _frame.AddView(content, new FrameLayout.LayoutParams(ViewGroup.LayoutParams.MatchParent, ViewGroup.LayoutParams.WrapContent));
    }
}

// The gap between entries, as the former CollectionView's ItemSpacing.
internal sealed class SpacingDecoration : RecyclerView.ItemDecoration
{
    private readonly int _spacing;

    public SpacingDecoration(int spacing)
    {
        _spacing = spacing;
    }

    public override void GetItemOffsets(ARect outRect, AView view, RecyclerView parent, RecyclerView.State state)
    {
        var position = parent.GetChildAdapterPosition(view);
        var count = parent.GetAdapter()?.ItemCount ?? 0;

        outRect.Set(0, 0, 0, position >= 0 && position < count - 1 ? _spacing : 0);
    }
}
