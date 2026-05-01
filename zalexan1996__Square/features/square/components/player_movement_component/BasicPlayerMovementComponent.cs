using Godot;

public partial class BasicPlayerMovementComponent : Node2D, IEnableable
{
    [Export]
    public VelocityComponent VelocityComponent { get; set; }
    
    [Export]
    public CharacterBody2D Player { get; set; }
    
    [Export]
    public bool CanJump { get; set; } = true;
    
    [Export]
    public float JumpSpeed { get; set; } = 1000;
    
    [Export]
    public bool CanWalk { get; set; } = true;
    
    [Export]
    public float WalkSpeed { get; set; } = 300;
    
    [Export]
    public bool MovementEnabled { get; set; } = true;
    
    [Signal]
    public delegate void MovementEventHandler(Vector2 inputVector);

    [Signal]
    public delegate void JumpEventHandler();

    private Vector2 inputVector = Vector2.Zero;
    private bool isEnabled = true;
    

    public void Disable()
    {
        isEnabled = false;
        SetProcessInput(false);
    }

    public void Enable()
    {
        isEnabled = true;
        SetProcessInput(true);
    }

    protected void processInput()
    {
        if (!isEnabled)
        {
            return;
        }
        if (CanWalk && Input.IsActionPressed("MoveLeft"))
        {
            inputVector.X = -1;
        }
        else if (CanWalk && Input.IsActionPressed("MoveRight"))
        {
            inputVector.X = 1;
        }
        else
        {
            inputVector.X = 0;
        }

        if (CanJump && Input.IsActionJustPressed("Jump") && Player.IsOnFloor())
        {
            inputVector.Y = -1;
        }
    }

    public override void _PhysicsProcess(double delta)
    {
        VelocityComponent.SetVelocity(Player.Velocity);

        if (!MovementEnabled)
        {
            return;
        }
        
        processInput();

        if (inputVector.Y == -1)
        {
            VelocityComponent.AddVelocity(new Vector2(0, -JumpSpeed));
            inputVector.Y = 0;
            EmitSignal(nameof(Jump));
        }

        if (inputVector.Length() > 0)
        {
            EmitSignal(nameof(Movement), inputVector);
        }
        
        VelocityComponent.ApplyInputVector(inputVector);
        Player.Velocity = VelocityComponent.Velocity;
    }
}