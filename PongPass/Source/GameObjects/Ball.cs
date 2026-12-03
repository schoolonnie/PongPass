using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using MonoGameLibrary;
using MonoGameLibrary.Graphics;

namespace PongPass.GameObjects;

public class Ball
{
    private enum AimingPlayer
    {
        None,
        Left,
        Right
    }

    private const float AimTurnRate = 1.5f;
    private const float MaxAimAngle = MathHelper.PiOver2 - 0.35f;
    private const float SpeedModifierDuration = 10f;
    private const float SpeedBoostMultiplier = 1.5f;
    private const float SlowDownMultiplier = 0.5f;
    private Sprite _sprite;
    private Vector2 _position;
    private Vector2 _velocity;
    private float _baseSpeed;
    private float _speed;
    private SoundEffect _hitSound;
    private AimingPlayer _aimingPlayer;
    private float _speedBoostTimer;
    private float _slowDownTimer;

    private float _doublePointsDuration = 20f; // Duration for double points effect in seconds

    public Ball(Sprite sprite, Vector2 position, float speed, SoundEffect hitSound, Vector2? velocity = null)
    {
        _sprite = sprite;
        _position = position;
        _velocity = velocity ?? new Vector2(1, 1);
        _baseSpeed = speed;
        _speed = speed;
        _hitSound = hitSound;
    }

    public Sprite Sprite => _sprite;
    public Vector2 Position => _position;
    public Vector2 Velocity => _velocity;
    public float Speed => _speed;
    public SoundEffect HitSound => _hitSound;
    public Rectangle Bounds => new Rectangle((int)_position.X, (int)_position.Y, (int)_sprite.Width, (int)_sprite.Height);
    public bool HitPaddle { get; set; } = false;
    public bool MissedPaddle { get; set; } = false;
    public bool DoublePoints { get; set; } = false;

    public void Respawn()
    {
        _position = new Vector2(
            Core.GraphicsDevice.Viewport.Width / 2,
            Core.GraphicsDevice.Viewport.Height / 2);
        _velocity = new Vector2(1, 1);
        _aimingPlayer = AimingPlayer.None;
        MissedPaddle = false;
    }

    public void ApplySpeedBoost()
    {
        _speedBoostTimer = SpeedModifierDuration;
        RefreshSpeed();
    }

    public void ApplySlowDown()
    {
        _slowDownTimer = SpeedModifierDuration;
        RefreshSpeed();
    }

    public void Update(
        GameTime gameTime,
        Paddle leftPaddle,
        Paddle rightPaddle,
        bool leftAimUp,
        bool leftAimDown,
        bool rightAimUp,
        bool rightAimDown)
    {
        HitPaddle = false; // Reset the HitPaddle flag at the start of each update
        MissedPaddle = false; // Reset the MissedPaddle flag at the start of each update

        if (IsDoublePointsTimer(gameTime))
        {
            DoublePoints = true;
        }
        else
        {
            DoublePoints = false;
        }

        UpdateSpeed(gameTime);
        UpdateAim(gameTime, leftAimUp, leftAimDown, rightAimUp, rightAimDown);

        // Update the ball's position based on its velocity and speed
        _position += _velocity * _speed * (float)gameTime.ElapsedGameTime.TotalSeconds;

        // Check for collisions with the screen top and bottom boundaries and reverse direction if necessary
        if (_position.Y < 0 || _position.Y + _sprite.Height > Core.GraphicsDevice.Viewport.Height)
        {
            _velocity.Y *= -1; // Reverse vertical direction
        }


        // Check for collisions with the left paddle
        if (Bounds.Intersects(leftPaddle.Bounds))
        {
            _velocity.X *= -1; // Reverse horizontal direction
            _aimingPlayer = AimingPlayer.Left;
            _hitSound.Play(); // Play hit sound
            HitPaddle = true;
        }

        // Check for collisions with the right paddle
        if (Bounds.Intersects(rightPaddle.Bounds))
        {
            _velocity.X *= -1; // Reverse horizontal direction
            _aimingPlayer = AimingPlayer.Right;
            _hitSound.Play(); // Play hit sound
            HitPaddle = true;
        }

        // Check for loss conditions (ball goes past paddles)
        if (_position.X < 0 || _position.X + _sprite.Width > Core.GraphicsDevice.Viewport.Width)
        {
            _aimingPlayer = AimingPlayer.None;
            MissedPaddle = true;
        }

        float ballCenterX = _position.X + _sprite.Width / 2f;
        float screenMidpoint = Core.GraphicsDevice.Viewport.Width / 2f;
        if ((_aimingPlayer == AimingPlayer.Left && ballCenterX >= screenMidpoint) ||
            (_aimingPlayer == AimingPlayer.Right && ballCenterX <= screenMidpoint))
        {
            _aimingPlayer = AimingPlayer.None;
        }

    }

    public void Draw()
    {
        _sprite.Draw(Core.SpriteBatch, _position);
    }

    private bool IsDoublePointsTimer(GameTime gameTime)
    {
        if (DoublePoints)
        {
            _doublePointsDuration -= (float)gameTime.ElapsedGameTime.TotalSeconds;
            if (_doublePointsDuration <= 0)
            {
                DoublePoints = false;
                _doublePointsDuration = 20f; // Reset the timer for the next double points effect
            }
        }
        return DoublePoints;
    }

    private void UpdateSpeed(GameTime gameTime)
    {
        float elapsedSeconds = (float)gameTime.ElapsedGameTime.TotalSeconds;
        _speedBoostTimer = MathF.Max(0f, _speedBoostTimer - elapsedSeconds);
        _slowDownTimer = MathF.Max(0f, _slowDownTimer - elapsedSeconds);

        RefreshSpeed();
    }

    private void RefreshSpeed()
    {
        float multiplier = 1f;
        if (_speedBoostTimer > 0f)
            multiplier *= SpeedBoostMultiplier;
        if (_slowDownTimer > 0f)
            multiplier *= SlowDownMultiplier;

        _speed = _baseSpeed * multiplier;
    }

    private void UpdateAim(
        GameTime gameTime,
        bool leftAimUp,
        bool leftAimDown,
        bool rightAimUp,
        bool rightAimDown)
    {
        bool aimUp;
        bool aimDown;

        if (_aimingPlayer == AimingPlayer.Left)
        {
            aimUp = leftAimUp;
            aimDown = leftAimDown;
        }
        else if (_aimingPlayer == AimingPlayer.Right)
        {
            aimUp = rightAimUp;
            aimDown = rightAimDown;
        }
        else
        {
            return;
        }

        if (aimUp == aimDown)
        {
            return;
        }

        float angle = MathF.Atan2(_velocity.Y, MathF.Abs(_velocity.X));
        float turnDirection = aimUp ? -1f : 1f;
        angle = MathHelper.Clamp(
            angle + turnDirection * AimTurnRate * (float)gameTime.ElapsedGameTime.TotalSeconds,
            -MaxAimAngle,
            MaxAimAngle);

        float velocityMagnitude = _velocity.Length();
        _velocity.X = MathF.Sign(_velocity.X) * velocityMagnitude * MathF.Cos(angle);
        _velocity.Y = velocityMagnitude * MathF.Sin(angle);
    }
}
