using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using MonoGameLibrary;
using MonoGameLibrary.Graphics;

namespace PongPass.GameObjects;

public class Ball
{
    private Sprite _sprite;
    private Vector2 _position;
    private Vector2 _velocity;
    private float _speed;
    private SoundEffect _hitSound;

    public Ball(Sprite sprite, Vector2 position, float speed, SoundEffect hitSound)
    {
        _sprite = sprite;
        _position = position;
        _velocity = new Vector2(1, 1); // Initial velocity
        _speed = speed;
        _hitSound = hitSound;
    }

    public void Update(GameTime gameTime, Paddle leftPaddle, Paddle rightPaddle)
    {
        // Update the ball's position based on its velocity and speed
        _position += _velocity * _speed * (float)gameTime.ElapsedGameTime.TotalSeconds;

        // Check for collisions with the screen top and bottom boundaries and reverse direction if necessary
        if (_position.Y < 0 || _position.Y + _sprite.Height > Core.GraphicsDevice.Viewport.Height)
        {
            _velocity.Y *= -1; // Reverse vertical direction
        }

        var ballBounds = new Rectangle((int)_position.X, (int)_position.Y, (int)_sprite.Width, (int)_sprite.Height);

        // Check for collisions with the left paddle
        if (ballBounds.Intersects(leftPaddle.Bounds))
        {
            _velocity.X *= -1; // Reverse horizontal direction
            _hitSound.Play(); // Play hit sound
        }

        // Check for collisions with the right paddle
        if (ballBounds.Intersects(rightPaddle.Bounds))
        {
            _velocity.X *= -1; // Reverse horizontal direction
            _hitSound.Play(); // Play hit sound
        }

        // Check for loss conditions (ball goes past paddles)
        if (_position.X < 0 || _position.X + _sprite.Width > Core.GraphicsDevice.Viewport.Width)
        {
            // Reset ball position to the center of the screen
            _position = new Vector2(Core.GraphicsDevice.Viewport.Width / 2, Core.GraphicsDevice.Viewport.Height / 2);
            _velocity = new Vector2(1, 1); // Reset velocity
        }
    }

    public void Draw()
    {
        _sprite.Draw(Core.SpriteBatch, _position);
    }
}
