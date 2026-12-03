using Microsoft.Xna.Framework;
using MonoGameLibrary.Graphics;

namespace PongPass.GameObjects;

public class ModDoublePoints : Modifier
{
    public ModDoublePoints(Sprite sprite, Vector2 position, float lifespan) : base(sprite, position, lifespan)
    {
    }

    public override void ApplyEffect(Ball ball)
    {
        ball.DoublePoints = true; // Set the DoublePoints flag to true when the ball collides with this modifier
    }
}