using Microsoft.Xna.Framework;
using MonoGameLibrary.Graphics;

namespace PongPass.GameObjects;

public class ModSpeedBoost : Modifier
{
    public ModSpeedBoost(Sprite sprite, Vector2 position, float lifespan) : base(sprite, position, lifespan)
    {
    }

    public override void ApplyEffect(Ball ball)
    {
        ball.ApplySpeedBoost();
    }
}
