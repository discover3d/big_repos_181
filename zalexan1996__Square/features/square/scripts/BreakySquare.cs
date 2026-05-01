using Godot;

public partial class BreakySquare : CharacterBody2D, IEnableable, IHasVelocity
{
    [Export]
    public Camera2D Camera2D { get; set; }
    
    [Export]
    public LaunchMovementComponent LaunchMovementComponent { get; set; }

    [Export]
    public VelocityComponent VelocityComponent { get; set; }

    [Export]
    public HurtboxComponent HurtboxComponent { get; set; }

    [Export]
    public AudioStream WhooshSound { get; set; }

    [Export]
    public AudioStream BreakBlockSound { get; set; }
    
    private bool isEnabled = false;

    public void Disable()
    {
        isEnabled = false;
        Camera2D.Enabled = false;
        LaunchMovementComponent.Disable();
    }

    public void Enable()
    {
        isEnabled = true;
        Camera2D.Enabled = true;
        LaunchMovementComponent.Enable();
    }

    public override void _PhysicsProcess(double delta)
    {
        VelocityComponent.Move(this);
    }

    private void onLaunch(Vector2 direction)
    {
        AutoLoad.ServiceContainer
            .GetService<MasterAudioService>()
            .PlayStream(WhooshSound);
        HurtboxComponent.Position = 50 * direction;
        HurtboxComponent.Monitoring = true;
    }

    private void onHurtboxCollision(Node2D destructable)
    {
        destructable.QueueFree();
        
        AutoLoad.ServiceContainer
            .GetService<MasterAudioService>()
            .PlayStream(BreakBlockSound);
    }

    public VelocityComponent GetVelocityComponent() => VelocityComponent;
}