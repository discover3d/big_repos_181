using Godot;

public partial class Spring : Node2D
{
    [Export]
    public AnimatedSprite2D AnimatedSprite2D { get; set; }

    [Export]
    public AudioStream SpringSound { get; set; }

    
    private void onSpring()
    {
        AutoLoad.ServiceContainer
            .GetService<MasterAudioService>()
            .PlayStream(SpringSound);
            
        AnimatedSprite2D.Play("Spring");
    }
}