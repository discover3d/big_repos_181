using Godot;

public partial class EndZone : Area2D
{
    [Signal]
    public delegate void EndEventHandler();

    public override void _PhysicsProcess(double delta)
    {
        var sin1 = (float)Mathf.Sin(Time.GetTicksMsec() * delta * delta);
        var sin2 = (float)Mathf.Sin((Time.GetTicksMsec() + 7000) * delta * delta);
        var sin3 = (float)Mathf.Sin((Time.GetTicksMsec() - 7000) * delta * delta);

        GetNode<Sprite2D>("EndZone1").Scale = new Vector2(1.0f + (0.32f * sin1), 1.0f + (0.32f * sin1));
        GetNode<Sprite2D>("EndZone2").Scale = new Vector2(0.88f + (0.45f * sin2), 0.88f + (0.45f * sin2));
        GetNode<Sprite2D>("EndZone3").Scale = new Vector2(1.16f + (0.51f * sin3), 1.16f + (0.51f * sin3));
    }

    public void onPlayerOverap(Node2D body)
    {
        EmitSignal(nameof(End));
    }
}