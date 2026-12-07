using Gum.Forms;
using Gum.Forms.Controls;
using MonoGameLibrary;
using PongPass.Scenes;

namespace PongPass;

public class Game1 : Core
{
    // Configures the desktop game window and delegates startup to the scene system.
    public Game1() : base("PongPass", 1280, 720, false)
    {
    }

    // Initializes Gum UI support and starts the title scene.
    protected override void Initialize()
    {
        base.Initialize();
        InitializeGum();
        ChangeScene(new TitleScene());
    }

    // Registers Gum controls and navigation behavior for this MonoGame application.
    private void InitializeGum()
    {
        // Initialize the Gum service. The second parameter specifies
        // the version of the default visuals to use. V3 is the latest
        // version.
        Gum.GumService.Default.Initialize(this, DefaultVisualsVersion.V3);

        // Tell the Gum service which content manager to use. We will tell it to
        // use the global content manager from our Core.
        Gum.GumService.Default.ContentLoader.XnaContentManager = Core.Content;

        // Register keyboard input for UI control.
        FrameworkElement.KeyboardsForUiControl.Add(Gum.GumService.Default.Keyboard);

        // Register gamepad input for Ui control.
        FrameworkElement.GamePadsForUiControl.AddRange(Gum.GumService.Default.Gamepads);

        // Customize the tab reverse UI navigation to also trigger when the keyboard
        // Up arrow key is pushed.
        FrameworkElement.TabReverseKeyCombos.Add(
        new KeyCombo() { PushedKey = (Gum.Forms.Input.Keys)Microsoft.Xna.Framework.Input.Keys.Up });

        // Customize the tab UI navigation to also trigger when the keyboard
        // Down arrow key is pushed.
        FrameworkElement.TabKeyCombos.Add(
        new KeyCombo() { PushedKey = (Gum.Forms.Input.Keys)Microsoft.Xna.Framework.Input.Keys.Down });

        // The assets created for the UI were done so at 1/4th the size to keep the size of the
        // texture atlas small.  So we will set the default canvas size to be 1/4th the size of
        // the game's resolution then tell gum to zoom in by a factor of 4.
        Gum.GumService.Default.CanvasWidth = GraphicsDevice.PresentationParameters.BackBufferWidth / 4.0f;
        Gum.GumService.Default.CanvasHeight = GraphicsDevice.PresentationParameters.BackBufferHeight / 4.0f;
        Gum.GumService.Default.Renderer.Camera.Zoom = 4.0f;
    }

}
