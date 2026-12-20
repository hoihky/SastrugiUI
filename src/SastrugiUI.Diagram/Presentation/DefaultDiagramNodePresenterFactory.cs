using Avalonia.Controls;
using SastrugiUI.Diagram.Model;

namespace SastrugiUI.Diagram.Presentation;

public sealed class DefaultDiagramNodePresenterFactory : IDiagramNodePresenterFactory
{
    public Control CreatePresenter(DiagramSurface host, DiagramNode node) => new DiagramNodePresenter(host, node);
}
