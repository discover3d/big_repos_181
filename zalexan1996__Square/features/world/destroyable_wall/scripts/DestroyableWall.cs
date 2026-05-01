using Godot;

public partial class DestroyableWall : StaticBody2D
{
    public void onDestroy()
    {
        QueueFree();
    }
}