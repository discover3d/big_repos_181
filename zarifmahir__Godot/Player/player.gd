extends CharacterBody2D

signal healthchanged
@export var speed: int = 70
@onready var animations = $AnimationPlayer
@onready var hurtColor = $Sprite2D/ColorRect
@onready var effects = $effects
@onready var hurtbox = $hurtbox
@export var maxHealth = 3
@onready var currentHealth: int = maxHealth
@onready var hurtTimer = $hurttimer

@export var knockbackpower: int = 500
var ishurt: bool = false


func _ready() -> void:
	effects.play("RESET")
func handleInput():
	var moveDirection = Input.get_vector("ui_left", "ui_right", "ui_up", "ui_down")
	velocity = moveDirection*speed

func updateAnimation():
	if velocity.length() == 0:
		if animations.is_playing():
			animations.stop();
	else:
		var direction = "Down"
		if velocity.x<0: direction = "Left"
		elif velocity.x>0: direction = "Right"
		elif velocity.y<0: direction = "Up"
		animations.play("Walk" + direction)
	
func _physics_process(delta: float) -> void:
	handleInput()
	move_and_slide()
	updateAnimation()
	if !ishurt:
		for Area in hurtbox.get_overlapping_areas():
			if Area.name == "hitbox":
				hurtbyenemy(Area)
	
func hurtbyenemy(area):
	currentHealth -= 1
	if currentHealth <0:
		currentHealth = maxHealth
	healthchanged.emit(currentHealth)
	ishurt = true
	knockback(area.get_parent().velocity)
	effects.play("hurtBlink")
	hurtTimer.start()
	await hurtTimer.timeout
	effects.play("RESET")
	ishurt = false

func _on_hurtbox_area_entered(area: Area2D) -> void:
	pass
func knockback(enemyVelocity: Vector2):
	var knockbackDirection = (enemyVelocity-velocity).normalized()*knockbackpower
	velocity = knockbackDirection
	print_debug(velocity)
	print_debug(position)
	move_and_slide()
	print_debug(position)
	print_debug(" ")


func _on_hurtbox_area_exited(area: Area2D) -> void:
	pass
