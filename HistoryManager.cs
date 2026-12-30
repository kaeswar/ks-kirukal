using System.Collections.Generic;
using System.Windows.Ink;

namespace MyScreenWriter;

public class HistoryManager
{
    private record Change(StrokeCollection Added, StrokeCollection Removed);

    private readonly StrokeCollection strokes;
    private readonly Stack<Change> undoStack = new();
    private readonly Stack<Change> redoStack = new();
    private bool isReplaying;

    public HistoryManager(StrokeCollection strokes)
    {
        this.strokes = strokes;
        strokes.StrokesChanged += Record;
    }

    public void Undo()
    {
        if (!undoStack.TryPop(out var change)) return;
        Replay(remove: change.Added, add: change.Removed);
        redoStack.Push(change);
    }

    public void Redo()
    {
        if (!redoStack.TryPop(out var change)) return;
        Replay(remove: change.Removed, add: change.Added);
        undoStack.Push(change);
    }

    private void Record(object sender, StrokeCollectionChangedEventArgs e)
    {
        if (isReplaying) return;
        undoStack.Push(new Change(e.Added, e.Removed));
        redoStack.Clear();
    }

    private void Replay(StrokeCollection remove, StrokeCollection add)
    {
        isReplaying = true;
        strokes.Remove(remove);
        strokes.Add(add);
        isReplaying = false;
    }
}
