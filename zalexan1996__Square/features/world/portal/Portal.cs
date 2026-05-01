using Godot;

public partial class Portal : Area2D
{
    [Export]
    public Portal LinksTo { get; set; }

    private bool receivedTeleport = false;

    private void onBodyEntered(Node2D body)
    {
        if (receivedTeleport || LinksTo == null)
        {
            return;
        }

        LinksTo.receivedTeleport = true;
        body.Position = LinksTo.Position;
    }

    private void onBodyExited(Node2D body)
    {
        if (receivedTeleport)
        {
            receivedTeleport = false;
        }
    }
}