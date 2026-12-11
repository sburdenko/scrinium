using Scrinium.Core.Workspaces;

namespace Scrinium.Desktop.ViewModels;

public sealed class WorkspaceViewModel : IAsyncDisposable
{
    public WorkspaceViewModel(WorkspaceScope scope, KnowledgeSourcesViewModel knowledgeSources, ChatViewModel chat, PanelHost panel)
    {
        Scope = scope;
        KnowledgeSources = knowledgeSources;
        Chat = chat;
        Panel = panel;

        chat.CitationStateChanged += RefreshKnowledgeSourceMarks;
        panel.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName == nameof(PanelHost.Current))
                RefreshKnowledgeSourceMarks();
        };
    }

    public WorkspaceScope Scope { get; }

    public Workspace Workspace => Scope.Workspace;

    public KnowledgeSourcesViewModel KnowledgeSources { get; }

    public ChatViewModel Chat { get; }

    public PanelHost Panel { get; }

    public async Task InitializeAsync()
    {
        await KnowledgeSources.InitializeAsync();
        await Chat.LoadRecentSessionsAsync();
    }

    public ValueTask DisposeAsync()
    {
        KnowledgeSources.Dispose();
        return Scope.DisposeAsync();
    }

    private void RefreshKnowledgeSourceMarks()
    {
        var open = (Panel.Current as PreviewPanelViewModel)?.DocumentId;
        KnowledgeSources.Mark(Chat.FocusedExchange?.Answer.CitedCitations ?? [], open);
    }
}
