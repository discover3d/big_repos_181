using System.Collections;
using System.Collections.Generic;
using Godot;

public partial class ScoreService: Node, IService
{
    private IDictionary<int, int> _scoreMap = new Dictionary<int, int>();

    public void UpdateScore(int levelIndex, int score)
    {
        if (!_scoreMap.ContainsKey(levelIndex) || _scoreMap[levelIndex] < score)
        {
            _scoreMap[levelIndex] = score;
        }
    }

    public int GetScore(int levelIndex)
    {
        if (_scoreMap.ContainsKey(levelIndex))
        {
            return _scoreMap[levelIndex];
        }
        return -1;
    }

    public void Load(IDictionary<int, int> scoreMap)
    {
        _scoreMap = scoreMap ?? new Dictionary<int, int>();
    }

    public IDictionary<int, int> GetScoreMap() => _scoreMap;
}