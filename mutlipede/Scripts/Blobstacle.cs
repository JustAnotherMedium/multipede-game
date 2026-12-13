using Godot;
using Godot.Collections;
using System;

public partial class Blobstacle : Area2D
{
	int health = 3;

	Node2D[] damageStates = new Node2D[3];

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		SetProperPos(GlobalPosition);

		for (int i = 1; i <= 3; i++)
		{
			damageStates[i - 1] = GetNode<Node2D>(i + " out of 3");
		}
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		Array<Area2D> areas = GetOverlappingAreas();
		foreach (Area2D a in areas)
		{
			if (a.CollisionLayer == 4) // Layer 3 is 4, this is probably because collision layers are stored as bits
			{
				a.QueueFree();
				health -= 1;

				if (health > 0)
				{
					for (int i = 1; i <= 3; i++)
					{
						if (i == health) damageStates[i - 1].Visible = true;
						else damageStates[i - 1].Visible = false;
					}
					SfxManager.HitSFX();
				}
				else 
				{
					GameManager.AddScore(10);
					SfxManager.BoomSFX();
					QueueFree();
				}
			}
		}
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
