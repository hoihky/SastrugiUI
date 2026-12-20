using System.Collections;
using Avalonia;
using Avalonia.Controls;

namespace SastrugiUI.Controls;

/// <summary><see cref="SastrugiFormField"/> with an integrated styled <see cref="ComboBox"/>.</summary>
public class SastrugiComboBoxField : SastrugiFormField
{
    public static readonly StyledProperty<IEnumerable?> ItemsSourceProperty =
        AvaloniaProperty.Register<SastrugiComboBoxField, IEnumerable?>(nameof(ItemsSource));

    public static readonly StyledProperty<object?> SelectedItemProperty =
        AvaloniaProperty.Register<SastrugiComboBoxField, object?>(
            nameof(SelectedItem),
            defaultBindingMode: global::Avalonia.Data.BindingMode.TwoWay);

    public static readonly StyledProperty<string?> PlaceholderTextProperty =
        AvaloniaProperty.Register<SastrugiComboBoxField, string?>(nameof(PlaceholderText));

    private readonly ComboBox comboBox = new() { Classes = { "sastrugi" } };

    static SastrugiComboBoxField()
    {
        ItemsSourceProperty.Changed.AddClassHandler<SastrugiComboBoxField>((field, e) =>
            field.comboBox.ItemsSource = e.NewValue as IEnumerable);
        SelectedItemProperty.Changed.AddClassHandler<SastrugiComboBoxField>((field, e) =>
            field.comboBox.SelectedItem = e.NewValue);
        PlaceholderTextProperty.Changed.AddClassHandler<SastrugiComboBoxField>((field, e) =>
            field.comboBox.PlaceholderText = e.NewValue as string);
    }

    public SastrugiComboBoxField()
    {
        Content = comboBox;
        comboBox.SelectionChanged += OnComboSelectionChanged;
    }

    public IEnumerable? ItemsSource
    {
        get => GetValue(ItemsSourceProperty);
        set => SetValue(ItemsSourceProperty, value);
    }

    public object? SelectedItem
    {
        get => GetValue(SelectedItemProperty);
        set => SetValue(SelectedItemProperty, value);
    }

    public string? PlaceholderText
    {
        get => GetValue(PlaceholderTextProperty);
        set => SetValue(PlaceholderTextProperty, value);
    }

    public ComboBox ComboBox => comboBox;

    private void OnComboSelectionChanged(object? sender, SelectionChangedEventArgs e) =>
        SelectedItem = comboBox.SelectedItem;
}
