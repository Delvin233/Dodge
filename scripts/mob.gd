extends RigidBody2D

@onready var animated_mob: AnimatedSprite2D = $AnimatedSprite2D

func _ready() -> void:
	var mob_types = Array(animated_mob.sprite_frames.get_animation_names())
	animated_mob.animation = mob_types.pick_random()
	animated_mob.play()
	pass # Replace with function body.

func _on_visible_on_screen_notifier_2d_screen_exited():
	queue_free()
