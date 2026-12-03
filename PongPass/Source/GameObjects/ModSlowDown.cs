using Microsoft.Xna.Framework;
using MonoGameLibrary.Graphics;

namespace PongPass.GameObjects;

public class ModSlowDown : Modifier
{
    public ModSlowDown(Sprite sprite, Vector2 position, float lifespan) : base(sprite, position, lifespan)
    {
    }

    public override void ApplyEffect(Ball ball)
    {
        ball.ApplySlowDown();
    }
}
