using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;

namespace SastrugiUI.Controls;

/// <summary>Dashboard metric card with value, delta, and optional sparkline content.</summary>
public class SastrugiKpiTile : TemplatedControl
{
    public const string SparklinePartName = "PART_SparklinePresenter";

    public static readonly StyledProperty<string?> LabelProperty =
        AvaloniaProperty.Register<SastrugiKpiTile, string?>(nameof(Label));

    public static readonly StyledProperty<object?> ValueProperty =
        AvaloniaProperty.Register<SastrugiKpiTile, object?>(nameof(Value));

    public static readonly StyledProperty<IDataTemplate?> ValueTemplateProperty =
        AvaloniaProperty.Register<SastrugiKpiTile, IDataTemplate?>(nameof(ValueTemplate));

    public static readonly StyledProperty<string?> DeltaProperty =
        AvaloniaProperty.Register<SastrugiKpiTile, string?>(nameof(Delta));

    public static readonly StyledProperty<SastrugiKpiDeltaTrend> DeltaTrendProperty =
        AvaloniaProperty.Register<SastrugiKpiTile, SastrugiKpiDeltaTrend>(nameof(DeltaTrend));

    public static readonly StyledProperty<object?> SparklineContentProperty =
        AvaloniaProperty.Register<SastrugiKpiTile, object?>(nameof(SparklineContent));

    public static readonly StyledProperty<IDataTemplate?> SparklineTemplateProperty =
        AvaloniaProperty.Register<SastrugiKpiTile, IDataTemplate?>(nameof(SparklineTemplate));

    static SastrugiKpiTile()
    {
        DeltaTrendProperty.Changed.AddClassHandler<SastrugiKpiTile>((tile, _) => tile.SyncDeltaTrendClass());
    }

    public SastrugiKpiTile()
    {
        Classes.Add("sastrugi");
        Classes.Add("sastrugi-kpi-tile");
    }

    public string? Label
    {
        get => GetValue(LabelProperty);
        set => SetValue(LabelProperty, value);
    }

    public object? Value
    {
        get => GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }

    public IDataTemplate? ValueTemplate
    {
        get => GetValue(ValueTemplateProperty);
        set => SetValue(ValueTemplateProperty, value);
    }

    public string? Delta
    {
        get => GetValue(DeltaProperty);
        set => SetValue(DeltaProperty, value);
    }

    public SastrugiKpiDeltaTrend DeltaTrend
    {
        get => GetValue(DeltaTrendProperty);
        set => SetValue(DeltaTrendProperty, value);
    }

    public object? SparklineContent
    {
        get => GetValue(SparklineContentProperty);
        set => SetValue(SparklineContentProperty, value);
    }

    public IDataTemplate? SparklineTemplate
    {
        get => GetValue(SparklineTemplateProperty);
        set => SetValue(SparklineTemplateProperty, value);
    }

    private void SyncDeltaTrendClass()
    {
        Classes.Set("sastrugi-kpi-tile-delta-positive", DeltaTrend == SastrugiKpiDeltaTrend.Positive);
        Classes.Set("sastrugi-kpi-tile-delta-negative", DeltaTrend == SastrugiKpiDeltaTrend.Negative);
        Classes.Set("sastrugi-kpi-tile-delta-neutral", DeltaTrend == SastrugiKpiDeltaTrend.Neutral);
    }
}
