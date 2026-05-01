using Godot;

public partial class LevelButton : Panel
{
    [Signal]
    public delegate void LoadLevelEventHandler(int levelIndex);

    [Export]
    public Label LevelLabel { get; set; }

    [Export]
    public TextureRect CheckboxRect { get; set; }

    [Export]
    public TextureRect Star1Rect { get; set; }

    [Export]
    public TextureRect Star2Rect { get; set; }

    [Export]
    public TextureRect Star3Rect { get; set; }

    private int _levelIndex = 0;
    private ScoreService _scoreService;
    private LevelService _levelService;

    public LevelButton()
    {
        _scoreService = AutoLoad.ServiceContainer.GetService<ScoreService>();
        _levelService = AutoLoad.ServiceContainer.GetService<LevelService>();
    }
    public override void _Ready()
    {
        LevelLabel.Text = $"{_levelIndex + 1}";
    }

    public void SetLevelIndex(int levelIndex)
    {
        _levelIndex = levelIndex;

        int score = _scoreService.GetScore(levelIndex);
        if (score >= 0)
        {
            CheckboxRect.Show();
        }
        if (score >= 1)
        {
            Star1Rect.Show();
        }
        if (score >= 2)
        {
            Star2Rect.Show();
        }
        if (score >= 3)
        {
            Star3Rect.Show();
        }
    }

    private void onButtonPressed()
    {
        onClick();
        EmitSignal(nameof(LoadLevel), _levelIndex);
        // _levelService.LoadLevel(_levelIndex);
    }
    
    private void onHover() =>
        AutoLoad.ServiceContainer.GetService<MasterAudioService>().PlayHover();
    private void onClick() =>
        AutoLoad.ServiceContainer.GetService<MasterAudioService>().PlayClick();
}