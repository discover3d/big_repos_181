using Godot;

public partial class BeatGame : Control
{
    [Export]
    public PackedScene UiScene { get; set; }
    private void onButtonPressed()
    {
        GetTree().ChangeSceneToPacked(UiScene);
        AutoLoad.ServiceContainer.GetService<MasterAudioService>().PlayClick();
    }
    private void onHover() =>
        AutoLoad.ServiceContainer.GetService<MasterAudioService>().PlayHover();
}