using Godot;
using System;

public partial class Player : Area2D
{
	private Vector2 POS_LIMIT_MIN = new Vector2(6, 214);
	private Vector2 POS_LIMIT_MAX = new Vector2(378, 266);

	private PackedScene bullet = ResourceLoader.Load<PackedScene>("res://Scenes/bullet.tscn");
	private bool canShoot = true;
	private Timer shootCooldown;

	public override void _Ready()
	{
		shootCooldown = GetNode<Timer>("ShootCooldown");
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		GlobalPosition = GetViewport().GetMousePosition();

		Vector2 newPos = GlobalPosition.Max(POS_LIMIT_MIN);
		newPos = newPos.Min(POS_LIMIT_MAX);
		GlobalPosition = newPos;

		if (Input.IsActionPressed("Shoot") && canShoot)
		{
			canShoot = false;
			shootCooldown.Start();

			SfxManager.ShootSFX();

			Bullet b = bullet.Instantiate<Bullet>();
			GetParent().AddChild(b);
			b.GlobalPosition = GlobalPosition;
		}
	}

	public void OnShootCooldownTimeout() { canShoot = true; }
}
