using Godot;

public partial class MainMenu : Control
{
    [Export]
    public Sprite2D Star1 { get; set; }
    
    [Export]
    public Sprite2D Star2 { get; set; }
    
    [Export]
    public Sprite2D Swirl1 { get; set; }
    
    [Export]
    public Sprite2D Swirl2 { get; set; }

    [Signal]
    public delegate void BeginEventHandler();
    
    [Signal]
    public delegate void QuitEventHandler();

    public override void _PhysicsProcess(double delta)
    {
        Star1.Rotate(Mathf.Pi / 4.1f * (float)delta);
        Star2.Rotate(Mathf.Pi / 4.2f * (float)delta);
        Swirl1.Rotate(Mathf.Pi / 4.0f * (float)delta);
        Swirl2.Rotate(Mathf.Pi / 3.9f * (float)delta);
    }

    private void onBeginPressed()
    {
        onClick();
        EmitSignal(nameof(Begin));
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