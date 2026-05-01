using System.Collections.Generic;
using Godot;

public partial class KingSquare : CharacterBody2D, IEnableable, IHasVelocity
{
    [Export]
    public float Speed { get; set; } = 300f;

    [Export]
    public float JumpVelocity { get; set; } = -400f;

    [Export]
    public BasicPlayerMovementComponent BasicPlayerMovementComponent { get; set; }

    [Export]
    public Camera2D Camera2D { get; set; }

    [Export]
    public VelocityComponent VelocityComponent { get; set; }

    [Export]
    public RotationComponent RotationComponent { get; set; }

    [Signal]
    public delegate void StarCollectedEventHandler();
    
    [Signal]
    public delegate void DiedEventHandler();

    [Export]
    public AudioStreamPlayer AudioStreamPlayer {get; set;}

    [Export]
    public AudioStream JumpSound {get; set;}

    [Export]
    public AudioStream LandSound { get; set; }

    [Export]
    public AudioStream CoinSound {get; set;}

    private int score = 0;
    private bool isEnabled = true;
    private bool wasFalling = false;
    public override void _Ready()
    {
        BasicPlayerMovementComponent.Jump += onJump;
    }

    public void Enable()
    {
        isEnabled = true;
        SetProcess(true);
        SetPhysicsProcess(true);
        SetProcessInput(true);
        BasicPlayerMovementComponent.Enable();
        Camera2D.Enabled = true;
        VelocityComponent.ResetVelocity();
    }

    public void Disable()
    {
        isEnabled = false;
        SetProcess(false);
        SetPhysicsProcess(false);
        SetProcessInput(false);
        BasicPlayerMovementComponent.Disable();
        Camera2D.Enabled = false;
    }

    public override void _PhysicsProcess(double delta)
    {
        RotationComponent.Direction = Mathf.Sign(Velocity.X);
        if (!IsOnFloor())
        {
            RotationComponent.Enable();
            wasFalling = true;
        }
        else
        {
            if (wasFalling)
            {
                wasFalling = false;
                AutoLoad.ServiceContainer.GetService<MasterAudioService>().PlayStream(LandSound);
            }
            RotationComponent.Disable();
            RotationComponent.RotateTo(Mathf.Pi / 2, 0.4f);
        }

        VelocityComponent.Move(this);
    }

    private void onStarCollected()
    {
        score++;
        EmitSignal(nameof(StarCollected));
        AutoLoad.ServiceContainer
            .GetService<MasterAudioService>()
            .PlayStream(CoinSound);
    }

    private void onJump()
    {
        AutoLoad.ServiceContainer
            .GetService<MasterAudioService>()
            .PlayStream(JumpSound);
        
    }

    public VelocityComponent GetVelocityComponent() => VelocityComponent;
}