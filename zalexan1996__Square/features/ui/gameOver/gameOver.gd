extends CanvasLayer

signal TryAgain;


func _on_try_again_button_pressed():
	TryAgain.emit()
