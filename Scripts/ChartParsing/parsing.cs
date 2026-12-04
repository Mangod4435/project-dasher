using System.Collections.Generic;
using System.Linq;
using Godot;
using Godot.Collections;

public partial class Parsing : RefCounted
{
	Godot.Collections.Dictionary<string, Variant> currentChart = new Godot.Collections.Dictionary<string, Variant>();
	public Variant parse(string path)
	{
		string[][] chart_plain_text = [];
		var chart_file = FileAccess.Open(path, FileAccess.ModeFlags.Read);

		foreach (string i in chart_file.GetAsText().Split(["\n"], System.StringSplitOptions.None))
		{ int j = 0; chart_plain_text[j] = tokenizer(i); j++; }

		var chart_dicted = get_chart_dict(chart_plain_text);
		return chart_dicted;
	}

	public string[] tokenizer(string input)
	{
		var inQuote = false;
		var currentToken = "";
		var tokens = new Array<string>();
		foreach (char c in input)
		{
			if (c == '"') inQuote = !inQuote;
			else if (c == ' ' && !inQuote)
			{
				tokens.Append(currentToken);
				currentToken = "";
			}
			else currentToken += c;
		}

		return tokens.ToArray();
	}

	private Variant get_chart_dict(string[][] strings)
	{
		string name = "";
		int tempo = 0;
		float delay = 0;
		string mus_path = "";
		Array<float[]> note = [];
		bool in_note_block = false;

		foreach (string[] str in strings)
		{
			if (str[0] == "/note") in_note_block = false;

			if (in_note_block)
			{
				// tempo type is WIP
				List<float> currentNote = [];
				currentNote[0] = float.Parse(str[0]); // type which 0 => normal note 1 => tempo change.
				if (2 < str.Length) currentNote[1] = float.Parse(str[1]); // param 1 which is **start beat** of normal note and **target bpm**  of tempo change.
				if (3 < str.Length) currentNote[2] = float.Parse(str[2]); // param 2 which is **y pos**      of normal note and **change time** of tempo change.
				if (4 < str.Length) currentNote[3] = float.Parse(str[3]); // param 3 which is **end time**   of normal note.
				note.Append([.. currentNote]);
			}

			switch (str[0])
			{
				// normal section
				case "name": name = string.Join(" ", str[1..]); break;
				case "tempo": tempo = int.Parse(str[1]); break;
				case "delay": delay = float.Parse(str[1]); break;
				case "music": mus_path = string.Join(" ", str[1..]); break;
				case "note": in_note_block = true; break;
			}
		}
		Godot.Collections.Dictionary<Variant, Variant> chart = [];
		chart["name"] = name;
		chart["tempo"] = tempo;
		chart["delay"] = delay;
		chart["path"] = mus_path;
		chart["note"] = note;
		return chart;
	}
}
