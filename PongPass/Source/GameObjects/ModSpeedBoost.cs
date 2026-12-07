using Microsoft.Xna.Framework;
using MonoGameLibrary.Graphics;

namespace PongPass.GameObjects;

public class ModSpeedBoost : Modifier
{
    // Creates a speed-boost pickup with the supplied appearance and duration.
    public ModSpeedBoost(Sprite sprite, Vector2 position, float lifespan) : base(sprite, position, lifespan)
    {
    }

    // Applies the temporary speed increase to the colliding ball.
    public override void ApplyEffect(Ball ball)
    {
        ball.ApplySpeedBoost();
    }
}
