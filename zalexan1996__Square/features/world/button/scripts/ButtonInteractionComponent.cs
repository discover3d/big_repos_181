using Godot;

public partial class ButtonInteractionComponent : Node
{
    [Signal]
    public delegate void InteractedEventHandler();
}