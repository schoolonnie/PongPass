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

    public Paddle(Sprite sprite, Vector2 position, float speed)
    {
        _sprite = sprite;
        _position = position;
        _speed = speed;
    }

    public void SetSpeed(float speed)
    {
        _speed = speed;
    }

    public void MoveUp(GameTime gameTime)
    {
        _position.Y -= _speed * (float)gameTime.ElapsedGameTime.TotalSeconds;
    }

    public void MoveDown(GameTime gameTime)
    {
        _position.Y += _speed * (float)gameTime.ElapsedGameTime.TotalSeconds;
    }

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

    public void Draw()
    {
        _sprite.Draw(Core.SpriteBatch, _position);
    }
}