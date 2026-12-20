using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;

namespace SastrugiUI.Controls;

/// <summary>iOS-style action sheet presented from the bottom of the screen.</summary>
public static class SastrugiActionSheet
{
    private static SastrugiSheetHost? attachedHost;
    private static readonly SemaphoreSlim sheetGate = new(1, 1);

    public static void Attach(SastrugiSheetHost host) => attachedHost = host;

    internal static void ResetForTests() => attachedHost = null;

    public static async Task<int?> ShowAsync(
        IReadOnlyList<SastrugiActionSheetItem> items,
        string? title = null,
        string cancelText = "Cancel",
        SastrugiSheetHost? sheetHost = null,
        CancellationToken cancellationToken = default)
    {
        var host = sheetHost ?? attachedHost
            ?? throw new InvalidOperationException("Call SastrugiActionSheet.Attach(SastrugiSheetHost) or pass sheetHost.");

        await sheetGate.WaitAsync(cancellationToken).ConfigureAwait(false);

        try
        {
            return await ShowOnHostAsync(host, items, title, cancelText, cancellationToken)
                .ConfigureAwait(false);
        }
        finally
        {
            sheetGate.Release();
        }
    }

    private static Task<int?> ShowOnHostAsync(
        SastrugiSheetHost host,
        IReadOnlyList<SastrugiActionSheetItem> items,
        string? title,
        string cancelText,
        CancellationToken cancellationToken)
    {
        var tcs = new TaskCompletionSource<int?>(TaskCreationOptions.RunContinuationsAsynchronously);
        EventHandler<RoutedEventArgs>? onClosed = null;
        CancellationTokenRegistration? cancellationRegistration = null;
        var completed = false;

        void Complete(int? result)
        {
            if (completed)
                return;

            completed = true;
            DetachHandlers();
            if (host.IsOpen)
                host.Close();
            ScheduleCleanup(host);
            tcs.TrySetResult(result);
        }

        void DetachHandlers()
        {
            if (onClosed is not null)
                host.Closed -= onClosed;
            cancellationRegistration?.Dispose();
            cancellationRegistration = null;
        }

        onClosed = (_, _) => Complete(null);

        var root = new StackPanel { Spacing = 8 };
        for (var index = 0; index < items.Count; index++)
        {
            var item = items[index];
            var button = CreateActionButton(item, index, Complete);
            SastrugiTouchTarget.SetEnsureTouchTarget(button, true);
            root.Children.Add(button);
        }

        var cancel = new Button
        {
            Content = cancelText,
            HorizontalAlignment = HorizontalAlignment.Stretch,
            HorizontalContentAlignment = HorizontalAlignment.Center,
            MinHeight = SastrugiTouchTarget.RecommendedSize,
        };
        cancel.Classes.Add("sastrugi");
        cancel.Classes.Add("sastrugi-outlined");
        cancel.Click += (_, _) => Complete(null);
        root.Children.Add(cancel);

        if (cancellationToken.CanBeCanceled)
        {
            cancellationRegistration = cancellationToken.Register(() =>
                Dispatcher.UIThread.Post(() => Complete(null)));
        }

        host.Closed += onClosed;
        host.Title = title;
        host.SheetContent = root;
        host.Show();
        return tcs.Task;
    }

    private static Button CreateActionButton(
        SastrugiActionSheetItem item,
        int index,
        Action<int?> complete)
    {
        var button = new Button
        {
            Content = item.Title,
            HorizontalAlignment = HorizontalAlignment.Stretch,
            HorizontalContentAlignment = HorizontalAlignment.Center,
            MinHeight = SastrugiTouchTarget.RecommendedSize,
        };
        button.Classes.Add("sastrugi");
        button.Classes.Add("sastrugi-subtle");
        if (item.IsDestructive)
            button.Foreground = new SolidColorBrush(Color.Parse("#FF453A"));
        button.Click += (_, _) => complete(item.IsCancel ? null : index);
        return button;
    }

    private static void ScheduleCleanup(SastrugiSheetHost host)
    {
        Dispatcher.UIThread.Post(() =>
        {
            if (host.IsOpen)
                return;

            host.SheetContent = null;
            host.Title = null;
        }, DispatcherPriority.Background);
    }
}
