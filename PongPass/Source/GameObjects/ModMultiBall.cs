using System;
using Microsoft.Xna.Framework;
using MonoGameLibrary.Graphics;

namespace PongPass.GameObjects;

public class ModMultiBall : Modifier
{
    // Creates a multi-ball pickup with the supplied appearance and duration.
    public ModMultiBall(Sprite sprite, Vector2 position, float lifespan) : base(sprite, position, lifespan)
    {
    }

    // Creates a second ball diverging upward from the source ball's velocity.
    public Ball CreateAdditionalBall(Ball source)
    {
        const float splitAngle = 0.4f;
        return CreateBall(source, splitAngle);
    }

    // Duplicates a ball and rotates its velocity by the specified angle.
    private static Ball CreateBall(Ball source, float angle)
    {
        var velocity = source.Velocity;
        var rotated = new Vector2(
            velocity.X * MathF.Cos(angle) - velocity.Y * MathF.Sin(angle),
            velocity.X * MathF.Sin(angle) + velocity.Y * MathF.Cos(angle));

        return new Ball(source.Sprite, source.Position, source.Speed, source.HitSound, rotated);
    }
}