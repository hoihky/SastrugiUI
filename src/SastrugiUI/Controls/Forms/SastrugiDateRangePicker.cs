using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;

namespace SastrugiUI.Controls;

/// <summary>Start/end date picker with quick presets.</summary>
public class SastrugiDateRangePicker : TemplatedControl
{
    public const string PresetTodayPartName = "PART_PresetToday";
    public const string PresetWeekPartName = "PART_PresetWeek";
    public const string StartDatePartName = "PART_StartDate";
    public const string EndDatePartName = "PART_EndDate";

    public static readonly StyledProperty<DateTime?> StartDateProperty =
        AvaloniaProperty.Register<SastrugiDateRangePicker, DateTime?>(
            nameof(StartDate),
            defaultBindingMode: global::Avalonia.Data.BindingMode.TwoWay);

    public static readonly StyledProperty<DateTime?> EndDateProperty =
        AvaloniaProperty.Register<SastrugiDateRangePicker, DateTime?>(
            nameof(EndDate),
            defaultBindingMode: global::Avalonia.Data.BindingMode.TwoWay);

    public static readonly StyledProperty<SastrugiDateRangePreset> SelectedPresetProperty =
        AvaloniaProperty.Register<SastrugiDateRangePicker, SastrugiDateRangePreset>(
            nameof(SelectedPreset),
            defaultBindingMode: global::Avalonia.Data.BindingMode.TwoWay);

    public static readonly StyledProperty<CultureInfo?> CultureProperty =
        AvaloniaProperty.Register<SastrugiDateRangePicker, CultureInfo?>(nameof(Culture));

    private SastrugiDatePicker? startDatePicker;
    private SastrugiDatePicker? endDatePicker;
    private bool isApplyingPreset;

    static SastrugiDateRangePicker()
    {
        StartDateProperty.Changed.AddClassHandler<SastrugiDateRangePicker>((picker, _) => picker.OnManualDateChanged());
        EndDateProperty.Changed.AddClassHandler<SastrugiDateRangePicker>((picker, _) => picker.OnManualDateChanged());
        SelectedPresetProperty.Changed.AddClassHandler<SastrugiDateRangePicker>((picker, e) =>
            picker.ApplyPreset(e.GetNewValue<SastrugiDateRangePreset>()));
    }

    public SastrugiDateRangePicker()
    {
        Classes.Add("sastrugi");
        Classes.Add("sastrugi-date-range-picker");
    }

    public DateTime? StartDate
    {
        get => GetValue(StartDateProperty);
        set => SetValue(StartDateProperty, value);
    }

    public DateTime? EndDate
    {
        get => GetValue(EndDateProperty);
        set => SetValue(EndDateProperty, value);
    }

    public SastrugiDateRangePreset SelectedPreset
    {
        get => GetValue(SelectedPresetProperty);
        set => SetValue(SelectedPresetProperty, value);
    }

    public CultureInfo? Culture
    {
        get => GetValue(CultureProperty);
        set => SetValue(CultureProperty, value);
    }

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);

        var today = e.NameScope.Find(PresetTodayPartName) as Button;
        var week = e.NameScope.Find(PresetWeekPartName) as Button;
        startDatePicker = e.NameScope.Find(StartDatePartName) as SastrugiDatePicker;
        endDatePicker = e.NameScope.Find(EndDatePartName) as SastrugiDatePicker;

        if (today is not null)
            today.Click += (_, _) => SelectedPreset = SastrugiDateRangePreset.Today;

        if (week is not null)
            week.Click += (_, _) => SelectedPreset = SastrugiDateRangePreset.ThisWeek;

        if (startDatePicker is not null)
            startDatePicker.Culture = Culture;

        if (endDatePicker is not null)
            endDatePicker.Culture = Culture;

        ApplyPreset(SelectedPreset);
    }

    private void OnManualDateChanged()
    {
        if (isApplyingPreset)
            return;

        SelectedPreset = SastrugiDateRangePreset.Custom;
    }

    private void ApplyPreset(SastrugiDateRangePreset preset)
    {
        if (preset == SastrugiDateRangePreset.Custom)
            return;

        isApplyingPreset = true;
        try
        {
            var today = DateTime.Today;
            switch (preset)
            {
                case SastrugiDateRangePreset.Today:
                    StartDate = today;
                    EndDate = today;
                    break;
                case SastrugiDateRangePreset.ThisWeek:
                    var culture = Culture ?? CultureInfo.CurrentCulture;
                    var dayOfWeek = culture.DateTimeFormat.FirstDayOfWeek;
                    var offset = ((int)today.DayOfWeek - (int)dayOfWeek + 7) % 7;
                    StartDate = today.AddDays(-offset);
                    EndDate = StartDate.Value.AddDays(6);
                    break;
            }
        }
        finally
        {
            isApplyingPreset = false;
        }
    }
}
