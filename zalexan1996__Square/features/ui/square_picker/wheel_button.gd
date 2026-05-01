class_name WheelButton extends Area2D

@export var square_path: String
var disabled_texture = preload('res://features/ui/square_picker/wheel_gray.png')
var old_texture

var square_enabled = false

signal Pressed()

func _ready():
	old_texture = $Sprite2D.texture
	
func _on_input_event(viewport: Node, event: InputEvent, shape_idx):
	if event.is_pressed() && square_enabled:
		Pressed.emit()


func _on_mouse_entered():
	if square_enabled:
		$Sprite2D.scale = Vector2(1.2, 1.2)


func _on_mouse_exited():
	$Sprite2D.scale = Vector2(1.0, 1.0)

func set_square_enabled(newEnabled: bool):
	square_enabled = newEnabled
	if square_enabled:
		$Sprite2D.texture = old_texture
		$CharacterPreview.visible = true
	else:
		$Sprite2D.texture = disabled_texture
		$CharacterPreview.visible = false
