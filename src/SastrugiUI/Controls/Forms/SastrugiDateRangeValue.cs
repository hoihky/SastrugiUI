namespace SastrugiUI.Controls;

/// <summary>Immutable start/end pair produced by <see cref="SastrugiDateRangePicker"/>.</summary>
public sealed record SastrugiDateRangeValue(DateTime? Start, DateTime? End);
