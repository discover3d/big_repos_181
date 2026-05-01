extends Control

signal Begin;
signal Quit;

# Called when the node enters the scene tree for the first time.
func _ready():
	pass # Replace with function body.


# Called every frame. 'delta' is the elapsed time since the previous frame.
func _process(delta):
	pass
	
func _physics_process(delta):
	$Star1.rotate(PI / 4.1 * delta)
	$Star2.rotate(PI / 4.2 * delta)
	$Swirl1.rotate(PI / 4.0 * delta)
	$Swirl2.rotate(PI / 3.9 * delta)


func _on_begin_pressed():
	Begin.emit()

func _on_quit_pressed():
	Quit.emit()
