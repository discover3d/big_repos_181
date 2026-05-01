using System.Collections;
using System.Collections.Generic;
using Godot;

public partial class Laser : StaticBody2D, IEnableable
{
    public enum LaserColor {
        None = 0,
        Red = 6,
        Green = 7,
        Blue = 8,
        Purple = 9
    }

    [Export]
    public LaserColor Color { get; set; } = LaserColor.Red;
    
    [Export]
    public bool IsEnabled { get; set; } = true;
    
    [Export]
    public Texture2D RedTexture { get; set; }
    
    [Export]
    public Texture2D BlueTexture { get; set; }
    
    [Export]
    public Texture2D PurpleTexture { get; set; }
    
    [Export]
    public Texture2D GreenTexture { get; set; }
    
    [Export]
    public Texture2D OffTexture { get; set; }

    [Export]
    public CollisionShape2D LaserCollisionShape { get; set; }

    [Export]
    public Sprite2D LaserSprite { get; set; }

    private IDictionary<LaserColor, Texture2D> textureMap = new Dictionary<LaserColor, Texture2D>();

    public override void _Ready()
    {
        textureMap[LaserColor.None] = OffTexture;
        textureMap[LaserColor.Red] = RedTexture;
        textureMap[LaserColor.Blue] = BlueTexture;
        textureMap[LaserColor.Purple] = PurpleTexture;
        textureMap[LaserColor.Green] = GreenTexture;
        
        LaserSprite.Texture = textureMap[Color];

        ResetLaser();
    }

    public void ResetLaser()
    {
        CallDeferred(nameof(resetCollision));
        LaserCollisionShape.SetDeferred("disabled", !IsEnabled);
    }

    public void Enable()
    {
        IsEnabled = true;
        LaserSprite.Texture = textureMap[Color];
        ResetLaser();
    }

    public void Disable()
    {
        IsEnabled = false;
        LaserSprite.Texture = textureMap[LaserColor.None];
        ResetLaser();
    }

    private void onButtonInteract()
    {
        if (IsEnabled)
        {
            Disable();
        }
        else
        {
            Enable();
        }
    }

    private void resetCollision()
    {
        SetCollisionLayerValue(6, false);
        SetCollisionLayerValue(7, false);
        SetCollisionLayerValue(8, false);
        SetCollisionLayerValue(9, false);
        
        SetCollisionMaskValue(6, false);
        SetCollisionMaskValue(7, false);
        SetCollisionMaskValue(8, false);
        SetCollisionMaskValue(9, false);
        
        SetCollisionLayerValue((int)Color, true);
        SetCollisionMaskValue((int)Color, true);
    }
}