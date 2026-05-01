extends Node

var levels = [
	{
		'name': 'Level 1',
		'path': 'res://levels/level1/level1.tscn',
		'available_squares': { }
	},
	{
		'name': 'Level 2',
		'path': 'res://levels/level2/level2.tscn',
		'available_squares': { }
	},
	{
		'name': 'Level 3',
		'path': 'res://levels/level3/level3.tscn',
		'available_squares': { }
	},
	{
		'name': 'Level 4',
		'path': 'res://levels/level4/level4.tscn',
		'available_squares': {
			'res://features/square/breaky_square/breaky_square.tscn': 1
		}
	},
	{
		'name': 'Level 5',
		'path': 'res://levels/level5/level5.tscn',
		'available_squares': {
			'res://features/square/breaky_square/breaky_square.tscn': 1
		}
	},
	{
		'name': 'Level 6',
		'path': 'res://levels/level6/level6.tscn',
		'available_squares': {
			'res://features/square/breaky_square/breaky_square.tscn': 1
		}
	},
	{
		'name': 'Level 7',
		'path': 'res://levels/level7/level7.tscn',
		'available_squares': {
			'res://features/square/springy_square/springy_square.tscn': 1,
			'res://features/square/warpy_square/warpy_square.tscn': 1
		}
	},
	{
		'name': 'Level 8',
		'path': 'res://levels/level8/level8.tscn',
		'available_squares': {
			'res://features/square/springy_square/springy_square.tscn': 1
		}
	},
]
var currentLevel = -1;

func getLevelCount():
	return levels.size();
	
func getLevel(index: int):
	return levels[index].path;
	
func getLevelIndex(level: String):
	return levels.find(level)

func loadLevel(index: int):
	var level;
	if index >= getLevelCount():
		currentLevel = -1
		SceneSwitcher.change_scene('res://features/ui/ui.tscn', {
			'mode': 2
		})
	else:
		level = load(LevelService.getLevel(index))
		get_tree().change_scene_to_packed(level)
		currentLevel = index;
	
func loadNextLevel():
	loadLevel(currentLevel + 1)

func getAvailableSquares() -> Dictionary:
	return levels[currentLevel].available_squares

func isSquareAvailable(square_path) -> bool:
	var available = getAvailableSquares()
	return available.has(square_path)
	
func getNextSquare(currentSquarePath: String) -> String:
	var squares = getAvailableSquares()
	var keys = squares.keys()
	if keys.size() == 0:
		return '';
	
	keys.push_back('res://features/square/king_square/king_square.tscn');
	var newSquareIndex = (keys.find(currentSquarePath) + 1) % keys.size()
	return keys[newSquareIndex]
