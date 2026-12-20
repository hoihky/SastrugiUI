using Avalonia.Interactivity;
using Avalonia.Threading;

namespace SastrugiUI.Controls;

/// <summary>Static message-box API backed by <see cref="SastrugiDialogHost"/>.</summary>
public static class SastrugiMessageBox
{
    private static SastrugiDialogHost? attachedHost;
    private static readonly SemaphoreSlim dialogGate = new(1, 1);

    /// <summary>Registers the dialog host used by static <c>ShowAsync</c> calls.</summary>
    public static void Attach(SastrugiDialogHost host) => attachedHost = host;

    internal static void ResetForTests() => attachedHost = null;

    public static async Task ShowInfoAsync(
        string message,
        string? title = "Information",
        string primaryText = "OK",
        SastrugiDialogHost? dialogHost = null,
        CancellationToken cancellationToken = default) =>
        await ShowAsync(message, title, SastrugiMessageBoxKind.Info, primaryText, secondaryText: null, dialogHost, cancellationToken)
            .ConfigureAwait(false);

    public static async Task ShowWarningAsync(
        string message,
        string? title = "Warning",
        string primaryText = "OK",
        SastrugiDialogHost? dialogHost = null,
        CancellationToken cancellationToken = default) =>
        await ShowAsync(message, title, SastrugiMessageBoxKind.Warning, primaryText, secondaryText: null, dialogHost, cancellationToken)
            .ConfigureAwait(false);

    public static async Task ShowErrorAsync(
        string message,
        string? title = "Error",
        string primaryText = "OK",
        SastrugiDialogHost? dialogHost = null,
        CancellationToken cancellationToken = default) =>
        await ShowAsync(message, title, SastrugiMessageBoxKind.Error, primaryText, secondaryText: null, dialogHost, cancellationToken)
            .ConfigureAwait(false);

    public static Task<SastrugiMessageBoxResult> ConfirmAsync(
        string message,
        string? title = "Confirm",
        string primaryText = "OK",
        string secondaryText = "Cancel",
        SastrugiDialogHost? dialogHost = null,
        CancellationToken cancellationToken = default) =>
        ShowAsync(message, title, SastrugiMessageBoxKind.Confirm, primaryText, secondaryText, dialogHost, cancellationToken);

    public static async Task<SastrugiMessageBoxResult> ShowAsync(
        string message,
        string? title,
        SastrugiMessageBoxKind kind,
        string primaryText = "OK",
        string? secondaryText = null,
        SastrugiDialogHost? dialogHost = null,
        CancellationToken cancellationToken = default)
    {
        var host = dialogHost ?? attachedHost
            ?? throw new InvalidOperationException("Call SastrugiMessageBox.Attach(SastrugiDialogHost) or pass dialogHost.");

        await dialogGate.WaitAsync(cancellationToken).ConfigureAwait(false);

        try
        {
            return await ShowOnHostAsync(host, message, title, kind, primaryText, secondaryText, cancellationToken)
                .ConfigureAwait(false);
        }
        finally
        {
            dialogGate.Release();
        }
    }

    private static Task<SastrugiMessageBoxResult> ShowOnHostAsync(
        SastrugiDialogHost host,
        string message,
        string? title,
        SastrugiMessageBoxKind kind,
        string primaryText,
        string? secondaryText,
        CancellationToken cancellationToken)
    {
        var tcs = new TaskCompletionSource<SastrugiMessageBoxResult>(TaskCreationOptions.RunContinuationsAsynchronously);
        var resolvedSecondary = kind == SastrugiMessageBoxKind.Confirm ? secondaryText ?? "Cancel" : secondaryText;
        var variant = MapVariant(kind);

        EventHandler<RoutedEventArgs>? onPrimary = null;
        EventHandler<RoutedEventArgs>? onSecondary = null;
        EventHandler<RoutedEventArgs>? onClosed = null;
        var completed = false;

        void Complete(SastrugiMessageBoxResult result)
        {
            if (completed)
                return;

            completed = true;
            DetachHandlers();
            host.Close();
            tcs.TrySetResult(result);
        }

        void DetachHandlers()
        {
            if (onPrimary is not null)
                host.PrimaryAction -= onPrimary;
            if (onSecondary is not null)
                host.SecondaryAction -= onSecondary;
            if (onClosed is not null)
                host.Closed -= onClosed;
        }

        onPrimary = (_, _) => Complete(SastrugiMessageBoxResult.Primary);
        onSecondary = (_, _) => Complete(SastrugiMessageBoxResult.Secondary);
        onClosed = (_, _) => Complete(SastrugiMessageBoxResult.None);

        host.Title = title;
        host.DialogContent = new SastrugiAlert
        {
            Title = title,
            Message = message,
            Variant = variant,
            IsCloseable = false,
        };
        host.PrimaryButtonText = primaryText;
        host.SecondaryButtonText = resolvedSecondary;
        host.PrimaryAction += onPrimary;
        if (!string.IsNullOrEmpty(resolvedSecondary))
            host.SecondaryAction += onSecondary;
        host.Closed += onClosed;

        if (cancellationToken.CanBeCanceled)
            cancellationToken.Register(() =>
                Dispatcher.UIThread.Post(() => Complete(SastrugiMessageBoxResult.None)));

        host.Show();
        return tcs.Task;
    }

    private static SastrugiFeedbackVariant MapVariant(SastrugiMessageBoxKind kind) =>
        kind switch
        {
            SastrugiMessageBoxKind.Info => SastrugiFeedbackVariant.Info,
            SastrugiMessageBoxKind.Warning => SastrugiFeedbackVariant.Warning,
            SastrugiMessageBoxKind.Error => SastrugiFeedbackVariant.Danger,
            SastrugiMessageBoxKind.Confirm => SastrugiFeedbackVariant.Neutral,
            _ => SastrugiFeedbackVariant.Neutral,
        };
}
