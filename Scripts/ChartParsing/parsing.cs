using System.Collections.Generic;
using System.Globalization;
using Godot;

public partial class Parsing : RefCounted
{
	public static Variant parse(string path)
	{
		if (!FileAccess.FileExists(path))
		{
			GD.PrintErr($"Chart file does not exist: {path}");
			return EmptyChart();
		}

		using var chart_file = FileAccess.Open(path, FileAccess.ModeFlags.Read);
		if (chart_file == null)
		{
			GD.PrintErr($"Failed to open chart file: {path} (error {FileAccess.GetOpenError()})");
			return EmptyChart();
		}

		var chart_plain_text = new List<string[]>();
		foreach (string line in chart_file.GetAsText().Split('\n'))
			chart_plain_text.Add(tokenizer(line.TrimEnd('\r')));

		return get_chart_dict(chart_plain_text);
	}

	public static string[] tokenizer(string input)
	{
		var currentToken = "";
		var tokens = new List<string>();

		foreach (char c in input)
		{
			if (c == ' ')
			{
				if (currentToken.Length > 0) tokens.Add(currentToken);
				currentToken = "";
			}
			else
			{
				currentToken += c;
			}
		}

		if (currentToken.Length > 0) tokens.Add(currentToken);

		return tokens.ToArray();
	}

	private static Godot.Collections.Dictionary<Variant, Variant> EmptyChart() =>
		new Godot.Collections.Dictionary<Variant, Variant>();

	private static Variant get_chart_dict(List<string[]> strings)
	{
		string name = "";
		float tempo = 0f;
		float delay = 0f;
		string mus_path = "";
		var note = new Godot.Collections.Array<float[]>();
		bool in_note_block = false;

		foreach (string[] str in strings)
		{
			if (str.Length == 0) continue;

			if (str[0] == "/note")
			{
				in_note_block = false;
				continue;
			}

			if (in_note_block)
			{
				var currentNote = new List<float>(4);
				bool valid = true;

				for (int k = 0; k < str.Length && k < 4; k++)
				{
					if (!float.TryParse(str[k], NumberStyles.Float, CultureInfo.InvariantCulture, out float value))
					{
						GD.PrintErr($"Invalid note value: '{str[k]}'");
						valid = false;
						break;
					}
					currentNote.Add(value);
				}

				if (valid && currentNote.Count > 0) note.Add(currentNote.ToArray());
				continue;
			}

			switch (str[0])
			{
				case "name":
					name = string.Join(" ", str[1..]);
					break;
				case "tempo":
					if (str.Length >= 2 && float.TryParse(str[1], NumberStyles.Float, CultureInfo.InvariantCulture, out float t))
						tempo = t;
					else
						GD.PrintErr("tempo: invalid or missing value");
					break;
				case "delay":
					if (str.Length >= 2 && float.TryParse(str[1], NumberStyles.Float, CultureInfo.InvariantCulture, out float d))
						delay = d;
					else
						GD.PrintErr("delay: invalid or missing value");
					break;
				case "music":
					mus_path = string.Join(" ", str[1..]);
					break;
				case "note":
					in_note_block = true;
					break;
			}
		}

		var chart = new Godot.Collections.Dictionary<Variant, Variant>();
		chart["name"] = name;
		chart["tempo"] = tempo;
		chart["delay"] = delay;
		chart["path"] = mus_path;
		chart["note"] = note;
		return chart;
	}
}
