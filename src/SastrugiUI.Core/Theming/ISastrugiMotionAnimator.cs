using Avalonia;

namespace SastrugiUI.Core.Theming;

/// <summary>Animates common enter/exit transitions using Sastrugi motion tokens.</summary>
public interface ISastrugiMotionAnimator
{
    Task FadeAsync(Visual target, double from, double to, TimeSpan duration, CancellationToken cancellationToken = default);

    Task ScaleAsync(Visual target, double from, double to, TimeSpan duration, CancellationToken cancellationToken = default);

    Task TranslateYAsync(Visual target, double from, double to, TimeSpan duration, CancellationToken cancellationToken = default);

    Task TranslateXAsync(Visual target, double from, double to, TimeSpan duration, CancellationToken cancellationToken = default);
}
