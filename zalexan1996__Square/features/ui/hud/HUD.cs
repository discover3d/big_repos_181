using Godot;

public partial class HUD : CanvasLayer
{
    [Export]
    public TextureRect Star1TextureRect { get; set; }
    
    [Export]
    public TextureRect Star2TextureRect { get; set; }
    
    [Export]
    public TextureRect Star3TextureRect { get; set; }
    
    public void Reset()
    {
        Star1TextureRect.Hide();
        Star2TextureRect.Hide();
        Star3TextureRect.Hide();
    }

    public void AddStar()
    {
        if (!Star1TextureRect.Visible)
        {
            Star1TextureRect.Show();
        }
        else if (!Star2TextureRect.Visible)
        {
            Star2TextureRect.Show();
        }
        else if (!Star3TextureRect.Visible)
        {
            Star3TextureRect.Show();
        }
    }
}