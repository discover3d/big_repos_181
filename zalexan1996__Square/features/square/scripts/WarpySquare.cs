using Godot;

public partial class WarpySquare : CharacterBody2D, IEnableable, IHasVelocity
{
	[Export]
	public Camera2D Camera2D { get; set; }
	
	[Export]
	public BasicPlayerMovementComponent BasicPlayerMovementComponent { get; set; }
	
	[Export]
	public RotationComponent RotationComponent { get; set; }
	
	[Export]
	public VelocityComponent VelocityComponent { get; set; }

	[Export]
	public PortalPlacerComponent PortalPlacerComponent { get; set; }
	
    [Export]
    public AudioStream JumpSound {get; set;}

    [Export]
    public AudioStream LandSound { get; set; }

	private bool isEnabled = false;
	private bool wasFalling = false;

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

	public override void _Input(InputEvent @event)
	{
		if (isEnabled && @event.IsActionReleased("Portal"))
		{
			PortalPlacerComponent.PlacePortal(Position);
		}
	}

	public void Disable()
	{
		isEnabled = false;
		BasicPlayerMovementComponent.Disable();
		Camera2D.Enabled = false;
	}

	public void Enable()
	{
		isEnabled = true;
		Camera2D.Enabled = true;
		BasicPlayerMovementComponent.Enable();
	}

	public VelocityComponent GetVelocityComponent() => VelocityComponent;
}
