extends Node2D

var gameOverScene = preload('res://features/ui/gameOver/gameOver.tscn')
var endLevelScene = preload('res://features/ui/endLevel/endLevel.tscn')

var starsCollected = 0;

@export var level_squares = []
var current_square = null

func _ready():
	current_square = level_squares[0]
	
	get_node(current_square).Died.connect(_on_character_body_2d_died)
	get_node(current_square).StarCollected.connect(_on_character_body_2d_star_collected)
	$HUD.reset()
	
	for s in level_squares:
		get_node(s).disable()
	get_node(current_square).enable()
	
	
func _on_character_body_2d_star_collected():
	$HUD.addStar()
	starsCollected += 1

func _on_character_body_2d_died():
	var gameOver = gameOverScene.instantiate()
	gameOver.TryAgain.connect(reset);
	add_child(gameOver)

func reset():
	get_tree().reload_current_scene()

func _on_end_zone_end():
	get_node(level_squares[0]).queue_free()
	var endLevel = endLevelScene.instantiate()
	endLevel.Quit.connect(_on_end_level_quit)
	endLevel.Retry.connect(_on_end_level_retry)
	endLevel.Continue.connect(_on_end_level_continue)
	endLevel.reset(get_node(level_squares[0]).score)
	var script = get_script()
	var path = script.get_path()
	ScoreService.updateScore(LevelService.currentLevel, starsCollected)
	PersistenceService.save()
	add_child(endLevel)

func _on_end_level_continue():
	LevelService.loadNextLevel()
	
func _on_end_level_quit():
	get_tree().quit()

func _on_end_level_retry():
	reset()

func _process(delta):
	if Input.is_action_just_pressed("Escape"):
		pause()

func _input(event):
	if Input.is_action_just_released("Next"):
		next_character();
		
func pause():
	$PauseMenu.visible = true
	get_node(level_squares[0]).pause()

func resume():
	$PauseMenu.visible = false
	get_node(level_squares[0]).resume()

func _on_pause_menu_close():
	resume()

func _on_pause_menu_quit_game():
	SceneSwitcher.change_scene('res://features/ui/ui.tscn')

func _on_pause_menu_retry_level():
	reset()

func next_character():
	if level_squares.size() == 0:
		return
	var old_index = level_squares.find(current_square)
	var new_index = (old_index + 1) % level_squares.size()
	
	if old_index != new_index:
		get_node(current_square).disable()
		get_node(level_squares[new_index]).enable()
		current_square = level_squares[new_index]
