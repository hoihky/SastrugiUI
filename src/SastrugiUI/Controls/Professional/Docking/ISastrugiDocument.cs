namespace SastrugiUI.Controls.Professional;

/// <summary>Logical document hosted in <see cref="SastrugiDocumentWell"/>.</summary>
public interface ISastrugiDocument
{
    Guid Id { get; }

    string Title { get; set; }

    bool IsDirty { get; set; }

    object? Content { get; set; }

    /// <summary>When false, close UI is hidden and <see cref="SastrugiDocumentWell"/> refuses to close.</summary>
    bool CanClose { get; set; }

    /// <summary>Dock shell region for this document (central well, tool band, or float).</summary>
    SastrugiDocumentShellPlacement ShellPlacement { get; set; }

    /// <summary>Target placement for float-window dock-back affordance.</summary>
    SastrugiDocumentShellPlacement ShellDockBack { get; set; }

    double ShellFloatLeft { get; set; }

    double ShellFloatTop { get; set; }
}

