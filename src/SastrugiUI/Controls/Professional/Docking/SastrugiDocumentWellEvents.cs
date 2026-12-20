using Avalonia.Interactivity;

namespace SastrugiUI.Controls.Professional;

public sealed class SastrugiDocumentClosingEventArgs : RoutedEventArgs
{
    public SastrugiDocumentClosingEventArgs(ISastrugiDocument document, RoutedEvent routedEvent)
        : base(routedEvent)
    {
        Document = document;
    }

    public ISastrugiDocument Document { get; }

    public bool Cancel { get; set; }
}

public sealed class SastrugiDocumentClosedEventArgs : RoutedEventArgs
{
    public SastrugiDocumentClosedEventArgs(ISastrugiDocument document, RoutedEvent routedEvent)
        : base(routedEvent)
    {
        Document = document;
    }

    public ISastrugiDocument Document { get; }
}

public sealed class SastrugiDocumentActivatedEventArgs : RoutedEventArgs
{
    public SastrugiDocumentActivatedEventArgs(ISastrugiDocument document, int index, RoutedEvent routedEvent)
        : base(routedEvent)
    {
        Document = document;
        Index = index;
    }

    public ISastrugiDocument Document { get; }

    public int Index { get; }
}

public sealed class SastrugiDocumentReorderedEventArgs : RoutedEventArgs
{
    public SastrugiDocumentReorderedEventArgs(ISastrugiDocument document, int oldIndex, int newIndex, RoutedEvent routedEvent)
        : base(routedEvent)
    {
        Document = document;
        OldIndex = oldIndex;
        NewIndex = newIndex;
    }

    public ISastrugiDocument Document { get; }

    public int OldIndex { get; }

    public int NewIndex { get; }
}
