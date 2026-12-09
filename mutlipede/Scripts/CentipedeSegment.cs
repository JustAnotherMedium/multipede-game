using Godot;
using System;


public partial class CentipedeSegment : StaticBody2D
{
	[Export]
	CentipedeSegment front; // The segment that is being followed, null if this is the head

	private Vector2 followPos; // Stores the position that the following segment will reach
	private Vector2 turnPoint; // Stores the position that this segment started a turn at
	/*private Dir turnDir;
	private bool turnFollow; this turning logic is hard to think about
	*/

	private const float SPEED = 8; // This will be kept somewhere else later

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		/*
			FOLLOW: Every fram will teleport it to the follow pos of the front segment

			HEAD_DOWN: Every frame will move forward by SPEED, if encounters an obstacle it will turn downwards

			HEAD_UP: Same as HEAD_DOWN but it turns up
		*/
	}
}


public enum Seg_State
{
	FOLLOW, // Body state, follow the piece ahead of it
	HEAD_DOWN, // Head state, when hitting a wall will turn downwards
	HEAD_UP // Head state, when hitting a wall will turn upwards
}

public enum Dir // Self explanatory, makes specified directions in code more readable
{
	LEFT,
	RIGHT,
	UP,
	DOWN
}
