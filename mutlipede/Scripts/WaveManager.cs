using Godot;
using System;

public partial class WaveManager : Node
{

	private PackedScene centipedeS = ResourceLoader.Load<PackedScene>("res://Scenes/centipede_segment.tscn");

	private const int LENGTH = 8;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		SpawnCentipedes(11);
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	public void SpawnCentipedes(int amt)
	{
		amt = Mathf.Min(amt, 24);
		amt = Mathf.Max(amt, 1);

		float spawnsDist = 25f / (amt + 1);
		for (int i = 0; i < amt; i++)
		{
			float spawnPosX = GetGridPos(spawnsDist * (i + 1) - 1);

			CentipedeSegment front = centipedeS.Instantiate<CentipedeSegment>();
			AddChild(front);
			front.GlobalPosition = new Vector2(spawnPosX, -8);
			front.IsHead();
			front.SetFront(null);
			
			bool left = Mathf.RoundToInt(GD.RandRange(0, 1)) == 0;
			front.HorzDir(left);

			for (int j = 0; j < LENGTH - 1; j++)
			{
				float spawnPosY = -24 - (16 * j);
				CentipedeSegment seg = centipedeS.Instantiate<CentipedeSegment>();
				AddChild(seg);
				seg.GlobalPosition = new Vector2(spawnPosX, spawnPosY);

				seg.HorzDir(left);
				front.SetBack(seg);
				seg.SetFront(front);
				front = seg;
			}
		}
	}

	private float GetGridPos(float x)
	{
		x = 16f * Mathf.Round(x) + 8f;
		return x;
	}
}
