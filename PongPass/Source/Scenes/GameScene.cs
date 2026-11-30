using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using MonoGameLibrary;
using MonoGameLibrary.Scenes;
using MonoGameLibrary.Graphics;
using MonoGameLibrary.Audio;
using PongPass.GameObjects;

namespace PongPass.Scenes;

public class GameScene : Scene
{
    private enum GameState
    {
        Playing,
        Paused,
        GameOver
    }
	private GameState _gameState;
	private Paddle _leftPaddle;
	private Paddle _rightPaddle;
	private Ball _ball;

	public override void Initialize()
    {

        base.Initialize();
    }

    public override void LoadContent()
    {
        TextureAtlas atlas = TextureAtlas.FromFile(Core.Content, "images/atlas-definition.xml");
        Sprite paddleSprite = atlas.CreateSprite("paddle");

        SoundEffect hitSound = Core.Content.Load<SoundEffect>("audio/hit");

        _leftPaddle = new Paddle(paddleSprite, new Vector2(50, Core.GraphicsDevice.Viewport.Height / 2 - 50), 300f);
        _rightPaddle = new Paddle(paddleSprite, new Vector2(Core.GraphicsDevice.Viewport.Width - 50 - paddleSprite.Width, Core.GraphicsDevice.Viewport.Height / 2 - 50), 300f);
        _ball = new Ball(atlas.CreateSprite("ball"), new Vector2(Core.GraphicsDevice.Viewport.Width / 2, Core.GraphicsDevice.Viewport.Height / 2), 200f, hitSound);
    }

	public override void Update(GameTime gameTime)
	{
		_leftPaddle.Update(gameTime, GameController.LeftMoveUp(), GameController.LeftMoveDown());
        _rightPaddle.Update(gameTime, GameController.RightMoveUp(), GameController.RightMoveDown());
        _ball.Update(gameTime, _leftPaddle, _rightPaddle);
	}
	public override void Draw(GameTime gameTime)
	{
		Core.GraphicsDevice.Clear(Color.Black);
        Core.SpriteBatch.Begin();
		_leftPaddle.Draw();
		_rightPaddle.Draw();
		_ball.Draw();
        Core.SpriteBatch.End();
	}
}
