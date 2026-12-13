using Godot;
using System;

public partial class GameManager : Control
{
	private static int score = 0;
	private static GameManager instance = null;

	[Export]
	public Label scoreLabel;

	[Export]
	public Label livesLabel;

	public override void _Ready() { instance = this; }

	public override void _Process(double delta)
	{
		//instance = this;
	}

	public static void AddScore(int add)
	{
		score += add;
		instance.scoreLabel.Text = "Score: " + score;
		SfxManager.ScoreSFX();
	}

	
}
