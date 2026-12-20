using Avalonia;

namespace SastrugiUI.Controls.Professional;

/// <summary>Applies document shell placement during dock drag-drop.</summary>
public sealed class SastrugiDocumentShellController
{
    public void ApplyPlacement(ISastrugiDocument document, SastrugiDocumentShellPlacement placement, Point? floatPosition = null)
    {
        ArgumentNullException.ThrowIfNull(document);
        if (placement == SastrugiDocumentShellPlacement.Float)
        {
            if (document.ShellPlacement != SastrugiDocumentShellPlacement.Float)
                document.ShellDockBack = document.ShellPlacement;
            document.ShellPlacement = SastrugiDocumentShellPlacement.Float;
            if (floatPosition is not null)
            {
                document.ShellFloatLeft = floatPosition.Value.X;
                document.ShellFloatTop = floatPosition.Value.Y;
            }

            return;
        }

        document.ShellPlacement = placement;
        document.ShellDockBack = placement;
    }

    public void DockBack(ISastrugiDocument document) =>
        ApplyPlacement(document, document.ShellDockBack);

    public void ApplyDockZone(ISastrugiDocument document, SastrugiDockZone zone, Point dropPointInManager)
    {
        ArgumentNullException.ThrowIfNull(document);
        var placement = SastrugiDocumentShellAccessor.ToShellPlacement(zone);
        if (placement == SastrugiDocumentShellPlacement.Float)
            ApplyPlacement(document, placement, dropPointInManager);
        else
            ApplyPlacement(document, placement);
    }
}
