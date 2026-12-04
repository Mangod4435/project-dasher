using System.Linq;
using Godot;
using Godot.Collections;

public partial class Parsing : RefCounted
{
	Dictionary<string, Variant> currentChart = new Godot.Collections.Dictionary<string, Variant>();
	public void parse()
	{
		string[][] chartPlainText = [];
		var chartFile = FileAccess.Open("res://Charts/ChartTest.chart", FileAccess.ModeFlags.Read);
		foreach (string i in chartFile.GetAsText().Split(["\n"], System.StringSplitOptions.None))
		{
			int j = 0;
			chartPlainText[j] = tokenizer(i);
		}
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
}
