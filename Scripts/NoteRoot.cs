using Godot;

public partial class NoteRoot : Node2D
{
    public override void _Process(double delta)
    {
        if (GetChildCount() == 0)
        {
            QueueFree();
        }
    }
}