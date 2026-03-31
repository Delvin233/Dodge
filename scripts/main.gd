extends Node

@onready var player: Area2D = $Player
@onready var mob_timer: Timer = $MobTimer
@onready var score_timer: Timer = $ScoreTimer
@onready var start_timer: Timer = $StartTimer
@onready var main: Node = $"."

@export var mob_scene: PackedScene

var score

func _ready() -> void:
	player.hit.connect(game_over)
	mob_timer.timeout.connect(_on_mob_timer_timeout)
	score_timer.timeout.connect(_on_score_timer_timeout)
	start_timer.timeout.connect(_on_start_timer_timeout)
	$HUD.start_game.connect(new_game)
	pass

func game_over():
	$ScoreTimer.stop()
	$MobTimer.stop()
	$HUD.show_game_over()
	$Music.stop()
	$DeathSound.play()

func new_game():
	score = 0
	$HUD.update_score(score)
	$HUD.show_message("Get Ready")	
	get_tree().call_group("mobs", "queue_free")

	$Player.start($StartPosition.position)
	$StartTimer.start()

	$Music.play()

func _on_mob_timer_timeout():
# Create a new instance of the Mob scene.
	var mob = mob_scene.instantiate()

	# Choose a random location on Path2D.
	var mob_spawn_location = $MobPath/MobSpawnLocation
	mob_spawn_location.progress_ratio = randf()

	# Set the mob's position to the random location.
	mob.position = mob_spawn_location.position

	# Set the mob's direction perpendicular to the path direction.
	var direction = mob_spawn_location.rotation + PI / 2

	# Add some randomness to the direction.
	direction += randf_range(-PI / 4, PI / 4)
	mob.rotation = direction

	# Choose the velocity for the mob.
	var velocity = Vector2(randf_range(150.0, 250.0), 0.0)
	mob.linear_velocity = velocity.rotated(direction)

	# Spawn the mob by adding it to the Main scene.
	add_child(mob)
	pass

func _on_score_timer_timeout():	
	score += 1
	$HUD.update_score(score)
	pass

func _on_start_timer_timeout():
	$MobTimer.start()
	$ScoreTimer.start()
	pass
