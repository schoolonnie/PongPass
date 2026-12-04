using Microsoft.Xna.Framework;

namespace PongPass.GameObjects;

public class ModWall : Modifier
{
    public ModWall(MonoGameLibrary.Graphics.Sprite sprite, Vector2 position, float lifespan)
        : base(sprite, position, lifespan)
    {
    }

    public override void Update(GameTime gameTime, Ball ball)
    {
        if (!IsExpired)
        {
            ball.BounceOffObstacle(Bounds);
        }
    }
}