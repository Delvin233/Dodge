using Godot;
// using System;
using System.Diagnostics.CodeAnalysis;

public partial class Main : Node
{
	[Export]
	public PackedScene MobScene {get; set;}
	
	private Player _player;
	private Timer _mob;
	private Timer _scoreTimer;
	private Timer _startTimer;
	private Hud _hud;	
	private int _score;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		_player = GetNode<Player>("Player");
		_mob = GetNode<Timer>("MobTimer");
		_scoreTimer = GetNode<Timer>("ScoreTimer");
		_startTimer = GetNode<Timer>("StartTimer");
		_hud = GetNode<Hud>("HUD");

		_player.Hit += GameOver;
		_mob.Timeout += OnMobTimerTimeout;
		_scoreTimer.Timeout += OnScoreTimerTimeout;
		_startTimer.Timeout += OnStartTimerTimeout;
		_hud.StartGame += NewGame;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	public void GameOver()
	{
		GetNode<Timer>("MobTimer").Stop();
		GetNode<Timer>("ScoreTimer").Stop();
		_hud.ShowGameOver();
	}
	
	public void NewGame()
	{
		_score = 0;
		
		var player = GetNode<Player>("Player");
		var startpos = GetNode<Marker2D>("StartPosition");
		player.Start(startpos.Position);
		
		GetNode<Timer>("StartTimer").Start();

		_hud.UpdateScore(_score);
		_hud.ShowMessage("Get Ready!");

		GetTree().CallGroup("mobs", Node.MethodName.QueueFree);
	}

	public void OnScoreTimerTimeout()
	{
		_score ++;
		_hud.UpdateScore(_score);
	}

	public void OnStartTimerTimeout()
	{
		_mob = GetNode<Timer>("MobTimer");
		_mob.Start();
		
		_scoreTimer = GetNode<Timer>("ScoreTimer");
		_scoreTimer.Start();
	}

	private void OnMobTimerTimeout()
	{
		// Create a new instance of the Mob scene.
		var mob = MobScene.Instantiate<Mob>();

		// Choose a random location on Path2D.
		var mobSpawnLocation = GetNode<PathFollow2D>("MobPath/MobSpawnLocation");
		mobSpawnLocation.ProgressRatio = GD.Randf();

		// Set the mob's direction perpendicular to the path direction.
		float direction = mobSpawnLocation.Rotation + Mathf.Pi / 2;

		// Set the mob's position to a random location.
		mob.Position = mobSpawnLocation.Position;

		// Add some randomness to the direction.
		direction += (float)GD.RandRange(-Mathf.Pi / 4, Mathf.Pi / 4);
		mob.Rotation = direction;

		// Choose the velocity.
		var velocity = new Vector2((float)GD.RandRange(150.0, 250.0), 0);
		mob.LinearVelocity = velocity.Rotated(direction);

		// Spawn the mob by adding it to the Main scene.
		AddChild(mob);
	}
}
