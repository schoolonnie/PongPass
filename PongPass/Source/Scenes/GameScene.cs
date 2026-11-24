using Microsoft.Xna.Framework;
using MonoGameLibrary;
using MonoGameLibrary.Scenes;

namespace PongPass.Scenes;

public sealed class GameScene : Scene
{
	public override void Draw(GameTime gameTime)
	{
		Core.GraphicsDevice.Clear(Color.Black);
	}
}
