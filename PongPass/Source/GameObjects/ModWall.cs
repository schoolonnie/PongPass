using Microsoft.Xna.Framework;

namespace PongPass.GameObjects;

public class ModWall : Modifier
{
    // Creates a wall pickup that remains active for the supplied duration.
    public ModWall(MonoGameLibrary.Graphics.Sprite sprite, Vector2 position, float lifespan)
        : base(sprite, position, lifespan)
    {
    }

    // Reflects a ball when it contacts the wall and the pickup is active.
    public override void Update(GameTime gameTime, Ball ball)
    {
        if (!IsExpired)
        {
            ball.BounceOffObstacle(Bounds);
        }
    }
}