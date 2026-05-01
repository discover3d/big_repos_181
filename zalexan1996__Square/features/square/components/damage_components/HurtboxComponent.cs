using Godot;
using System;

public partial class HurtboxComponent : Area2D
{
	[Signal]
	public delegate void CollidedWithDestructableEventHandler(Node2D destructable);

	public void OnAreaEntered(Area2D area)
	{
		var hitbox = area as HitboxComponent;
		
		if (hitbox is null)
		{
			return;
		}

		hitbox.ApplyDamage();

		EmitSignal(nameof(CollidedWithDestructable), hitbox);
	}
}
