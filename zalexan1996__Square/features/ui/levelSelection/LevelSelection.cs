using System.Security.Principal;
using Godot;

public partial class LevelSelection : Control
{
    [Export]
    public PackedScene LevelButtonScene { get; set; }

    [Export]
    public GridContainer GridContainer { get; set; }

    [Signal]
    public delegate void BackEventHandler();

    [Signal]
    public delegate void LoadLevelEventHandler(int levelIndex);

    private LevelService _levelService;
    public override void _Ready()
    {
        _levelService = AutoLoad.ServiceContainer.GetService<LevelService>();
        Reset();
    }

    public void Reset()
    {
        foreach (var child in GridContainer.GetChildren())
        {
            child.QueueFree();
        }

        var levelCount = _levelService.GetLevelCount();
        for (int i = 0; i < levelCount; i++)
        {
            var levelButton = LevelButtonScene.Instantiate<LevelButton>();
            levelButton.LoadLevel += onButtonLoadLevel;
            levelButton.SetLevelIndex(i);
            GridContainer.AddChild(levelButton);
        }
    }

    private void onBackPressed()
    {
        onClick();
        EmitSignal(nameof(Back));
    }

    private void onButtonLoadLevel(int levelIndex)
    {
        EmitSignal(nameof(LoadLevel), levelIndex);
    }
    
    private void onHover() =>
        AutoLoad.ServiceContainer.GetService<MasterAudioService>().PlayHover();
    private void onClick() =>
        AutoLoad.ServiceContainer.GetService<MasterAudioService>().PlayClick();
}