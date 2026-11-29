using Godot;

public partial class InputState : Node
{
    private int _heldKeys;

    public override void _Input(InputEvent @event)
    {
        if (@event is InputEventKey key && !key.Echo)
        {
            if (key.Pressed)
            {
                _heldKeys++;
            }
            else if (!key.Pressed)
            {
                _heldKeys = Mathf.Max(0, _heldKeys - 1);
            }
        }
    }

    public bool IsAnyKeyHeld()
    {
        return _heldKeys > 0;
    }
}