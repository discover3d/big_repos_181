extends Node

var _scoreMap = {}

func updateScore(levelIndex: int, score: int):
	if !_scoreMap.has(str(levelIndex)) || _scoreMap[str(levelIndex)] < score:
		_scoreMap[str(levelIndex)] = score;
		
func getScore(levelIndex: int):
	if _scoreMap.has(str(levelIndex)):
		return _scoreMap[str(levelIndex)];
	return -1

func getScoreMap():
	return _scoreMap

func load(scoreMap):
	if not scoreMap:
		_scoreMap = {}
	else:
		_scoreMap = scoreMap
