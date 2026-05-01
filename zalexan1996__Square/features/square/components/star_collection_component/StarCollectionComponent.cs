using Godot;

public partial class StarCollectionComponent : Node2D
{
    [Signal]
    public delegate void StarCollectedEventHandler();

    private void onArea2DAreaEntered(Area2D area)
    {
        var star = area as Star;
         if (star is null)
         {
             return;
         }

         star.QueueFree();
         EmitSignal(nameof(StarCollected));
    }
}