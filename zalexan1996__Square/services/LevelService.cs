using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Godot;

public partial class LevelService : Node, IService
{
	[Export]
	public PackedScene UiScene { get; set; }
	[Export]
	public PackedScene KingSquare { get; set; }


	public class LevelInfo
	{
		public string Name { get; set; }
		public NodePath Path { get; set; }
		public IEnumerable<NodePath> AvailableSquares { get; set; }
	}

	private IList<LevelInfo> _levels = new List<LevelInfo>()
	{
		new()
		{
			Name = "Level 1",
			Path = "res://levels/level1/level1.tscn",
			AvailableSquares = new List<NodePath>()
		},
		new()
		{
			Name = "Level 2",
			Path = "res://levels/level2/level2.tscn",
			AvailableSquares = new List<NodePath>()
		},
		new()
		{
			Name = "Level 3",
			Path = "res://levels/level3/level3.tscn",
			AvailableSquares = new List<NodePath>()
		},
		new()
		{
			Name = "Level 4",
			Path = "res://levels/level4/level4.tscn",
			AvailableSquares = new List<NodePath>()
			{
				"res://features/square/breaky_square/breaky_square.tscn"
			}
		},
		new()
		{
			Name = "Level 5",
			Path = "res://levels/level5/level5.tscn",
			AvailableSquares = new List<NodePath>()
			{
				"res://features/square/breaky_square/breaky_square.tscn"
			}
		},
		new()
		{
			Name = "Level 6",
			Path = "res://levels/level6/level6.tscn",
			AvailableSquares = new List<NodePath>()
			{
				"res://features/square/breaky_square/breaky_square.tscn"
			}
		},
		new()
		{
			Name = "Level 7",
			Path = "res://levels/level7/level7.tscn",
			AvailableSquares = new List<NodePath>()
			{
				"res://features/square/springy_square/springy_square.tscn",
				"res://features/square/warpy_square/warpy_square.tscn",
			}
		},
		new()
		{
			Name = "Level 8",
			Path = "res://levels/level8/level8.tscn",
			AvailableSquares = new List<NodePath>()
			{
				"res://features/square/springy_square/springy_square.tscn",
			}
		}
	};

	private int _currentLevel = -1;
	private Level _currentInstantiatedLevel = null;

	private readonly SceneSwitcherService _sceneSwitcher;

	public int GetLevelCount() => _levels.Count();
	public int GetCurrentLevel() => _currentLevel;
	public Level GetCurrentInstantiatedLevel() => _currentInstantiatedLevel;

	public LevelInfo GetLevel(int index)
	{
		return _levels[index];
	}

	public int GetLevelIndex(NodePath levelPath)
	{
		return _levels.IndexOf(_levels.First(x => x.Path == levelPath));
	}

	public Level LoadLevel(int index)
	{
			var level = ResourceLoader.Load<PackedScene>(GetLevel(index).Path);
			_currentLevel = index;
			_currentInstantiatedLevel = level.Instantiate<Level>();
			return _currentInstantiatedLevel;
	}

	public Level LoadNextLevel()
	{
		return LoadLevel(_currentLevel + 1);
	}

	public IList<NodePath> GetAvailableSquares()
	{
		return _levels[_currentLevel].AvailableSquares.ToList();
	}

	public bool isSquareAvailable(NodePath squarePath)
	{
		return GetAvailableSquares().Contains(squarePath);
	}

	public NodePath GetNextSquare(NodePath CurrentSquarePath)
	{
		var squares = GetAvailableSquares();
		if (!squares.Any())
		{
			return "";
		}

		squares.Add(KingSquare.ResourcePath);

		var newSquareIndex = (squares.IndexOf(CurrentSquarePath) + 1) % squares.Count();
		return squares[newSquareIndex];
	}

	public void Dispose()
	{
	}
}
