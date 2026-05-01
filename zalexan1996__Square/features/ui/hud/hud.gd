extends CanvasLayer



# Called when the node enters the scene tree for the first time.
func _ready():
	pass # Replace with function body.


# Called every frame. 'delta' is the elapsed time since the previous frame.
func _process(delta):
	pass

func reset():
		$HBoxContainer/Star1.hide()
		$HBoxContainer/Star2.hide()
		$HBoxContainer/Star3.hide()

func addStar():
	if !$HBoxContainer/Star1.visible:
		$HBoxContainer/Star1.show()
	elif !$HBoxContainer/Star2.visible:
		$HBoxContainer/Star2.show()
	elif !$HBoxContainer/Star3.visible:
		$HBoxContainer/Star3.show()
	
