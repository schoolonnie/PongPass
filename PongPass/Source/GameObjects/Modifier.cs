using Microsoft.Xna.Framework;
using MonoGameLibrary;
using MonoGameLibrary.Graphics;

namespace PongPass.GameObjects;

public class Modifier
{
    private Sprite _sprite;
    private Vector2 _position;
    private float _lifespan; // in seconds
    
    public Modifier(Sprite sprite, Vector2 position, float lifespan)
    {
        _sprite = sprite;
        _position = position;
        _lifespan = lifespan;
    }

    public Sprite Sprite => _sprite;
    public Vector2 Position => _position;
    public float Lifespan => _lifespan;
    public Rectangle Bounds => new Rectangle((int)_position.X, (int)_position.Y, (int)_sprite.Width, (int)_sprite.Height);
    private bool _collected;

    public bool IsExpired => _collected || _lifespan <= 0;

    public void OnCollision(Ball ball)
    {
        if (_collected)
            return;

        _collected = true;
        ApplyEffect(ball);
    }

    public virtual void ApplyEffect(Ball ball)
    {
    }

    public void UpdateLifespan(GameTime gameTime)
    {
        _lifespan -= (float)gameTime.ElapsedGameTime.TotalSeconds;
    }

    public virtual void Update(GameTime gameTime, Ball ball)
    {
        if (IsExpired)
            return;
        if (ball.Bounds.Intersects(this.Bounds))
        {
            OnCollision(ball);
        }
    }

    public void Draw()
    {
        _sprite.Draw(Core.SpriteBatch, _position);
    }
}