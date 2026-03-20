namespace BlazorCommandLab.Interface;

public interface IUndoableCommand
{
    string Name { get; }
    void Execute();
    void Undo();
}
