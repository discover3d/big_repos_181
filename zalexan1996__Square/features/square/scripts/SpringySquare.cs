using Godot;

public partial class SpringySquare : CharacterBody2D, IEnableable, IHasVelocity
{
    [Export]
    public AnimatedSprite2D AnimatedSprite2D { get; set; }

    [Export]
    public Camera2D Camera2D { get; set; }

    [Export]
    public Area2D SpringArea { get; set; }
    
    [Export]
    public Area2D LaunchArea { get; set; }
    
    [Export]
    public BasicPlayerMovementComponent BasicPlayerMovementComponent { get; set; }
    
    [Export]
    public VelocityComponent VelocityComponent { get; set; }

    [Export]
    public AudioStream JumpSound {get; set;}

    [Export]
    public AudioStream LandSound { get; set; }

    [Export]
    public AudioStream SpringSound { get; set; }

    private bool isEnabled = true;
    private bool isSpringEnabled = false;
    private Timer sideCollisionTimer = new Timer();
    private bool wasFalling = false;
    public override void _Ready()
    {
        Enable();
    }

    public override void _PhysicsProcess(double delta)
    {
        VelocityComponent.Move(this);

        if (!IsOnFloor())
        {
            wasFalling = true;
        }
        else
        {
            if (wasFalling)
            {
                wasFalling = false;
                AutoLoad.ServiceContainer.GetService<MasterAudioService>().PlayStream(LandSound);
            }
        }
    }
    public void Disable()
    {
        resetState(false);
        BasicPlayerMovementComponent.Disable();
    }

    public void Enable()
    {
        resetState(true);
        BasicPlayerMovementComponent.Enable();
    }

    private void onSpringBodyEnter(Node2D body)
    {
        if (!isSpringEnabled || body as CharacterBody2D == null || body == this)
        {
            return;
        }

        AutoLoad.ServiceContainer.GetService<MasterAudioService>()
            .PlayStream(SpringSound);
         
    }

    private void stopAnimation()
    {
        AnimatedSprite2D.Play("default");
    }

    private void resetState(bool newState)
    {
        isEnabled = newState;
        SetProcess(newState);
        SetPhysicsProcess(newState);
        SetProcessInput(newState);
        Camera2D.Enabled = newState;
        isSpringEnabled = !newState;
        SpringArea.Monitoring = !newState;
        LaunchArea.Monitoring = !newState;
    }
    
    private void onJump()
    {
        AutoLoad.ServiceContainer.GetService<MasterAudioService>()
            .PlayStream(JumpSound);
    }

    public VelocityComponent GetVelocityComponent() => VelocityComponent;
}