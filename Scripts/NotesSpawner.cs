using System.Runtime.CompilerServices;
using Godot;
using Godot.Collections;

public partial class NotesSpawner : Node2D
{
	[Export]
	public string ThisChartPath = "res://Charts/ChartTest.chart";

	public Dictionary Chart { get; private set; }
	private float delay;
	private float oneBeat;

	public override void _Ready()
	{
		Chart = (Dictionary)Parsing.parse(ThisChartPath);
		if (Chart == null)
		{
			GD.Print($"NotesSpawner: failed to load chart '{ThisChartPath}'");
			return;
		}

		float tempo = Chart.ContainsKey("tempo") ? Chart["tempo"].AsSingle() : 120f;
		if (tempo <= 0f) tempo = 120f;
		oneBeat = 600f / tempo;
		delay = (float)Chart["delay"] * 1000;

		var notes = Chart["notes"].AsGodotArray();
		var noteScene = GD.Load<PackedScene>("res://Scenes/Note.tscn");
		int noteId = 0;

		foreach (float[] note in notes)
		{
			if (note.Length < 2)
			{
				GD.PrintErr($"NotesSpawner: skipping malformed note (expected at least 2 values, got {note.Length})");
				continue;
			}

			var templ = (Node2D)noteScene.Instantiate();

			float species = note[0];
			if (species == 1)
			{
				float end = note.Length > 3 ? note[3] : 0f;
				if (end == 0)
					SetupTap(templ, noteId);
				else
					SetupHold(templ, end, noteId);
			}

			float beat = note[1];
			var outputPos = new Vector2((oneBeat * beat * 100f) + delay, 0f);

			int y = note.Length > 2 ? (int)note[2] : 0;
			switch (y)
			{
				case 0: outputPos.Y = 360f; break;
				case 1: outputPos.Y = 240f; break;
				case 2: outputPos.Y = 480f; break;
			}

			templ.Position = outputPos;
			AddChild(templ);
			noteId++;
		}
	}

	private void SetupTap(Node2D templ, int id)
	{
		templ.Name = $"Note {id}";
		FreeUnexcludedChild(templ, "Tap");
		var tap = templ.GetNodeOrNull<Node2D>("Tap");
		if (tap != null)
		{
			tap.Position = Vector2.Zero;
		}
	}

	private void SetupHold(Node2D templ, float endBeats, int id)
	{
		templ.Name = $"Note Hold {id}";
		FreeUnincludedChild(templ, new[] { "Tail", "Head", "End" });

		var tail = templ.GetNodeOrNull<Node2D>("Tail");
		var head = templ.GetNodeOrNull<Node2D>("Head");
		var end = templ.GetNodeOrNull<Node2D>("End");

		if (tail != null) tail.Position = Vector2.Zero;
		if (head != null) head.Position = Vector2.Zero;
		if (end != null) end.Position = Vector2.Zero;

		if (tail != null)
		{
			var tailSprite = tail.GetNodeOrNull<Node2D>("Tail");
			var tailCol = tail.GetNodeOrNull<CollisionShape2D>("TailCollision");

			float lengthPx = oneBeat * endBeats * 100f;

			tail.Position = new Vector2(lengthPx, 0f);

			if (tailSprite != null)
			{
				tailSprite.Position = new Vector2(-lengthPx / 2f, tailSprite.Position.Y);
				tailSprite.Scale = new Vector2(lengthPx / 400f, tailSprite.Scale.Y);
			}

			if (tailCol != null)
			{
				tailCol.Position = new Vector2(-lengthPx, tailCol.Position.Y);
				if (tailCol.Shape is SegmentShape2D seg)
				{
					seg.B = new Vector2(lengthPx, seg.B.Y);
				}
			}

			if (end != null) end.Position = new Vector2(lengthPx, 0f);
		}
	}

	private void FreeUnexcludedChild(Node parent, string except)
	{
		foreach (var child in parent.GetChildren())
		{
			if (child.Name.ToString() != except)
			{
				child.QueueFree();
			}
		}
	}

	private void FreeUnincludedChild(Node parent, string[] exceptArr)
	{
		foreach (var child in parent.GetChildren())
		{
			if (System.Array.IndexOf(exceptArr, child.Name.ToString()) < 0)
			{
				child.QueueFree();
			}
		}
	}
}