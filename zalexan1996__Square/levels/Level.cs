using System;
using System.Linq;
using Godot;
using Godot.Collections;

public partial class Level : Node2D
{
	[Export]
	public PackedScene GameOverScene { get; set; }

	[Export]
	public PackedScene EndLevelScene { get; set; }
	[Export]
	public PackedScene UiScene { get; set; }

	[Export]
	public Array<CharacterBody2D> LevelSquares { get; set; }

	[Export]
	public HUD HUD { get; set; }

	[Export]
	public PauseMenu PauseMenu { get; set; }

	[Signal]
	public delegate void NextLevelEventHandler(int levelIndex);

	[Signal]
	public delegate void BackToUIEventHandler();

	private int starsCollected = 0;
	private EndLevel endLevelInstance = null;
	private CharacterBody2D currentSquare;
	private SceneSwitcherService _sceneSwitcherService;
	private LevelService _levelService;
	private ScoreService _scoreService;
	private PersistenceService _persistenceService;
	public override void _Ready()
	{
        if (!LevelSquares.Any())
        {
            throw new Exception("Current level didn't set the LevelSquares Array.");
        }
		
		_sceneSwitcherService = AutoLoad.ServiceContainer.GetService<SceneSwitcherService>();
		_levelService = AutoLoad.ServiceContainer.GetService<LevelService>();
		_scoreService = AutoLoad.ServiceContainer.GetService<ScoreService>();
		_persistenceService = AutoLoad.ServiceContainer.GetService<PersistenceService>();

		currentSquare = LevelSquares.First();
		(currentSquare as KingSquare).StarCollected += onStarCollected;

		HUD.Reset();

		foreach (var square in LevelSquares)
		{
			square.Call("Disable");
		}
		currentSquare.Call("Enable");
	}

	public override void _Input(InputEvent @event)
	{
		if (@event.IsActionPressed("Escape"))
		{
			Pause();
		}
		if (@event.IsActionPressed("Next"))
		{
			NextCharacter();
		}
	}

	private void onStarCollected()
	{
		HUD.AddStar();
		starsCollected++;
	}

	public void Reset()
	{
		GetTree().ReloadCurrentScene();
	}

	public void Pause()
	{
		PauseMenu.Show();
		LevelSquares.FirstOrDefault()?.Call("Pause");
	}

	public void Resume()
	{
		PauseMenu.Hide();
		LevelSquares.FirstOrDefault()?.Call("Resume");
	}

	public void NextCharacter()
	{
		if (!LevelSquares.Any())
		{
			return;
		}

		var oldIndex = LevelSquares.IndexOf(currentSquare);
		var newIndex = (oldIndex + 1) % LevelSquares.Count();

		if (oldIndex != newIndex)
		{
			currentSquare.Call("Disable");
			LevelSquares[newIndex].Call("Enable");
			currentSquare = LevelSquares[newIndex];
		}
	}

	private void onPauseMenuClose()
	{
		Resume();
	}

	private void onPauseMenuQuitGame()
	{
		EmitSignal(nameof(BackToUI));
	}

	private void onPauseMenuRetryLevel()
	{
		EmitSignal(nameof(NextLevel), _levelService.GetCurrentLevel());
	}

	private void onEndZoneEnd()
	{
		endLevelInstance = EndLevelScene.Instantiate<EndLevel>();
		endLevelInstance.Quit += onEndLevelQuit;
		endLevelInstance.Retry += onEndLevelRetry;
		endLevelInstance.Continue += onEndLevelContinue;
		endLevelInstance.Reset((int)LevelSquares.First().Get("score"));
		var script = GetScript();
		var path = GetPath();

		_scoreService.UpdateScore(_levelService.GetCurrentLevel(), starsCollected);
		_persistenceService.Save();
		AddChild(endLevelInstance);

		foreach (var square in LevelSquares)
		{
			square.Call("Disable");
		}
	}

	private void onEndLevelContinue()
	{
		endLevelInstance.QueueFree();
		endLevelInstance = null;
		EmitSignal(nameof(NextLevel), _levelService.GetCurrentLevel() + 1);
		// _levelService.LoadNextLevel();
	}

	private void onEndLevelQuit()
	{
		EmitSignal(nameof(BackToUI));
	}

	private void onEndLevelRetry()
	{
		Reset();
	}

}
