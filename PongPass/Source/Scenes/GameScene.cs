using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using MonoGameLibrary;
using MonoGameLibrary.Scenes;
using MonoGameLibrary.Graphics;
using PongPass.GameObjects;
using PongPass.UI;

namespace PongPass.Scenes;

public class GameScene : Scene
{
    private enum GameState
    {
        Playing,
        Paused,
        GameOver
    }
    private enum ModifierType
    {
        SpeedBoost,
        SlowDown,
        MultiBall,
        DoublePoints,
        Wall
    }
	private GameState _gameState;
    private bool _previousExitOnEscape;
	private Paddle _leftPaddle;
	private Paddle _rightPaddle;
    private float _paddleSpeed = 300f; // Default paddle speed
	private List<Ball> _balls;
    private List<Ball> _pendingBalls;
    private int _score;
    private int _highScore;
    private List<Modifier> _modifiers;
    private Random _random;
    private float _modifierSpawnTimer;
    private GameSceneUI _gameSceneUI;
    private const float ModifierSpawnInterval = 30f; // seconds
    private const int PointsPerHit = 20; // points awarded for hitting the ball
    private const int PointsPerMiss = 100; // points deducted for missing the ball
    private const float ModifierLifespan = 20f; // seconds

	public override void Initialize()
    {
        _previousExitOnEscape = Core.ExitOnEscape;
        Core.ExitOnEscape = false;
        base.Initialize();
        _random = new Random();
        _modifiers = new List<Modifier>();
        _score = 100;
        _highScore = 0;
        _modifierSpawnTimer = 0f;
        _pendingBalls = new List<Ball>();
        InitializeUI();
    }

    public override void UnloadContent()
    {
        Core.ExitOnEscape = _previousExitOnEscape;
        base.UnloadContent();
    }

    public override void LoadContent()
    {
        TextureAtlas atlas = TextureAtlas.FromFile(Core.Content, "images/atlas-definition.xml");
        Sprite paddleSprite = atlas.CreateSprite("paddle");

        SoundEffect hitSound = Core.Content.Load<SoundEffect>("audio/hit");

        _leftPaddle = new Paddle(paddleSprite, new Vector2(50, Core.GraphicsDevice.Viewport.Height / 2 - 50), _paddleSpeed);
        _rightPaddle = new Paddle(paddleSprite, new Vector2(Core.GraphicsDevice.Viewport.Width - 50 - paddleSprite.Width, Core.GraphicsDevice.Viewport.Height / 2 - 50), _paddleSpeed);
        _balls = new List<Ball>
        {
            new Ball(atlas.CreateSprite("ball"), new Vector2(Core.GraphicsDevice.Viewport.Width / 2, Core.GraphicsDevice.Viewport.Height / 2), 200f, hitSound)
        };
    }

	public override void Update(GameTime gameTime)
	{
        // Ensure the UI is always updated
        _gameSceneUI.Update(gameTime);

        // If the game is in a game over state, immediately return back
        // here.
        if (_gameState == GameState.GameOver)
        {
            return;
        }

        // If the pause button is pressed, toggle the pause state.
        if (GameController.Pause())
        {
            TogglePause();
        }

        // At this point, if the game is paused, just return back early.
        if (_gameState == GameState.Paused)
        {
            return;
        }

        bool leftMoveUp = GameController.LeftMoveUp();
        bool leftMoveDown = GameController.LeftMoveDown();
        bool rightMoveUp = GameController.RightMoveUp();
        bool rightMoveDown = GameController.RightMoveDown();
		_leftPaddle.Update(gameTime, leftMoveUp, leftMoveDown);
        _rightPaddle.Update(gameTime, rightMoveUp, rightMoveDown);
        foreach (var ball in _balls)
        {
            ball.Update(
                gameTime,
                _leftPaddle,
                _rightPaddle,
                leftMoveUp,
                leftMoveDown,
                rightMoveUp,
                rightMoveDown);
        }
        UpdateModifiers(gameTime);
        CheckHitOrMiss();
        HandleMissedBalls();
        UpdatePaddleSpeed();
        CheckGameOver();
	}
	public override void Draw(GameTime gameTime)
	{
		Core.GraphicsDevice.Clear(Color.Black);
        Core.SpriteBatch.Begin();
		_leftPaddle.Draw();
		_rightPaddle.Draw();
		foreach (var ball in _balls)
		{
			ball.Draw();
		}
        foreach (var modifier in _modifiers)
        {
            modifier.Draw();
        }
        Core.SpriteBatch.End();
        _gameSceneUI.Draw();
	}

    private void UpdateModifiers(GameTime gameTime)
    {
        foreach (var modifier in _modifiers)
        {
            foreach (var ball in _balls)
            {
                if (modifier is ModMultiBall multiBall)
                {
                    if (!ball.Bounds.Intersects(modifier.Bounds))
                        continue;

                    _pendingBalls.Add(multiBall.CreateAdditionalBall(ball));
                    modifier.OnCollision(ball);
                    break; // One pickup, one activation
                }

                modifier.Update(gameTime, ball);
            }

            modifier.UpdateLifespan(gameTime);

            if (modifier.IsExpired)
            {
                _modifiers.Remove(modifier);
                break;
            }
        }

        _balls.AddRange(_pendingBalls);
        _pendingBalls.Clear();
        _modifierSpawnTimer += (float)gameTime.ElapsedGameTime.TotalSeconds;
        if (_modifierSpawnTimer >= ModifierSpawnInterval)
        {
            ModifierType randomType = (ModifierType)_random.Next(0, Enum.GetNames(typeof(ModifierType)).Length);
            SpawnModifier(randomType);
            _modifierSpawnTimer = 0;
        }
    }

    private void SpawnModifier(ModifierType type)
    {
        // Randomly choose a position for the modifier
        int x = _random.Next(100, Core.GraphicsDevice.Viewport.Width - 100);
        int y = _random.Next(100, Core.GraphicsDevice.Viewport.Height - 100);
        Vector2 position = new Vector2(x, y);

        TextureAtlas atlas = TextureAtlas.FromFile(Core.Content, "images/atlas-definition.xml");
        if (type == ModifierType.Wall)
        {
            Sprite wallSprite = atlas.CreateSprite("paddle");
            wallSprite.Color = Color.DarkGray;
            _modifiers.Add(new ModWall(wallSprite, position, ModifierLifespan + 20f)); // Wall lasts longer than other modifiers
            return;
        }

        string modifierName = type switch
        {
            ModifierType.SpeedBoost => "speed_boost",
            ModifierType.SlowDown => "slow_down",
            ModifierType.MultiBall => "multi_ball",
            ModifierType.DoublePoints => "double_points",
            _ => throw new ArgumentOutOfRangeException()
        };
        Sprite modifierSprite = atlas.CreateSprite(modifierName);
        modifierSprite.Scale = new Vector2(2f, 2f);
        switch (type)
        {
            case ModifierType.SpeedBoost:
                _modifiers.Add(new ModSpeedBoost(modifierSprite, position, ModifierLifespan));
                break;
            case ModifierType.SlowDown:
                _modifiers.Add(new ModSlowDown(modifierSprite, position, ModifierLifespan));
                break;
            case ModifierType.MultiBall:
                _modifiers.Add(new ModMultiBall(modifierSprite, position, ModifierLifespan));
                break;
            case ModifierType.DoublePoints:
                _modifiers.Add(new ModDoublePoints(modifierSprite, position, ModifierLifespan));
                break;
        }
    }

    private void CheckHitOrMiss()
    {
        foreach (var ball in _balls)
        {
            if (ball.HitPaddle)
            {
                if (ball.DoublePoints)
                {
                    _score += PointsPerHit * 2; // Double points for hitting the ball
                }
                else
                {
                    _score += PointsPerHit;
                }
            }
            else if (ball.MissedPaddle)
            {
                _score -= PointsPerMiss;
            }
        }

        if (_score > _highScore)
        {
            _highScore = _score;
        }

        _gameSceneUI.UpdateScoreText(_score);
        _gameSceneUI.UpdateHighScoreText(_highScore);
    }

    private void HandleMissedBalls()
    {
        for (int i = _balls.Count - 1; i >= 0; i--)
        {
            Ball ball = _balls[i];
            if (!ball.MissedPaddle)
                continue;

            if (_balls.Count == 1)
            {
                ball.Respawn();
            }
            else
            {
                _balls.RemoveAt(i);
            }
        }
    }

    private void TogglePause()
    {
        if (_gameState == GameState.Playing)
        {
            _gameState = GameState.Paused;
            _gameSceneUI.ShowPausePanel();
        }
        else if (_gameState == GameState.Paused)
        {
            _gameState = GameState.Playing;
            _gameSceneUI.HidePausePanel();
        }
    }

    private void UpdatePaddleSpeed()
    {
        // adjust speed at a constant rate based on score
        _paddleSpeed = 300f + (_score * 0.1f);
        _leftPaddle.SetSpeed(_paddleSpeed);
        _rightPaddle.SetSpeed(_paddleSpeed);

        float ballSpeed = 200f + (_score * 0.1f);
        foreach (var ball in _balls)
        {
            ball.SetBaseSpeed(ballSpeed);
        }
    }

    private void CheckGameOver()
    {
        if (_score <= 0)
        {
            _gameState = GameState.GameOver;
            _gameSceneUI.ShowGameOverPanel();
        }
    }

    private void HandleResumeButtonClicked(object sender, EventArgs e)
    {
        _gameState = GameState.Playing;
    }

    private void HandleQuitButtonClicked(object sender, EventArgs e)
    {
        Core.ChangeScene(new TitleScene());
    }

    private void HandleRetryButtonClicked(object sender, EventArgs e)
    {
        Core.ChangeScene(new GameScene());
    }

    private void InitializeUI()
    {
        Gum.GumService.Default.Root.Children.Clear();

        _gameSceneUI = new GameSceneUI();
        _gameSceneUI.ResumeButtonClick += HandleResumeButtonClicked;
        _gameSceneUI.QuitButtonClick += HandleQuitButtonClicked;
        _gameSceneUI.RetryButtonClick += HandleRetryButtonClicked;
        _gameSceneUI.UpdateScoreText(_score);
        _gameSceneUI.UpdateHighScoreText(_highScore);
    }
}
