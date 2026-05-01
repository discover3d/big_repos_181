using Godot;

public partial class GameOver : CanvasLayer
{
    public delegate void TryAgain();

    public void onTryAgainPressed()
    {
        onClick();
        EmitSignal(nameof(TryAgain));
    }
    
    private void onHover() =>
        AutoLoad.ServiceContainer.GetService<MasterAudioService>().PlayHover();
    private void onClick() =>
        AutoLoad.ServiceContainer.GetService<MasterAudioService>().PlayClick();
}