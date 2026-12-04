using InControl;

namespace Overcooked2ControllerPatch
{
    // Xbox Wireless Controller (Xbox Series X|S style) over Bluetooth on macOS, as Unity 2017.4 sees it.
    // Mapping measured with the calibration tool in tools/ControllerCalibration.
    //
    // Left out on purpose:
    //  - LT/RT: Unity's old Mac input never sees them (no axis or button moves when they are pulled).
    //  - D-pad: arrives on analog 4/5 but rotated by 45 degrees and reads as "up" at rest,
    //    so mapping it as-is would make the game think D-pad up is always held.
    public class XboxSeriesMacBTProfile : UnityInputDeviceProfile
    {
        public XboxSeriesMacBTProfile()
        {
            Name = "Xbox Wireless Controller";
            Meta = "Xbox Wireless Controller over Bluetooth on OS X";
            SupportedPlatforms = new[] { "OS X" };

            // Exact name Unity reports; the regex also catches small variations (case-insensitive, substring).
            JoystickNames = new[] { "Microsoft Xbox Wireless Controller" };
            JoystickRegex = new[] { "Xbox Wireless Controller" };

            ButtonMappings = new[]
            {
                Map("A", InputControlType.Action1, Button0),
                Map("B", InputControlType.Action2, Button1),
                Map("X", InputControlType.Action3, Button3),
                Map("Y", InputControlType.Action4, Button4),
                Map("Left Bumper", InputControlType.LeftBumper, Button6),
                Map("Right Bumper", InputControlType.RightBumper, Button7),
                // The game binds its own pause/start action to InControl's Start (or Options) and its back
                // action to Back (StandardActionSet.CreateForJoystick); it never reads Menu or View.
                Map("View", InputControlType.Back, Button10),
                Map("Menu", InputControlType.Start, Button11),
                Map("Left Stick Button", InputControlType.LeftStickButton, Button13),
                Map("Right Stick Button", InputControlType.RightStickButton, Button14),
            };

            // Same axes as the game's own Xbox One profile: up is negative on Y,
            // which InControl's stick helpers already expect.
            AnalogMappings = new[]
            {
                LeftStickLeftMapping(Analog0),
                LeftStickRightMapping(Analog0),
                LeftStickUpMapping(Analog1),
                LeftStickDownMapping(Analog1),
                RightStickLeftMapping(Analog2),
                RightStickRightMapping(Analog2),
                RightStickUpMapping(Analog3),
                RightStickDownMapping(Analog3),
            };
        }

        static InputControlMapping Map(string handle, InputControlType target, InputControlSource source)
        {
            return new InputControlMapping { Handle = handle, Target = target, Source = source };
        }
    }
}
