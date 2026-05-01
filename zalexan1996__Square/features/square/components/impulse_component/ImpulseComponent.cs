using Godot;
using System;

public partial class ImpulseComponent : Node
{
	[Signal]
	public delegate void SpringEventHandler();

	[Export]
	public Area2D ImpulseArea { get; set; }
	
	[Export]
	public Vector2 LaunchDirection { get; set; }
	
	[Export]
	public float LaunchSpeed { get; set; }
	
	[Export]
	public float VelocityOverrideDuration { get; set; }

	public Vector2 CalculatedVelocity => LaunchDirection.Normalized() * LaunchSpeed;

	public override void _Ready()
	{
		ImpulseArea.BodyEntered += onImpulseBodyEntered;
	}

	private void onImpulseBodyEntered(Node2D bodyNode)
	{
		var body = bodyNode as IHasVelocity;
		var velocityComponent = body?.GetVelocityComponent();
		if (body is null || velocityComponent is null)
		{
			return;
		}

		velocityComponent.SetVelocityOverride(CalculatedVelocity, VelocityOverrideDuration);

		EmitSignal(nameof(Spring));
	}
}
