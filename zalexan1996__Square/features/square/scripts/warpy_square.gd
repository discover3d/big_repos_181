class_name WarpySquare extends CharacterBody2D

var king_square: CharacterBody2D;

var is_enabled = false

func enable():
	$Camera2D.enabled = true
	$basic_player_movement_component.enable()
	$square_reclamation_component.set_process_input(true)
	is_enabled = true
	
func disable():
	$Camera2D.enabled = false
	$basic_player_movement_component.disable()
	$square_reclamation_component.set_process_input(false)
	is_enabled = false
	
func _physics_process(delta):
	$rotation_component.direction = sign(velocity.x)
	if !is_on_floor():
		$rotation_component.enable_rotation()
	else:
		$rotation_component.disable_rotation()
		$rotation_component.rotate_to(PI / 2, 0.4)
	$velocity_component.move(self)

func _on_square_reclamation_component_reclaim():
	disable()
	king_square.enable()


func _input(event):
	if is_enabled && event.is_action_released("Portal"):
		$portal_placer_component.place_portal(position)
