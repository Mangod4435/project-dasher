using Godot;

public partial class SoundLoader : AudioStreamPlayer
{
    [Export]
    public bool IsEnable { get; set; } = true;

    public override async void _Ready()
    {
        var levelLoader = GetNodeOrNull<NotesSpawner>("/root/GameScene/LevelLoader");
        var chart = levelLoader?.Chart;
        if (chart == null)
        {
            GD.Print("No existing music you talking about");
            return;
        }

        string musicPath = chart.ContainsKey("music") ? chart["music"].AsString() : "";
        if (!string.IsNullOrEmpty(musicPath))
        {
            var loaded = GD.Load<AudioStream>(musicPath);
            if (loaded != null)
            {
                Stream = loaded;
            }
            else
            {
                GD.Print("No existing music you talking about");
            }
        }
        else
        {
            GD.Print("No existing music you talking about");
        }

        float delay = chart.ContainsKey("delay") ? chart["delay"].AsSingle() : 0f;
        if (delay > 0f)
        {
            await ToSignal(GetTree().CreateTimer(delay), SceneTreeTimer.SignalName.Timeout);
        }

        if (IsEnable)
        {
            Play();
        }

        GD.Print("sound played");
    }
}