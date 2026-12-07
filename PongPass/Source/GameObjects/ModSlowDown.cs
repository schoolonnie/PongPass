using Microsoft.Xna.Framework;
using MonoGameLibrary.Graphics;

namespace PongPass.GameObjects;

public class ModSlowDown : Modifier
{
    // Creates a slow-down pickup with the supplied appearance and duration.
    public ModSlowDown(Sprite sprite, Vector2 position, float lifespan) : base(sprite, position, lifespan)
    {
    }

    // Applies the temporary speed reduction to the colliding ball.
    public override void ApplyEffect(Ball ball)
    {
        ball.ApplySlowDown();
    }
}
