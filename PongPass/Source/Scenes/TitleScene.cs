using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using MonoGameLibrary;
using MonoGameLibrary.Scenes;

namespace PongPass.Scenes;

public sealed class TitleScene : Scene
{
	public override void Update(GameTime gameTime)
	{
		if (Core.Input.Keyboard.WasKeyJustPressed(Keys.Enter) ||
			Core.Input.Keyboard.WasKeyJustPressed(Keys.Space))
		{
			Core.ChangeScene(new GameScene());
		}
	}

	public override void Draw(GameTime gameTime)
	{
		Core.GraphicsDevice.Clear(Color.CornflowerBlue);
	}
}
