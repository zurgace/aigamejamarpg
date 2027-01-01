using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Flow
{
    /// <summary>
    /// Keyboard and gamepad menu focus. Mouse hover still works.
    /// </summary>
    public static class MenuNav
    {
        public static int Move(int index, int count)
        {
            if (count <= 0)
                return 0;
            if (Down())
                index++;
            if (Up())
                index--;
            if (index < 0)
                index = count - 1;
            if (index >= count)
                index = 0;
            return index;
        }

        public static bool Confirm()
        {
            bool keyboard = Keyboard.current != null &&
                (Keyboard.current.enterKey.wasPressedThisFrame || Keyboard.current.spaceKey.wasPressedThisFrame);
            bool pad = Gamepad.current != null && Gamepad.current.buttonSouth.wasPressedThisFrame;
            return keyboard || pad;
        }

        public static bool Left()
        {
            bool keyboard = Keyboard.current != null &&
                (Keyboard.current.leftArrowKey.wasPressedThisFrame || Keyboard.current.aKey.wasPressedThisFrame);
            bool pad = Gamepad.current != null &&
                (Gamepad.current.dpad.left.wasPressedThisFrame || Gamepad.current.leftStick.left.wasPressedThisFrame);
            return keyboard || pad;
        }

        public static bool Right()
        {
            bool keyboard = Keyboard.current != null &&
                (Keyboard.current.rightArrowKey.wasPressedThisFrame || Keyboard.current.dKey.wasPressedThisFrame);
            bool pad = Gamepad.current != null &&
                (Gamepad.current.dpad.right.wasPressedThisFrame || Gamepad.current.leftStick.right.wasPressedThisFrame);
            return keyboard || pad;
        }

        static bool Down()
        {
            bool keyboard = Keyboard.current != null &&
                (Keyboard.current.downArrowKey.wasPressedThisFrame || Keyboard.current.sKey.wasPressedThisFrame);
            bool pad = Gamepad.current != null &&
                (Gamepad.current.dpad.down.wasPressedThisFrame || Gamepad.current.leftStick.down.wasPressedThisFrame);
            return keyboard || pad;
        }

        static bool Up()
        {
            bool keyboard = Keyboard.current != null &&
                (Keyboard.current.upArrowKey.wasPressedThisFrame || Keyboard.current.wKey.wasPressedThisFrame);
            bool pad = Gamepad.current != null &&
                (Gamepad.current.dpad.up.wasPressedThisFrame || Gamepad.current.leftStick.up.wasPressedThisFrame);
            return keyboard || pad;
        }
    }
}
