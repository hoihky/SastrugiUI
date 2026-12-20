---
title: Picker culture formatting
order: 70
---

SastrugiUI pickers use .NET `CultureInfo` for date patterns, first day of week, and 12/24-hour clocks.

## Controls

| Control | Use for |
|---------|---------|
| `SastrugiDatePicker` | Text field with calendar dropdown (`CalendarDatePicker`) |
| `SastrugiCalendar` | Inline month grid |
| `SastrugiTimePicker` | Hour/minute selection with culture-aware clock |

Set `Culture` on any picker to override the thread culture:

```xml
<sastrugi:SastrugiDatePicker SelectedDate="{Binding DueDate}"
                   Culture="{Binding AppCulture}" />
```

When `Culture` is null, `CultureInfo.CurrentCulture` is used.

## Formatting (`SastrugiPickerFormat`)

```csharp
var shortDate = SastrugiPickerFormat.FormatDate(date, culture);
var longDate = SastrugiPickerFormat.FormatLongDate(date, culture);
var time = SastrugiPickerFormat.FormatTime(timeSpan, culture);

SastrugiPickerFormat.ApplyCulture(datePicker, culture);
SastrugiPickerFormat.ApplyCulture(calendar, culture);
SastrugiPickerFormat.ApplyCulture(timePicker, culture);
```

For bindings:

```xml
<TextBlock Text="{Binding DueDate, Converter={x:Static sastrugi:SastrugiPickerFormatConverter.DateInstance}, ConverterParameter={Binding AppCulture}}" />
```

## What culture changes

| Setting | Source |
|---------|--------|
| Short date pattern | `CultureInfo.DateTimeFormat.ShortDatePattern` |
| Long date pattern | `CultureInfo.DateTimeFormat.LongDatePattern` |
| First day of week | `CultureInfo.DateTimeFormat.FirstDayOfWeek` |
| 12 vs 24-hour clock | Derived from `ShortTimePattern` (`h`/`t` → 12-hour) |
| Calendar language | Day/month names follow thread culture when rendering |

## MVVM example

```csharp
public CultureInfo AppCulture { get; set; } = new CultureInfo("de-DE");
public DateTime? DueDate { get; set; }
public string DueDateLabel => SastrugiPickerFormat.FormatDate(DueDate, AppCulture);
```

## Related

- [Development roadmap](development-roadmap.md) — Pickers sprint scope
- [Design tokens](design-tokens.md) — picker surface and accent brushes
