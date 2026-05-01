using Godot;

public partial class EndLevel : CanvasLayer
{
    [Signal]
    public delegate void QuitEventHandler();
    [Signal]
    public delegate void RetryEventHandler();
    [Signal]
    public delegate void ContinueEventHandler();

    [Export]
    public TextureRect Star1Sprite { get; set; }
    
    [Export]
    public TextureRect Star2Sprite { get; set; }
    
    [Export]
    public TextureRect Star3Sprite { get; set; }

    [Export]
    public Texture2D StarTexture { get; set; }

    [Export]
    public PackedScene UiScene { get; set; }

    [Export]
    public AudioStream SuccessSound { get; set; }

    public void Reset(int starCount)
    {
        if (starCount > 0)
        {
            Star1Sprite.Texture = StarTexture;
        }
        if (starCount > 1)
        {
            Star2Sprite.Texture = StarTexture;
        }
        if (starCount > 2)
        {
            Star3Sprite.Texture = StarTexture;
        }
    }

    public override void _Ready()
    {
        AutoLoad.ServiceContainer
            .GetService<MasterAudioService>()
            .PlayStream(SuccessSound);
    }

    private void onRetryPressed()
    {
        onClick();
        EmitSignal(nameof(Retry));
    }

    private void onContinuePressed()
    {
        onClick();
        EmitSignal(nameof(Continue));
    }

    private void onQuitPressed()
    {
        onClick();
        EmitSignal(nameof(Quit));
    }

    private void onHover() =>
        AutoLoad.ServiceContainer.GetService<MasterAudioService>().PlayHover();
    private void onClick() =>
        AutoLoad.ServiceContainer.GetService<MasterAudioService>().PlayClick();
}