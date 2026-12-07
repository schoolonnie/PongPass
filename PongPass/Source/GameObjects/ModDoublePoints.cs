using Microsoft.Xna.Framework;
using MonoGameLibrary.Graphics;

namespace PongPass.GameObjects;

public class ModDoublePoints : Modifier
{
    // Creates a double-points pickup with the supplied appearance and duration.
    public ModDoublePoints(Sprite sprite, Vector2 position, float lifespan) : base(sprite, position, lifespan)
    {
    }

    // Enables double-points scoring for the colliding ball.
    public override void ApplyEffect(Ball ball)
    {
        ball.DoublePoints = true; // Set the DoublePoints flag to true when the ball collides with this modifier
    }
}