using Godot;
// using System;


public partial class Player : Area2D
{
	[Export]
	public int Speed { get; set; } = 400;

	[Signal]
	public delegate void HitEventHandler();

	public Vector2 ScreenSize;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		ScreenSize = GetViewportRect().Size;
		Hide();
		BodyEntered += OnBodyEntered;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		var animation2d = GetNode<AnimatedSprite2D>("AnimatedSprite2D");

		var velocity =  Vector2.Zero;
		if (Input.IsActionPressed("ui_left")){
			velocity.X -= 1;
			animation2d.Animation = "walk";
			animation2d.FlipH = true;

		}
		if (Input.IsActionPressed("ui_right")){
			velocity.X += 1;
			animation2d.Animation = "walk";
			animation2d.FlipH = false;
		}
		if (Input.IsActionPressed("ui_up")){
			velocity.Y -= 1;
			animation2d.Animation = "up";
			animation2d.FlipV = false;
		}
		if (Input.IsActionPressed("ui_down")){
			velocity.Y += 1;
			animation2d.Animation = "up";
			animation2d.FlipV = true;
		}

		// var animation2d = GetNode<AnimatedSprite2D>("AnimatedSprite2D");
		if (velocity.Length() > 0)
		{
			velocity = velocity.Normalized() * Speed;
			animation2d.Play();
		}
		else 
		{
			animation2d.Stop();
		}

		Position += velocity * (float)delta;
		Position = new Vector2(
				x: Mathf.Clamp(Position.X, 0, ScreenSize.X),
				y: Mathf.Clamp(Position.Y, 0, ScreenSize.Y)
		);
	}

	private void OnBodyEntered(Node2D body)
	{
		Hide();
		EmitSignal(SignalName.Hit);
		GetNode<CollisionShape2D>("CollisionShape2D").SetDeferred(CollisionShape2D.PropertyName.Disabled, true);
	}

	public void Start(Vector2 position)
	{
		Position = position;
		Show();
		GetNode<CollisionShape2D>("CollisionShape2D").Disabled =  false;
	}
}
