using BlazorCommandLab.Interface;

namespace BlazorCommandLab.Command;

public sealed class UndoManager
{
    private readonly Stack<IUndoableCommand> _undoStack = new();
    public bool CanUndo => _undoStack.Count > 0;

    public void ExecuteCommand(IUndoableCommand command)
    {
        command.Execute();

        _undoStack.Push(command);
    }

    public void Undo()
    {
        if (_undoStack.Count == 0)
            return;

        var command = _undoStack.Pop();
        command.Undo();
    }

    public void Clear() => _undoStack.Clear();

}
