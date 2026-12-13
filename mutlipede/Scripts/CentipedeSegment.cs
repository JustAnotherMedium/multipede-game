using Godot;
using Godot.Collections;
using System;
using System.Collections.Generic;


public partial class CentipedeSegment : Area2D
{
	//[Export]
	CentipedeSegment front; // The segment that is being followed, null if this is the head
	//[Export]
	CentipedeSegment back; // the segment following, null if this is the tail

	private float turn_Y = -8; // the y coordinate at which this body turned downwards to upwards
	// it is set to negative 8 so that on instantiation (which happens outside of screen) it will automatically travel down to screenspace before working

	// State machine
	//[Export]
	private bool isHead = false;
	private bool isDown = true;
	private bool isLeft;
	//[Export]
	private Vector2 currentDir; // This will only ever be the Vector2 constants Left, Right, Up, Down

	// Checks
	private Area2D frontCheck;
	private Area2D leftCheck;
	private Area2D rightCheck;
	// Clipping with borders causes many pathfinding issues, this is the fix for that

	private const float SPEED = 100; // This will be kept somewhere else later, for changing speeds
	private const float MIN_VERT_TRAVEL = 16; // Minimum amount of time the body must travel vertically before it can start attempting to turn again

	Polygon2D headDeco; // This will be replaced with actual sprites later
	private PackedScene blob = ResourceLoader.Load<PackedScene>("res://Scenes/blobstacle.tscn");

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		SetDir(Vector2.Down);
		//SetDir(currentDir);

		// This will be replaced with actual sprites later
		headDeco = GetNode<Polygon2D>("MeshInstance2D/Head");
		headDeco.Visible = isHead;

		frontCheck = GetNode<Area2D>("Front");
		rightCheck = GetNode<Area2D>("Right");
		leftCheck = GetNode<Area2D>("Left");
	}

	private const int STEPPER_LIMIT = 0;
	private int stepper = 0;

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		/*
			isDown and isLeft govern turning behaviour
			when facing up or down isLeft is used to turn left or right
			when facing left or right isDown is used to 
		*/

		// Stepper is here to help me debug, it skips executions for STEPPER_LIMIT frames and i can essentially go frame by frame
		if (stepper < STEPPER_LIMIT) 
		{ 
			stepper++;
			return; 
		}
		else { stepper = 0; }

		
		GlobalPosition += currentDir * Mathf.Floor(SPEED * (float) delta);

		// Checks if going left or right and hitting a wall, switches horizontal heading and turns up or down
		if (currentDir == Vector2.Left || currentDir == Vector2.Right)
		{
			if (frontCheck.HasOverlappingAreas())
			{
				// GD.Print("There is something ahead!");
				isLeft = !isLeft;
				if (isDown) SetDir(Vector2.Down);
				else SetDir(Vector2.Up);
				turn_Y = GlobalPosition.Y;
			}
			else
			{
				MatchY();
				CorrectX();
			}
		}

		// Checks if going up or down and hitting a wall, turns left or right based on heading
		else if (currentDir == Vector2.Up)
		{
			if (GlobalPosition.Y <= turn_Y - MIN_VERT_TRAVEL)
			{
				if (isLeft && !leftCheck.HasOverlappingAreas())
				{
					SetDir(Vector2.Left);
				}
				else if (!isLeft && !rightCheck.HasOverlappingAreas())
				{
					SetDir(Vector2.Right);
				}
			}
			
			// Screenborders have hitboxes on layer 1
			// this part checks for that, and turns to make sure the centipede never leaves screen
			if (frontCheck.HasOverlappingAreas())
			{
				Array<Area2D> areas = frontCheck.GetOverlappingAreas();
				foreach (Area2D a in areas)
				{
					if (a.CollisionLayer == 1)
					{
						// GD.Print("BORDER!");
						isDown = true;
						if (isLeft) SetDir(Vector2.Left);
						else SetDir(Vector2.Right);
					}
				}
			}
		}
		else if (currentDir == Vector2.Down)
		{
			if (GlobalPosition.Y >= turn_Y + MIN_VERT_TRAVEL) // Down is positive Y in godot
			{
				// When facing downward leftCheck is on the right
				if (isLeft && !rightCheck.HasOverlappingAreas())
				{
					SetDir(Vector2.Left);
				}
				else if (!isLeft && !leftCheck.HasOverlappingAreas())
				{
					SetDir(Vector2.Right);
				}
			}

			// Screenborders have hitboxes on layer 1
			// this part checks for that, and turns to make sure the centipede never leaves screen
			if (frontCheck.HasOverlappingAreas() && GlobalPosition.Y > 0)
			{
				Array<Area2D> areas = frontCheck.GetOverlappingAreas();
				foreach (Area2D a in areas)
				{
					if (a.CollisionLayer == 1)
					{
						// GD.Print("BORDER!");
						isDown = false;
						if (isLeft) SetDir(Vector2.Left);
						else SetDir(Vector2.Right);
					}
				}
			}
		}

		else GD.PrintErr("Invalid direction: ", currentDir); // Just in case


		// Check for death
		Array<Area2D> areas2 = GetOverlappingAreas();
		foreach (Area2D a in areas2)
		{
			if (a.CollisionLayer == 4) // Layer 3 is 4, this is probably because collision layers are stored as bits
			{
				Blobstacle b = blob.Instantiate<Blobstacle>();
				GetParent().AddChild(b);
				b.SetProperPos(GlobalPosition);

				GameManager.AddScore(100);
				SfxManager.BoomSFX();

				front?.BackDead();
				back?.FrontDead();
				a.QueueFree();
				QueueFree();
			}
		}

		// we do not have enough time for sprite work
		headDeco.Visible = isHead;
		
	}

	private void SetDir(Vector2 dir)
	{
		currentDir = dir;

		switch (dir)
		{
			// for some reason it doesnt let me just put Vector.Left here
			case Vector2(-1, 0): // Equivalent to Vector2.Left
				GlobalRotationDegrees = -180;
				break;
			
			case Vector2(1, 0): // Equivalent to Vector2.Right
				GlobalRotationDegrees = 0;
				break;
			
			case Vector2(0, -1): // Equivalent to Vector2.Up
				GlobalRotationDegrees = -90;
				break;

			case Vector2(0, 1): // Equivalent to Vector2.Down
				GlobalRotationDegrees = 90;
				break;

			default:
				GlobalRotationDegrees = 45; // clearly signals that something went wrong
				currentDir = Vector2.Zero;
				break;
		}
	}

	private void MatchY()
	{
		if(isHead || front == null) return;
		if (front.GetY() == -1 || GlobalPosition.Y == front.GlobalPosition.Y) return;

		GlobalPosition = new Vector2(GlobalPosition.X, front.GetY());
	}

	/* // buggy
	private void CorrectX()
	{
		if (isHead) { return; }

		float frontX = front.GetX();
		if (frontX == -1 || Mathf.Abs(frontX - GlobalPosition.X) == 16) { return; }
		else
		{
			float difference = 16 - Mathf.Abs(frontX - GlobalPosition.X);
			if (currentDir == Vector2.Right) GlobalPosition = new Vector2(GlobalPosition.X - difference, GlobalPosition.Y);
			else if (currentDir == Vector2.Left) GlobalPosition = new Vector2(GlobalPosition.X + difference, GlobalPosition.Y);
		}
	}*/

	// this other method works now
	private void CorrectX()
	{
		if (isHead) return;

		float frontX = front.GetX();
		if (frontX == -1) return;
		//GD.Print(frontX - GlobalPosition.X);
		if (currentDir == Vector2.Right && frontX - GlobalPosition.X != 16)
		{
			float difference = 16 - (frontX - GlobalPosition.X);
			//GD.Print("Correcting Right: " + difference);
			GlobalPosition = new Vector2(GlobalPosition.X - difference, GlobalPosition.Y);
		}
		else if (currentDir == Vector2.Left && frontX - GlobalPosition.X != -16)
		{
			float difference = -16 - (frontX - GlobalPosition.X);
			//GD.Print("Correcting Left: " + difference);
			GlobalPosition = new Vector2(GlobalPosition.X - difference, GlobalPosition.Y);
		}
		else return;
	}

	protected float GetY()
	{
		// we dont want to do this while turning
		if (currentDir == Vector2.Up || currentDir == Vector2.Down) { return -1; }
		return GlobalPosition.Y;
	}

	protected float GetX()
	{
		// we dont want to do this while turning
		if (currentDir == Vector2.Up || currentDir == Vector2.Down) { return -1; }
		return GlobalPosition.X;
	}

	protected bool GetLeft() { return isLeft; }

	// You must carry on my legacy young one
	protected void FrontDead()
	{
		// GD.Print("Oh no");
		front = null;
		isHead = true;

		// turn around
		isLeft = !isLeft;
		if (isDown) SetDir(Vector2.Down);
		else SetDir(Vector2.Up);
		turn_Y = GlobalPosition.Y;
	}

	protected void BackDead() { back = null; }

	public void SetFront(CentipedeSegment f) { front = f; }
	public void SetBack(CentipedeSegment b) { back = b; }
	public void IsHead() { isHead = true; }
	public void HorzDir(bool dir) { isLeft = dir; }

	private int num;
	public void setNum(int n) { num = n; }
	public int getNum() { return num; }
}
