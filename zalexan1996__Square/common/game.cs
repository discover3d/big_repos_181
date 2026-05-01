using Godot;
using System;

public partial class game : Node2D
{
	[Export]
	public PackedScene UiScene { get; set; }

	[Export]
	public PackedScene LevelScene { get; set; }

	[Export]
	public AudioStreamWav IntroMusic {get; set;}
	[Export]
	public AudioStreamWav GameMusic {get; set;}
	[Export]
	public AudioStreamPlayer AudioStreamPlayer { get; set; }

	private UI uiInstance;
	private Level levelInstance;

	private LevelService _levelService;
	public override void _Ready()
	{
		_levelService = AutoLoad.ServiceContainer.GetService<LevelService>();
		StartUI();
		
		if (AudioStreamPlayer.Stream != GameMusic)
		{
			AudioStreamPlayer.Stream = GameMusic;
			AudioStreamPlayer.Play();
		}
	}

	public void StartUI()
	{
		if (levelInstance is not null)
		{
			levelInstance.QueueFree();
			levelInstance = null;
		}
		uiInstance = UiScene.Instantiate<UI>();
		AddChild(uiInstance);
		uiInstance.LoadLevel += StartLevel;

	}

	public void StartLevel(int levelIndex)
	{
		if (uiInstance is not null)
		{
			uiInstance.QueueFree();
			uiInstance = null;
		}
		if (levelInstance is not null)
		{
			levelInstance.QueueFree();
			levelInstance = null;
		}

		if (levelIndex >= _levelService.GetLevelCount())
		{
			StartUI();
			return;
		}

		levelInstance = _levelService.LoadLevel(levelIndex);

		levelInstance.NextLevel += StartLevel;
		levelInstance.BackToUI += StartUI;
		AddChild(levelInstance);
	}

}
