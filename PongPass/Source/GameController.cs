using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using MonoGameLibrary;
using MonoGameLibrary.Input;

namespace PongPass;

/// <summary>
/// Provides a game-specific input abstraction that maps physical inputs
/// to game actions, bridging our input system with game-specific functionality.
/// </summary>
public static class GameController
{
    private static KeyboardInfo s_keyboard => Core.Input.Keyboard;
    private static GamePadInfo s_gamePad => Core.Input.GamePads[(int)PlayerIndex.One];

    /// <summary>
    /// Returns true if the Left player has triggered the "move up" action.
    /// </summary>
    public static bool LeftMoveUp()
    {
        return s_keyboard.IsKeyDown(Keys.W) || 
               s_gamePad.IsButtonDown(Buttons.LeftThumbstickUp);

    }

    /// <summary>
    /// Returns true if the Left player has triggered the "move down" action.
    /// </summary>
    public static bool LeftMoveDown()
    {
        return s_keyboard.IsKeyDown(Keys.S) ||
               s_gamePad.IsButtonDown(Buttons.LeftThumbstickDown);
    }

    /// <summary>
    /// Returns true if the Right player has triggered the "move up" action.
    /// </summary>
    public static bool RightMoveUp()
    {
        return s_keyboard.IsKeyDown(Keys.Up) ||
               s_gamePad.IsButtonDown(Buttons.RightThumbstickUp);
    }

    /// <summary>
    /// Returns true if the Right player has triggered the "move down" action.
    /// </summary>
    public static bool RightMoveDown()
    {
        return s_keyboard.IsKeyDown(Keys.Down) ||
               s_gamePad.IsButtonDown(Buttons.RightThumbstickDown);
    }

    /// <summary>
    /// Returns true if the player has triggered the "pause" action.
    /// </summary>
    public static bool Pause()
    {
        return s_keyboard.WasKeyJustPressed(Keys.Escape) ||
               s_gamePad.WasButtonJustPressed(Buttons.Start);
    }

    /// <summary>
    /// Returns true if the player has triggered the "action" button,
    /// typically used for menu confirmation.
    /// </summary>
    public static bool Action()
    {
        return s_keyboard.WasKeyJustPressed(Keys.Enter) ||
               s_gamePad.WasButtonJustPressed(Buttons.A);
    }
}
