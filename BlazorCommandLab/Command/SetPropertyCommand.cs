using BlazorCommandLab.Interface;

namespace BlazorCommandLab.Command;

public sealed class SetPropertyCommand<TModel, TValue>(
    string name,
    TModel model,
    Func<TModel, TValue> getter,
    Action<TModel, TValue> setter,
    TValue newValue) : IUndoableCommand
{
    private readonly TModel _model = model;
    private readonly Func<TModel, TValue> _getter = getter;
    private readonly Action<TModel, TValue> _setter = setter;
    private readonly TValue _newValue = newValue;

    private TValue? _oldValue;
    private bool _captured;

    public string Name { get; } = name;

    public void Execute()
    {
        if (!_captured)
        {
            _oldValue = _getter(_model);
            _captured = true;
        }

        _setter(_model, _newValue);
    }

    public void Undo()
    {
        if (!_captured)
            return;

        _setter(_model, _oldValue!);
    }
}
