using Godot;

public partial class RotationComponent : Node2D, IEnableable
{
	[Export]
	public Node2D AppliesTo { get; set; }
	
	[Export]
	public float RotationSpeed { get; set; } = 1;
	
	[Export]
	public bool IsEnabled { get; set; } = true;
	
	[Export]
	public int Direction { get; set; } = 1;

	public void Disable()
	{
		IsEnabled = false;
		SetPhysicsProcess(false);
	}

	public void Enable()
	{
		IsEnabled = true;
		SetPhysicsProcess(true);
	}

	public override void _PhysicsProcess(double delta)
	{
		AppliesTo.Rotate(Mathf.Pi * RotationSpeed * (float)delta * Direction);
	}

	public void RotateTo(float target, float speed)
	{
		var lerpFrom = AppliesTo.Rotation;
		var lerpTo = AdvancedRound(AppliesTo.Rotation, target);
		AppliesTo.Rotation = Mathf.Lerp(lerpFrom, lerpTo, speed);
	}

	public float AdvancedRound(float input, float unit)
	{
		var i = Mathf.Floor(input / unit);
		var remainder = input - (unit * i);
		return remainder >= unit / 2 ? unit * (i + 1) : unit * i;
	}
}
