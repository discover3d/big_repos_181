extends CharacterBody2D

@export var speed = 35
@export var limit = 0.5
@export var endPoint: Marker2D


@onready var animations = $AnimationPlayer

var startPosition
var endPosition

func _ready() -> void:
	startPosition = position
	endPosition = endPoint.global_position
	
func changedirection():
	var temp = endPosition
	endPosition = startPosition
	startPosition = temp

func updateAnimation():
	if velocity.length() == 0:
		if animations.is_playing():
			animations.stop();
	else:
		var direction = "down"
		if velocity.x<0: direction = "left"
		elif velocity.x>0: direction = "right"
		elif velocity.y<0: direction = "up"
		animations.play("Walk" + direction)
	
func updateVelocity():
	var moveDirection = endPosition - position
	if moveDirection.length() < limit:
		changedirection()
		
	velocity = moveDirection.normalized()*speed


		

func _physics_process(delta: float) -> void:
	updateVelocity()
	move_and_slide()
	updateAnimation()
