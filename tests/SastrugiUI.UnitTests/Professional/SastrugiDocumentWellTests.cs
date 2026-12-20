using System.Collections.ObjectModel;
using System.Linq;
using Avalonia.Controls;
using SastrugiUI.Controls.Professional;

namespace SastrugiUI.UnitTests.Professional;

public sealed class SastrugiDocumentWellTests
{
    [Fact]
    public void SastrugiDocument_notifies_title_and_dirty_changes()
    {
        var document = new SastrugiDocument("A");
        var names = new List<string?>();
        document.PropertyChanged += (_, e) => names.Add(e.PropertyName);

        document.Title = "B";
        document.IsDirty = true;

        Assert.Contains(nameof(SastrugiDocument.Title), names);
        Assert.Contains(nameof(SastrugiDocument.IsDirty), names);
    }

    [Fact]
    public void DefaultSastrugiDocumentTabTitleFormatter_appends_dirty_suffix()
    {
        var formatter = new DefaultSastrugiDocumentTabTitleFormatter();
        var document = new SastrugiDocument("Report") { IsDirty = true };

        Assert.Equal("Report •", formatter.Format(document, " •"));
        document.IsDirty = false;
        Assert.Equal("Report", formatter.Format(document, " •"));
    }

    [Fact]
    public void DefaultSastrugiDocumentTabTitleFormatter_uses_untitled_for_blank_title()
    {
        var formatter = new DefaultSastrugiDocumentTabTitleFormatter();
        var document = new SastrugiDocument { Title = "   " };
        Assert.Equal("Untitled", formatter.Format(document, "*"));
    }

    [Fact]
    public void SastrugiDocumentWellController_try_add_and_index()
    {
        var documents = new ObservableCollection<ISastrugiDocument>
        {
            new SastrugiDocument("One"),
            new SastrugiDocument("Two"),
        };
        var controller = new SastrugiDocumentWellController { ItemsSource = documents };
        var fresh = new SastrugiDocument("Three");

        Assert.True(controller.TryAdd(fresh));
        Assert.Equal(3, controller.Documents.Count);
        Assert.Equal(2, controller.IndexOf(fresh));
        Assert.False(controller.TryAdd(fresh));
    }

    [Fact]
    public void SastrugiDocumentWellController_try_remove()
    {
        var one = new SastrugiDocument("One");
        var documents = new ObservableCollection<ISastrugiDocument> { one, new SastrugiDocument("Two") };
        var controller = new SastrugiDocumentWellController { ItemsSource = documents };

        Assert.True(controller.TryRemove(one));
        Assert.Equal(1, controller.Documents.Count);
        Assert.False(controller.TryRemove(one));
    }

    [Fact]
    public void SastrugiDocumentWellController_try_move_reorders_list()
    {
        var a = new SastrugiDocument("A");
        var b = new SastrugiDocument("B");
        var c = new SastrugiDocument("C");
        var documents = new ObservableCollection<ISastrugiDocument> { a, b, c };
        var controller = new SastrugiDocumentWellController { ItemsSource = documents };

        Assert.True(controller.TryMove(0, 2));
        Assert.Equal("B", controller.Documents[0].Title);
        Assert.Equal("C", controller.Documents[1].Title);
        Assert.Equal("A", controller.Documents[2].Title);
    }

    [Fact]
    public void SastrugiDocumentWellController_clamp_selection_when_empty()
    {
        var controller = new SastrugiDocumentWellController { ItemsSource = new ObservableCollection<ISastrugiDocument>() };
        Assert.Equal(-1, controller.ClampSelectionIndex(3, null));
        Assert.Null(controller.ResolveSelection(0, null));
    }

    [Fact]
    public void SastrugiDocumentWellController_clamp_selection_prefers_selected_document()
    {
        var first = new SastrugiDocument("First");
        var second = new SastrugiDocument("Second");
        var controller = new SastrugiDocumentWellController
        {
            ItemsSource = new ObservableCollection<ISastrugiDocument> { first, second },
        };

        Assert.Equal(1, controller.ClampSelectionIndex(0, second));
        Assert.Same(second, controller.ResolveSelection(-1, second));
    }

    [Fact]
    public void SastrugiDocumentWell_open_document_adds_and_selects()
    {
        var documents = new ObservableCollection<ISastrugiDocument>();
        var well = new SastrugiDocumentWell { ItemsSource = documents, Width = 400, Height = 240 };
        var doc = new SastrugiDocument("New", new TextBlock { Text = "Body" });

        well.OpenDocument(doc);

        Assert.Same(doc, well.SelectedDocument);
        Assert.Equal(0, well.SelectedIndex);
        Assert.Single(documents);
    }

    [Fact]
    public void SastrugiDocumentWell_close_document_removes_and_updates_selection()
    {
        var a = new SastrugiDocument("A");
        var b = new SastrugiDocument("B");
        var documents = new ObservableCollection<ISastrugiDocument> { a, b };
        var well = new SastrugiDocumentWell { ItemsSource = documents, SelectedDocument = a };

        Assert.True(well.TryCloseDocument(a));
        Assert.Same(b, well.SelectedDocument);
        Assert.Single(documents);
    }

    [Fact]
    public void SastrugiDocumentWell_close_can_be_cancelled()
    {
        var doc = new SastrugiDocument("Keep");
        var documents = new ObservableCollection<ISastrugiDocument> { doc };
        var well = new SastrugiDocumentWell { ItemsSource = documents };
        well.DocumentClosing += (_, e) => e.Cancel = true;

        Assert.False(well.TryCloseDocument(doc));
        Assert.Single(documents);
    }

    [Fact]
    public void SastrugiDocumentWell_respects_can_close_flag()
    {
        var doc = new SastrugiDocument("Pinned") { CanClose = false };
        var documents = new ObservableCollection<ISastrugiDocument> { doc };
        var well = new SastrugiDocumentWell { ItemsSource = documents };

        Assert.False(well.TryCloseDocument(doc));
        Assert.Single(documents);
    }

    [Fact]
    public void SastrugiDocumentWell_activate_document_updates_index()
    {
        var a = new SastrugiDocument("A");
        var b = new SastrugiDocument("B");
        var well = new SastrugiDocumentWell
        {
            ItemsSource = new ObservableCollection<ISastrugiDocument> { a, b },
            SelectedDocument = a,
        };

        well.ActivateDocument(b);

        Assert.Equal(1, well.SelectedIndex);
        Assert.Same(b, well.SelectedDocument);
    }

    [Fact]
    public void SastrugiDocumentWell_move_document_raises_reordered_event()
    {
        var a = new SastrugiDocument("A");
        var b = new SastrugiDocument("B");
        var well = new SastrugiDocumentWell
        {
            ItemsSource = new ObservableCollection<ISastrugiDocument> { a, b },
            SelectedDocument = a,
        };

        SastrugiDocumentReorderedEventArgs? args = null;
        well.DocumentReordered += (_, e) => args = e;
        well.MoveDocument(0, 1);

        Assert.NotNull(args);
        Assert.Same(a, args!.Document);
        Assert.Equal(0, args.OldIndex);
        Assert.Equal(1, args.NewIndex);
    }

    [Fact]
    public void SastrugiDocumentWell_document_closed_event_fires_after_remove()
    {
        var doc = new SastrugiDocument("Gone");
        var well = new SastrugiDocumentWell
        {
            ItemsSource = new ObservableCollection<ISastrugiDocument> { doc },
        };

        ISastrugiDocument? closed = null;
        well.DocumentClosed += (_, e) => closed = e.Document;
        well.TryCloseDocument(doc);

        Assert.Same(doc, closed);
    }

    [Fact]
    public void SastrugiDocumentWell_close_all_stops_when_cancelled()
    {
        var a = new SastrugiDocument("A");
        var b = new SastrugiDocument("B");
        var documents = new ObservableCollection<ISastrugiDocument> { a, b };
        var well = new SastrugiDocumentWell { ItemsSource = documents };
        well.DocumentClosing += (_, e) =>
        {
            if (e.Document.Title == "B")
                e.Cancel = true;
        };

        well.CloseAllDocuments();

        Assert.Empty(documents.Where(d => d.Title == "A"));
        Assert.Single(documents);
        Assert.Equal("B", documents[0].Title);
    }

    [Fact]
    public void SastrugiDocumentWell_custom_document_model_via_interface()
    {
        var model = new TestDocument("Custom", "Payload");
        var well = new SastrugiDocumentWell
        {
            ItemsSource = new ObservableCollection<ISastrugiDocument> { model },
        };

        well.ActivateDocument(model);
        Assert.Same(model, well.SelectedDocument);
        Assert.Equal("Payload", model.Content);
    }

    private sealed class TestDocument : ISastrugiDocument
    {
        public TestDocument(string title, object? content)
        {
            Title = title;
            Content = content;
        }

        public Guid Id { get; } = Guid.NewGuid();
        public string Title { get; set; }
        public bool IsDirty { get; set; }
        public object? Content { get; set; }
        public bool CanClose { get; set; } = true;

        public SastrugiDocumentShellPlacement ShellPlacement { get; set; } = SastrugiDocumentShellPlacement.Central;

        public SastrugiDocumentShellPlacement ShellDockBack { get; set; } = SastrugiDocumentShellPlacement.Central;

        public double ShellFloatLeft { get; set; } = double.NaN;

        public double ShellFloatTop { get; set; } = double.NaN;
    }
}
