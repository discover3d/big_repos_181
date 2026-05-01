extends Node

var _params = null

func change_scene(next_scene_path, params = null):
	_params = params
	get_tree().change_scene_to_file(next_scene_path)
	
func get_param(name):
	if _params != null and _params.has(name):
		return _params[name]
	return null
