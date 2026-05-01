using Godot;
using System;

public partial class VelocityComponent : Node2D
{
	[Export]
	public float MaxSpeed { get; set; } = 500;
	[Export]
	public float Acceleration { get; set; } = 25;
	[Export]
	public float Friction { get; set; }	 = 0.65f;
	[Export]
	public float Gravity { get; set; } = 50;
	[Export]
	public float TerminalVelocity { get; set; } = 3000;

	public Vector2 Velocity { get; protected set; } = Vector2.Zero;
	public Vector2? VelocityOverride { get; set; }

	[Export]
	public Timer VelocityOverrideTimer { get; set; }
	public override void _Ready()
	{
		SetProcess(false);
	}

	public void ResetVelocity()
	{
		Velocity = Vector2.Zero;
	}
	public void AddVelocity(Vector2 velocity)
	{
		Velocity += velocity;
	}
	public void SetVelocity(Vector2 newVelocity)
	{
		Velocity = newVelocity;
	}
	public void SetVelocityOverride(Vector2 newVelocity, float duration)
	{
		if (!VelocityOverrideTimer.IsStopped())
		{
			VelocityOverrideTimer.Stop();
		}
		VelocityOverride = newVelocity;
		VelocityOverrideTimer.WaitTime = duration;
		VelocityOverrideTimer.Start();
	}

	public void ApplyInputVector(Vector2 inputVector)
	{
		Velocity = new Vector2(Mathf.Clamp(Velocity.X + inputVector.X * Acceleration, -MaxSpeed, MaxSpeed), Velocity.Y);

		if (VelocityOverrideTimer is not null && !VelocityOverrideTimer.IsStopped())
		{
			return;
		}

		if (Mathf.Sign(inputVector.X) != Mathf.Sign(Velocity.X))
		{
			Velocity = new Vector2(Velocity.X * Friction, Velocity.Y);
		}

		Velocity = new Vector2(Velocity.X, Mathf.Clamp(Velocity.Y + Gravity, -TerminalVelocity, TerminalVelocity));
	}

	public void Move(CharacterBody2D characterBody)
	{
		characterBody.Velocity = VelocityOverride ?? Velocity;
		characterBody.MoveAndSlide(); 
	}

	private void VelocityOverrideTimerTimeout()
	{
		VelocityOverride = null;
	}
}
