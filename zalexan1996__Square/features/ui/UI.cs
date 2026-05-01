using Godot;

public partial class UI : CanvasLayer
{
    [Export]
    public MainMenu MainMenu { get; set; }
    
    [Export]
    public LoadGame LoadGame { get; set; }
    
    [Export]
    public LevelSelection LevelSelection { get; set; }

    [Signal]
    public delegate void LoadLevelEventHandler(int levelIndex);

    private SceneSwitcherService _sceneSwitcherService;
    private PersistenceService _persistenceService;
    public override void _Ready()
    {
        LevelSelection.LoadLevel += onLevelSelectionLoadLevel;
        _sceneSwitcherService = AutoLoad.ServiceContainer.GetService<SceneSwitcherService>();
        _persistenceService = AutoLoad.ServiceContainer.GetService<PersistenceService>();
        var param = _sceneSwitcherService.GetParams<SceneSwitcherService.SceneSwitcherDefaultParams>();
        if (param is null || param.Mode == 0)
        {
            ShowMainMenu();
        }
        else if (param.Mode == 1)
        {
            ShowLoadGame();
        }
        else if (param.Mode == 2)
        {
            ShowLevelSelection();
        }
    }

    private void ShowMainMenu()
    {
        MainMenu.Show();
        LoadGame.Hide();
        LevelSelection.Hide();
    }
    private void ShowLoadGame()
    {
        MainMenu.Hide();
        LoadGame.Show();
        LevelSelection.Hide();
    }
    private void ShowLevelSelection()
    {
        MainMenu.Hide();
        LoadGame.Hide();
        LevelSelection.Reset();
        LevelSelection.Show();
    }

    private void onMainMenuBegin()
    {
        ShowLoadGame();
    }

    private void onMainMenuQuit()
    {
        GetTree().Quit();
    }

    private void onLoadGameBack()
    {
        ShowMainMenu();
    }

    private void onLoadGameLoadSlot(int slot)
    {
        _persistenceService.Load(slot);
        ShowLevelSelection();
    }

    private void onLevelSelectionBack()
    {
        ShowLoadGame();
    }

    private void onLevelSelectionLoadLevel(int levelIndex)
    {
        EmitSignal(nameof(LoadLevel), levelIndex);
    }
}