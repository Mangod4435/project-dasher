using Godot;

public partial class Note : Area2D
{
    private const float Speed = 10f;
    private const float EarlyLimitPx = 120f;
    private const float BaselinePos = 250f;

    private bool _touchingBaseline;

    private ScoreAndRating _scoreManager;
    private InputState _inputState;

    public override void _Ready()
    {
        CollisionLayer = 2;
        CollisionMask = 1;
        AreaEntered += OnAreaEnter;
        AreaExited += OnAreaExit;

        _scoreManager = GetNodeOrNull<ScoreAndRating>("/root/ScoreManager");
        _inputState = GetNodeOrNull<InputState>("/root/InputState");
    }

    private void OnAreaEnter(Area2D area)
    {
        if (area.IsInGroup("BaseLine"))
        {
            _touchingBaseline = true;
        }
    }

    private void OnAreaExit(Area2D area)
    {
        if (area.IsInGroup("BaseLine"))
        {
            _touchingBaseline = false;
        }
    }

    public override void _Input(InputEvent @event)
    {
        if (_touchingBaseline)
        {
            OnNoteTouch(@event);
        }
    }

    public override void _PhysicsProcess(double delta)
    {
        if (GlobalPosition.X < 0)
        {
            if (!GetMeta("is_hit", false).AsBool())
            {
                if (_scoreManager != null) _scoreManager.CurrentScore -= 200;
            }
            QueueFree();
        }

        Position = new Vector2(Position.X - Speed, Position.Y);

        if (_touchingBaseline
            && GetMeta("Type", "").AsString() == "End"
            && _inputState != null
            && _inputState.IsAnyKeyHeld())
        {
            if (_scoreManager != null) _scoreManager.CurrentScore += 200;
            SetMeta("is_hit", true);
            QueueFree();
        }
    }

    private void OnNoteTouch(InputEvent @event)
    {
        if (@event is InputEventKey keyEvent)
        {
            bool pressed = keyEvent.Pressed && keyEvent.Keycode != Key.Escape;
            bool released = !keyEvent.Pressed;
            string type = GetMeta("Type", "").AsString();

            // Tap condition
            if (pressed && !keyEvent.Echo && type == "Tap")
            {
                if (GetParent().Name == "Hold")
                {
                    GetParent().SetMeta("active_keycode", (int)keyEvent.Keycode);
                }

                float offset = Mathf.Abs(GlobalPosition.X - BaselinePos);
                float score = Mathf.Abs(200f - offset);
                if (_scoreManager != null) _scoreManager.CurrentScore += (int)score;
                QueueFree();
            }
            // Tail condition
            else if (released && type == "Tail")
            {
                if (_inputState != null && _inputState.IsAnyKeyHeld())
                {
                    return;
                }

                float earlyOffset = GlobalPosition.X - BaselinePos;
                if (earlyOffset > EarlyLimitPx)
                {
                    if (_scoreManager != null) _scoreManager.CurrentScore -= 200; // too early
                }
                else
                {
                    if (_scoreManager != null) _scoreManager.CurrentScore += 200; // just enough
                }
                QueueFree();
            }

            // Set metadata
            SetMeta("is_hit", true);
        }
    }
}