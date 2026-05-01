using Godot;

public partial class ButtonComponent : StaticBody2D
{
	[Export]
	public ButtonInteractionComponent InteractsWith { get; set; }

	[Export]
	public Texture2D OnTexture { get; set; }

	[Export]
	public Texture2D OffTexture { get; set; }

	[Export]
	public Sprite2D ButtonSprite {get; set;}

	private bool isPushed = false;
	private CharacterBody2D overlappedBody = null;

	protected void onBodyEnter(Node2D bodyNode)
	{
		var body = bodyNode as CharacterBody2D;
		if (isPushed || body is null)
		{
			return;
		}

		overlappedBody = body;
		isPushed = true;
		
		InteractsWith.EmitSignal(nameof(InteractsWith.Interacted));

		ButtonSprite.Texture = OnTexture;
	}

	protected void onBodyExit(Node2D bodyNode)
	{
		if (bodyNode != overlappedBody)
		{
			return;
		}

		overlappedBody = null;
		isPushed = false;
		InteractsWith.EmitSignal(nameof(InteractsWith.Interacted));
		ButtonSprite.Texture = OffTexture;
	}
}
