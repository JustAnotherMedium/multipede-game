using Godot;
using System;

public partial class SfxManager : AudioStreamPlayer2D
{
	[Export]
	private AudioStream boom;
	[Export]
	private AudioStream score;
	[Export]
	private AudioStream hit;
	[Export]
	private AudioStream shoot;

	private static SfxManager instance;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		instance = this;
	}

	private void Play(AudioStream a)
	{
		Stream = a;
		PitchScale = (float) GD.RandRange(0.8, 1.2);
		Play();
	}

	public static void BoomSFX()
	{
		instance.Play(instance.boom);
	}

	public static void ScoreSFX()
	{
		instance.Play(instance.score);
	}

	public static void HitSFX()
	{
		instance.Play(instance.hit);
	}

	public static void ShootSFX()
	{
		instance.Play(instance.shoot);
	}
}
