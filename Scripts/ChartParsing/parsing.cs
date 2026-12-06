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
				var currentNote = new List<float>(str.Length);
				foreach (string token in str)
					currentNote.Add(float.Parse(token, NumberStyles.Float, CultureInfo.InvariantCulture));
				note.Add(currentNote.ToArray());
				continue;
			}

			switch (str[0])
			{
				case "name":
					name = string.Join(" ", str[1..]);
					break;
				case "tempo":
					tempo = float.Parse(str[1], NumberStyles.Float, CultureInfo.InvariantCulture);
					break;
				case "delay":
					delay = float.Parse(str[1], NumberStyles.Float, CultureInfo.InvariantCulture);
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
		chart["music"] = mus_path;
		chart["notes"] = note;
		return chart;
	}
}
