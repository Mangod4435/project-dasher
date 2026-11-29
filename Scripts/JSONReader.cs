using Godot;
using Godot.Collections;

public static class JSONReader
{
    public static Dictionary LoadJson(string path)
    {
        if (!FileAccess.FileExists(path))
        {
            GD.Print($"File {path} doesn't exist");
            return null;
        }

        string jsonText = FileAccess.GetFileAsString(path);
        var json = new Json();
        Error err = json.Parse(jsonText);
        if (err != Error.Ok)
        {
            GD.Print($"Failed to parse json({path}): {err}");
            return null;
        }

        return json.Data.AsGodotDictionary();
    }
}