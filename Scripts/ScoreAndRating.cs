using System.Collections.Generic;
using Godot;

public partial class ScoreAndRating : Node
{
    public string CurrentSong;
    public int CurrentScore;
    public int Rating;

    public Dictionary<string, int> HighScore = new()
    {
        ["placeholder"] = 0
    };

    public void OnSongFinish(string song, int score)
    {
        CurrentSong = song;
        if (HighScore.TryGetValue(song, out int high) && CurrentScore > high)
        {
            Rating += (score - high) * 10;
        }
    }
}