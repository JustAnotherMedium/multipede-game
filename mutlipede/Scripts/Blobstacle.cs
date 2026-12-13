using Godot;
using System;

public partial class Blobstacle : Area2D
{
	int health = 3;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		SetProperPos(GlobalPosition);
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		
	}

	public void SetProperPos(Vector2 globalPosition)
	{
		float x = (globalPosition.X - 8f) / 16f;
		float y = (globalPosition.Y - 8f) / 16f;

		x = 16f * Mathf.Round(x) + 8f;
		y = 16f * Mathf.Round(y) + 8f;

		GlobalPosition = new Vector2(x, y);
	}
}
