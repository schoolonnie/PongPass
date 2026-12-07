using System;
using Microsoft.Xna.Framework;
using MonoGameLibrary;
using MonoGameLibrary.Graphics;

namespace PongPass.GameObjects;

public class Paddle
{
    private Sprite _sprite;
    private Vector2 _position;
    private float _speed;

    public Vector2 Position => _position;
    public Rectangle Bounds => new((int)_position.X, (int)_position.Y, (int)_sprite.Width, (int)_sprite.Height);

    // Creates a paddle with its sprite, starting position, and movement speed.
    public Paddle(Sprite sprite, Vector2 position, float speed)
    {
        _sprite = sprite;
        _position = position;
        _speed = speed;
    }

    // Updates the paddle movement speed.
    public void SetSpeed(float speed)
    {
        _speed = speed;
    }

    // Moves the paddle upward by an amount based on elapsed time.
    public void MoveUp(GameTime gameTime)
    {
        _position.Y -= _speed * (float)gameTime.ElapsedGameTime.TotalSeconds;
    }

    // Moves the paddle downward by an amount based on elapsed time.
    public void MoveDown(GameTime gameTime)
    {
        _position.Y += _speed * (float)gameTime.ElapsedGameTime.TotalSeconds;
    }

    // Moves the paddle according to input and clamps it inside the screen.
    public void Update(GameTime gameTime, bool moveUp, bool moveDown)
    {
        if (moveUp)
        {
            MoveUp(gameTime);
        }
        else if (moveDown)
        {
            MoveDown(gameTime);
        }
        
        // Clamp the paddle's position to stay within the screen boundaries
        _position.Y = MathHelper.Clamp(_position.Y, 0, Core.GraphicsDevice.Viewport.Height - _sprite.Height);
    }

    // Draws the paddle at its current position.
    public void Draw()
    {
        _sprite.Draw(Core.SpriteBatch, _position);
    }
}