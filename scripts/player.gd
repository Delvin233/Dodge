extends Area2D

signal hit

@onready var player: Area2D = $"."
@onready var animated_player := $AnimatedSprite2D
@export var speed: int

var screen_size 


func _ready() -> void:
	screen_size = get_viewport_rect().size
	hide()
	player.body_entered.connect(_on_body_entered)

func _physics_process(delta: float) -> void:
	var velocity = Vector2.ZERO

	if Input.is_action_pressed("ui_up"):
		velocity.y -= 1
		animated_player.animation = "up"
		animated_player.flip_v = false
	if Input.is_action_pressed("ui_down"):
		velocity.y += 1
		animated_player.animation = "up"
		animated_player.flip_v = true
	if Input.is_action_pressed("ui_left"):
		velocity.x -= 1
		animated_player.animation = "walk"
		animated_player.flip_h = true
	if Input.is_action_pressed("ui_right"):
		velocity.x += 1
		animated_player.animation = "walk"
		animated_player.flip_h = false
	
	if velocity.length() > 0:
		velocity = velocity.normalized() * speed 
		get_node("AnimatedSprite2D").play()			# $ is get_node() under the hood
	else:
		animated_player.stop()

	position += velocity * delta
	position = position.clamp(Vector2.ZERO, screen_size)

func _on_body_entered(_body):
	hide()
	hit.emit()
	# NOTE: the aim of the set_deferred is that the emit signal is emitted once, so that even on death, it wont ploy over and over
	$CollisionShape2D.set_deferred("disabled", true)

func start(pos):
	position = pos
	show()

	$CollisionShape2D.disabled = false
