extends Node

var currentSlot: int;
func getSaveDict():
	return {
		"score_map" : ScoreService.getScoreMap()
	}

func delete(slot: int):
	var dir = DirAccess.open('user://')
	if dir:
		dir.remove(_getSaveFileName(slot))
	
func _save(slot: int):
	var save_file = FileAccess.open(_getSaveFilePath(slot), FileAccess.WRITE)
	var json = JSON.stringify(getSaveDict())
	save_file.store_line(json);
	
func save():
	_save(currentSlot)
	
func load(slot: int):
	currentSlot = slot;
	var data = peek(slot)
	if data:
		ScoreService.load(data.score_map)
	else:
		ScoreService.load(null)
	
func peek(slot: int):
	if not slotExists(slot):
		return null
	var save_file = FileAccess.open(_getSaveFilePath(slot), FileAccess.READ)
	var json = JSON.new()
	var result = json.parse(save_file.get_line())
	if not result == OK:
		print("JSON Parse error reading from save file.");
		return
	
	return json.get_data()

func _getSaveFilePath(slot: int) -> String:
	return 'user://' + _getSaveFileName(slot)

func _getSaveFileName(slot: int) -> String:
	return 'save' + str(slot) + '.save'
	
func slotExists(slot: int):
	return FileAccess.file_exists(_getSaveFilePath(slot));
