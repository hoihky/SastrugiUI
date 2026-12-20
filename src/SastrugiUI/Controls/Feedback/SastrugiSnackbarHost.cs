using System.Collections.ObjectModel;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Threading;
using SastrugiUI.Core.Theming;

namespace SastrugiUI.Controls;

/// <summary>Hosts a queue of transient snackbar messages (bottom of layout).</summary>
public class SastrugiSnackbarHost : TemplatedControl
{
    public const string ItemsHostPartName = "PART_ItemsHost";

    public static readonly StyledProperty<int> DefaultDurationMsProperty =
        AvaloniaProperty.Register<SastrugiSnackbarHost, int>(nameof(DefaultDurationMs), 4000);

    private ItemsControl? itemsHost;
    private readonly ObservableCollection<SastrugiSnackbarMessage> messages = new();
    private readonly Queue<(SastrugiSnackbarMessage Message, DispatcherTimer Timer)> queue = new();
    private bool showing;

    public int DefaultDurationMs
    {
        get => GetValue(DefaultDurationMsProperty);
        set => SetValue(DefaultDurationMsProperty, value);
    }

    public ReadOnlyObservableCollection<SastrugiSnackbarMessage> Messages { get; }

    public SastrugiSnackbarHost()
    {
        Messages = new ReadOnlyObservableCollection<SastrugiSnackbarMessage>(messages);
    }

    public void Enqueue(string message, SastrugiFeedbackVariant variant = SastrugiFeedbackVariant.Neutral, int? durationMs = null)
    {
        if (string.IsNullOrWhiteSpace(message))
            return;

        var duration = durationMs ?? DefaultDurationMs;
        var item = new SastrugiSnackbarMessage(message.Trim(), variant, Math.Max(1000, duration));
        var timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(item.DurationMs) };
        timer.Tick += (_, _) => _ = ExpireMessageAsync(item, timer);
        queue.Enqueue((item, timer));
        TryShowNext();
    }

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        itemsHost = e.NameScope.Find(ItemsHostPartName) as ItemsControl;
        if (itemsHost is not null)
            itemsHost.ItemsSource = messages;
    }

    private void TryShowNext()
    {
        if (showing || queue.Count == 0)
            return;

        var (message, timer) = queue.Dequeue();
        showing = true;
        messages.Add(message);
        timer.Start();
        _ = PlayEnterAnimationAsync(message);
    }

    private async Task PlayEnterAnimationAsync(SastrugiSnackbarMessage message)
    {
        if (itemsHost is null)
            return;

        SastrugiSnackbarBar? bar = null;
        for (var attempt = 0; attempt < 8 && bar is null; attempt++)
        {
            await Dispatcher.UIThread.InvokeAsync(() => { });
            bar = itemsHost.ContainerFromItem(message) as SastrugiSnackbarBar;
            if (bar is null)
                await Task.Delay(16);
        }

        if (bar is null)
            return;

        bar.Opacity = 0;
        await Task.WhenAll(
            SastrugiMotionAnimator.Default.FadeAsync(bar, 0, 1, SastrugiMotionDurations.Enter),
            SastrugiMotionAnimator.Default.TranslateYAsync(bar, 16, 0, SastrugiMotionDurations.Enter));
    }

    private async Task ExpireMessageAsync(SastrugiSnackbarMessage message, DispatcherTimer timer)
    {
        timer.Stop();
        if (itemsHost is not null)
        {
            var bar = itemsHost.ContainerFromItem(message) as SastrugiSnackbarBar;
            if (bar is not null)
            {
                await Task.WhenAll(
                    SastrugiMotionAnimator.Default.FadeAsync(bar, bar.Opacity, 0, SastrugiMotionDurations.Exit),
                    SastrugiMotionAnimator.Default.TranslateYAsync(bar, 0, 8, SastrugiMotionDurations.Exit));
            }
        }

        messages.Remove(message);
        showing = false;
        TryShowNext();
    }
}
