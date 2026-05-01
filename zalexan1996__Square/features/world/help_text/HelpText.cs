using Godot;

public partial class HelpText : Label
{
    [Export]
    public float DisplayDuration { get; set; } = 8;

    [Export]
    public Timer DisplayTimer = new Timer();

    public void ShowHelpText()
    {
        Visible = true;
        DisplayTimer.Start();
    }

    private void onTimerTimeout()
    {
        QueueFree();
    }

    private void onBodyOverlap(Node2D body)
    {
        ShowHelpText();
    }
}