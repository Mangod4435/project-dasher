using System.Linq;
using Godot;
using Godot.Collections;

public partial class Parsing : RefCounted
{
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
