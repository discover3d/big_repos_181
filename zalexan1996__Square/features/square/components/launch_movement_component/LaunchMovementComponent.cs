using System;
using Godot;

public partial class LaunchMovementComponent : Node2D, IEnableable
{
    [Export]
    public VelocityComponent VelocityComponent { get; set; }
    
    [Export]
    public CharacterBody2D Player { get; set; }
    
    [Export]
    public float LaunchSpeed { get; set; }

    [Signal]
    public delegate void LaunchEventHandler(Vector2 direction);

    private Vector2 lookDirection;
    private bool isLaunching = false;
    private bool enabled = false;

    public void Enable()
    {
        enabled = true;
        SetProcessInput(true);
    }

    public void Disable()
    {
        enabled = false;
        SetProcessInput(false);
    }
    public bool IsEnabled() => enabled;

    public override void _Input(InputEvent @event)
    {
        lookDirection = getInputVector(@event);
        isLaunching = lookDirection.Length() > 0;
    }

    private Vector2 getInputVector(InputEvent @event)
        => new Vector2(
            Convert.ToInt32(@event.IsActionPressed("MoveLeft")) * -1 + Convert.ToInt32(@event.IsActionPressed("MoveRight")),
            Convert.ToInt32(@event.IsActionPressed("MoveUp")) * -1 + Convert.ToInt32(@event.IsActionPressed("MoveDown"))
        );

    public override void _PhysicsProcess(double delta)
    {
        if (!isLaunching || Player.Velocity.Length() != 0)
        {
            return;
        }

        VelocityComponent.SetVelocityOverride(lookDirection * LaunchSpeed, 10f);
        EmitSignal(nameof(Launch), lookDirection);
    }
}