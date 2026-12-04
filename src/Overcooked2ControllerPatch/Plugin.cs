using System.Collections.Generic;
using System.Text;
using BepInEx;
using HarmonyLib;
using InControl;

namespace Overcooked2ControllerPatch
{
    [BepInPlugin("simonize.overcooked2.controllerpatch", "Overcooked 2 Controller Patch", "1.0.1")]
    public class Plugin : BaseUnityPlugin
    {
        string lastDevices = "";

        void Awake()
        {
            new Harmony("simonize.overcooked2.controllerpatch").PatchAll(typeof(Plugin).Assembly);
            Logger.LogInfo("Patch applied: Xbox Wireless Controller profile will be registered");
        }

        // Log InControl's device list whenever it changes, so the log shows which profile each controller got.
        void Update()
        {
            if (InputManager.Devices == null) return;
            var sb = new StringBuilder();
            foreach (var d in InputManager.Devices) sb.Append("[" + d.Name + "] ");
            var devices = sb.ToString();
            if (devices != lastDevices)
            {
                Logger.LogInfo("InControl devices: " + devices);
                lastDevices = devices;
            }
        }
    }

    // InControl 1.5.12 fills its list of controller profiles in the private method
    // UnityInputDeviceManager.AddSystemDeviceProfiles(), called from the manager's constructor right
    // before it looks at the connected joysticks. Adding our profile at the front of that list lets
    // "Microsoft Xbox Wireless Controller" match it instead of the "Unknown Controller" fallback.
    // ___systemDeviceProfiles (three underscores + field name) is Harmony's way of passing in that private field.
    [HarmonyPatch(typeof(UnityInputDeviceManager), "AddSystemDeviceProfiles")]
    static class RegisterXboxProfile
    {
        static void Postfix(List<InputDeviceProfile> ___systemDeviceProfiles)
        {
            ___systemDeviceProfiles.Insert(0, new XboxSeriesMacBTProfile());
        }
    }
}
