using Godot;
using System;
using System.Runtime.CompilerServices;

public partial class Bullet : Area2D
{
	private const float SPEED = 500;
	private const float Y_MAX = -10; // down is positive Y

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		GlobalPosition += Vector2.Up * Mathf.Floor(SPEED * (float) delta);

		if (GlobalPosition.Y < Y_MAX) { QueueFree(); }
	}
}
