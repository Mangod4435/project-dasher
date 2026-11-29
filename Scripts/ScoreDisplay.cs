using Godot;

public partial class ScoreDisplay : Label
{
    private ScoreAndRating _scoreManager;

    public override void _Ready()
    {
        _scoreManager = GetNodeOrNull<ScoreAndRating>("/root/ScoreManager");
    }

    public override void _Process(double delta)
    {
        if (_scoreManager != null)
        {
            Text = $"Score: {_scoreManager.CurrentScore}";
        }
    }
}