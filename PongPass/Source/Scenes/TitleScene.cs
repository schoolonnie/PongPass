using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Gum.Forms.Controls;
using Gum.GueDeriving;
using MonoGameLibrary;
using MonoGameLibrary.Scenes;

namespace PongPass.Scenes;

public sealed class TitleScene : Scene
{
	private SoundEffect _uiSoundEffect;
	private Panel _titleScreenButtonsPanel;

	public override void Initialize()
	{
		// LoadContent is called during base.Initialize().
		base.Initialize();
		
		InitializeUI();
	}

	public override void LoadContent()
	{
		// Load the sound effect for UI interactions
		_uiSoundEffect = Core.Content.Load<SoundEffect>("audio/ui");
	}

	public override void Update(GameTime gameTime)
	{
		if (Core.Input.Keyboard.WasKeyJustPressed(Keys.Enter) ||
			Core.Input.Keyboard.WasKeyJustPressed(Keys.Space))
		{
			Core.ChangeScene(new GameScene());
		}
		Gum.GumService.Default.Update(gameTime);
	}

	public override void Draw(GameTime gameTime)
	{
		Core.GraphicsDevice.Clear(Color.CornflowerBlue);
		Gum.GumService.Default.Draw();
	}

	private void CreateTitlePanel()
	{
		// Create a container to hold all of our buttons
		_titleScreenButtonsPanel = new Panel();
		_titleScreenButtonsPanel.Dock(Gum.Wireframe.Dock.Fill);
		_titleScreenButtonsPanel.AddToRoot();

		var startButton = new Button();
		startButton.Anchor(Gum.Wireframe.Anchor.Bottom);
		startButton.X = 50;
		startButton.Y = -12;
		startButton.Width = 70;
		startButton.Text = "Start";
		startButton.Click += HandleStartClicked;
		_titleScreenButtonsPanel.AddChild(startButton);

		startButton.IsFocused = true;
	}

	private void HandleStartClicked(object sender, EventArgs e)
	{
		// A UI interaction occurred, play the sound effect
		Core.Audio.PlaySoundEffect(_uiSoundEffect);

		// Change to the game scene to start the game.
		Core.ChangeScene(new GameScene());
	}

	private void InitializeUI()
	{
		// Clear out any previous UI in case we came here from
		// a different screen:
		Gum.GumService.Default.Root.Children.Clear();

		CreateTitlePanel();
	}
}
