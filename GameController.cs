using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using MonoGameLibrary;
using MonoGameLibrary.Input;

namespace DungeonSlime;

/// <summary>
/// Provides a game-specific input abstraction that maps physical inputs
/// to game actions, bridging our input system with game-specific functionality.
/// </summary>
public class GameController
{
    private static KeyboardInfo SKeyboard => Core.Input.Keyboard;
    private static GamePadInfo SGamePad => Core.Input.GamePads[(int)PlayerIndex.One];

    /// <summary>
    /// Returns true if the player has triggered the "move up" action.
    /// </summary>
    public static bool MoveUp()
    {
        return SKeyboard.WasKeyJustPressed(Keys.Up) ||
               SKeyboard.WasKeyJustPressed(Keys.W) ||
               SGamePad.WasButtonJustPressed(Buttons.DPadUp) ||
               SGamePad.WasButtonJustPressed(Buttons.LeftThumbstickUp);
    }

    /// <summary>
    /// Returns true if the player has triggered the "move down" action.
    /// </summary>
    public static bool MoveDown()
    {
        return SKeyboard.WasKeyJustPressed(Keys.Down) ||
               SKeyboard.WasKeyJustPressed(Keys.S) ||
               SGamePad.WasButtonJustPressed(Buttons.DPadDown) ||
               SGamePad.WasButtonJustPressed(Buttons.LeftThumbstickDown);
    }

    /// <summary>
    /// Returns true if the player has triggered the "move left" action.
    /// </summary>
    public static bool MoveLeft()
    {
        return SKeyboard.WasKeyJustPressed(Keys.Left) ||
               SKeyboard.WasKeyJustPressed(Keys.A) ||
               SGamePad.WasButtonJustPressed(Buttons.DPadLeft) ||
               SGamePad.WasButtonJustPressed(Buttons.LeftThumbstickLeft);
    }

    /// <summary>
    /// Returns true if the player has triggered the "move right" action.
    /// </summary>
    public static bool MoveRight()
    {
        return SKeyboard.WasKeyJustPressed(Keys.Right) ||
               SKeyboard.WasKeyJustPressed(Keys.D) ||
               SGamePad.WasButtonJustPressed(Buttons.DPadRight) ||
               SGamePad.WasButtonJustPressed(Buttons.LeftThumbstickRight);
    }

    /// <summary>
    /// Returns true if the player has triggered the "pause" action.
    /// </summary>
    public static bool Pause()
    {
        return SKeyboard.WasKeyJustPressed(Keys.Escape) ||
               SGamePad.WasButtonJustPressed(Buttons.Start);
    }

    /// <summary>
    /// Returns true if the player has triggered the "action" button,
    /// typically used for menu confirmation.
    /// </summary>
    public static bool Action()
    {
        return SKeyboard.WasKeyJustPressed(Keys.Enter) ||
               SGamePad.WasButtonJustPressed(Buttons.A);
    }
}