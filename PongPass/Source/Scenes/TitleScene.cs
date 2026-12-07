using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Gum.Forms.Controls;
using Gum.Forms.DefaultVisuals.V3;
using Gum.GueDeriving;
using Gum.Wireframe;
using MonoGameLibrary;
using MonoGameLibrary.Scenes;

namespace PongPass.Scenes;

public sealed class TitleScene : Scene
{
	private SoundEffect _uiSoundEffect;
	private Panel _titleScreenButtonsPanel;

	// Initializes scene UI after the base scene load cycle completes.
	public override void Initialize()
	{
		// LoadContent is called during base.Initialize().
		base.Initialize();
		
		InitializeUI();
	}

	// Loads the sound effect used for title-screen interactions.
	public override void LoadContent()
	{
		// Load the sound effect for UI interactions
		_uiSoundEffect = Core.Content.Load<SoundEffect>("audio/ui");
	}

	// Starts the game from keyboard input and updates the Gum UI service.
	public override void Update(GameTime gameTime)
	{
		if (Core.Input.Keyboard.WasKeyJustPressed(Keys.Enter) ||
			Core.Input.Keyboard.WasKeyJustPressed(Keys.Space))
		{
			Core.ChangeScene(new GameScene());
		}
		Gum.GumService.Default.Update(gameTime);
	}

	// Clears the screen and draws the title scene UI.
	public override void Draw(GameTime gameTime)
	{
		Core.GraphicsDevice.Clear(Color.CadetBlue);
		Gum.GumService.Default.Draw();
	}

	// Builds the title text, start button, and their container layout.
	private void CreateTitlePanel()
	{
		// Create a panel to hold the title text
		var titlePanel = new Panel();
		titlePanel.Dock(Dock.Top);
		titlePanel.Height = 100;
		// Create title text and add it to the title panel
		var titleText = new TextRuntime();
		titleText.Anchor(Anchor.Center);
		titleText.Text = "PongPass";
		titleText.FontScale = 1.0f;
		titlePanel.AddChild(titleText);
		titlePanel.AddToRoot();
		// Create a container to hold all of our buttons
		_titleScreenButtonsPanel = new Panel();
		_titleScreenButtonsPanel.Dock(Dock.Fill);
		_titleScreenButtonsPanel.AddToRoot();

		var startButton = new Button();
		startButton.Anchor(Anchor.Bottom);
		startButton.X = 0;
		startButton.Y = -12;
		startButton.Width = 70;
		startButton.Text = "Start";
		var startButtonVisual = (ButtonVisual)startButton.Visual;
		startButtonVisual.BackgroundColor = Color.DarkSlateGray;
		startButtonVisual.ForegroundColor = Color.White;
		startButtonVisual.FocusedIndicatorColor = Color.Gold;
		startButton.Click += HandleStartClicked;
		_titleScreenButtonsPanel.AddChild(startButton);

		startButton.IsFocused = true;
	}

	// Plays UI feedback and changes to the game scene when Start is activated.
	private void HandleStartClicked(object sender, EventArgs e)
	{
		// A UI interaction occurred, play the sound effect
		Core.Audio.PlaySoundEffect(_uiSoundEffect);

		// Change to the game scene to start the game.
		Core.ChangeScene(new GameScene());
	}

	// Clears previous Gum elements and creates a fresh title screen.
	private void InitializeUI()
	{
		// Clear out any previous UI in case we came here from
		// a different screen:
		Gum.GumService.Default.Root.Children.Clear();

		CreateTitlePanel();
	}
}
