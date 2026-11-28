using System.Collections.Generic;
using System.Text;
using BepInEx;
using InControl;
using UnityEngine;

namespace Overcooked2ControllerCalibration
{
    // Calibration wizard: shows one control at a time on screen and logs which raw Unity
    // button or axis it produces. Output goes to BepInEx/LogOutput.log and
    // ~/Library/Logs/Unity/Player.log. Keyboard: N = skip this control, R = start over.
    [BepInPlugin("simonize.overcooked2.controllercalibration", "Overcooked 2 Controller Calibration", "1.0.0")]
    public class Plugin : BaseUnityPlugin
    {
        const int Sticks = 4, Buttons = 20, Axes = 20;
        const float Threshold = 0.6f;

        static readonly string[] Steps =
        {
            "A", "B", "X", "Y",
            "Left bumper (LB)", "Right bumper (RB)",
            "View (two squares)", "Menu (three lines)",
            "Left stick click", "Right stick click",
            "Left stick RIGHT", "Left stick UP",
            "Right stick RIGHT", "Right stick UP",
            "Left trigger (LT), pull fully", "Right trigger (RT), pull fully",
            "D-pad UP", "D-pad DOWN", "D-pad LEFT", "D-pad RIGHT",
        };

        readonly string[,] axisNames = new string[Sticks, Axes];   // null = axis not defined in the game
        readonly float[,] baseline = new float[Sticks, Axes];
        readonly List<string> results = new List<string>();
        string lastJoysticks = "", lastDevices = "";

        int step;                    // index into Steps; Steps.Length means finished
        bool waitingForRelease;
        int heldStick, heldButton, heldAxis;
        float heldValue, settleUntil;
        GUIStyle style;

        void Start()
        {
            int found = 0;
            for (int j = 0; j < Sticks; j++)
                for (int a = 0; a < Axes; a++)
                {
                    var name = "joystick " + (j + 1) + " analog " + a;
                    try { Input.GetAxisRaw(name); axisNames[j, a] = name; found++; }
                    catch (System.Exception) { }
                }
            Logger.LogInfo("Calibration plugin started; " + found + " joystick axes defined");
            Restart();
        }

        void Restart()
        {
            step = 0;
            results.Clear();
            waitingForRelease = false;
            settleUntil = Time.unscaledTime + 1f;
            Logger.LogInfo("Calibration (re)started");
        }

        void Update()
        {
            LogNames();

            if (Input.GetKeyDown(KeyCode.R)) { Restart(); return; }
            if (step >= Steps.Length) return;
            if (Input.GetKeyDown(KeyCode.N))
            {
                Record("skipped");
                waitingForRelease = false;
                settleUntil = Time.unscaledTime + 0.3f;
                return;
            }

            if (waitingForRelease)
            {
                bool released = heldButton >= 0
                    ? !Input.GetKey(KeyCode.Joystick1Button0 + heldStick * 20 + heldButton)
                    : Mathf.Abs(Input.GetAxisRaw(axisNames[heldStick, heldAxis]) - heldValue) > 0.5f;
                if (released)
                {
                    waitingForRelease = false;
                    settleUntil = Time.unscaledTime + 0.3f;
                }
                return;
            }

            // Short pause between controls; meanwhile remember where every axis rests.
            if (Time.unscaledTime < settleUntil)
            {
                for (int j = 0; j < Sticks; j++)
                    for (int a = 0; a < Axes; a++)
                        if (axisNames[j, a] != null) baseline[j, a] = Input.GetAxisRaw(axisNames[j, a]);
                return;
            }

            // Buttons
            for (int j = 0; j < Sticks; j++)
                for (int b = 0; b < Buttons; b++)
                    if (Input.GetKeyDown(KeyCode.Joystick1Button0 + j * 20 + b))
                    {
                        Record("joystick " + (j + 1) + " button " + b);
                        heldStick = j; heldButton = b; heldAxis = -1;
                        waitingForRelease = true;
                        return;
                    }

            // Axes: take the one that moved furthest from where it rested
            int bestJ = -1, bestA = -1;
            float bestDelta = Threshold, bestValue = 0f;
            for (int j = 0; j < Sticks; j++)
                for (int a = 0; a < Axes; a++)
                {
                    if (axisNames[j, a] == null) continue;
                    float v = Input.GetAxisRaw(axisNames[j, a]);
                    float d = Mathf.Abs(v - baseline[j, a]);
                    if (d > bestDelta) { bestDelta = d; bestJ = j; bestA = a; bestValue = v; }
                }
            if (bestJ >= 0)
            {
                Record("joystick " + (bestJ + 1) + " analog " + bestA
                       + " (rest " + baseline[bestJ, bestA].ToString("F2")
                       + ", pressed " + bestValue.ToString("F2") + ")");
                heldStick = bestJ; heldButton = -1; heldAxis = bestA; heldValue = bestValue;
                waitingForRelease = true;
            }
        }

        void Record(string what)
        {
            var line = Steps[step] + " = " + what;
            results.Add(line);
            Logger.LogInfo("Calibration: " + line);
            step++;
            if (step == Steps.Length)
            {
                var sb = new StringBuilder("Calibration finished:");
                foreach (var r in results) sb.Append("\n    ").Append(r);
                Logger.LogInfo(sb.ToString());
            }
        }

        void LogNames()
        {
            var joysticks = "[" + string.Join("], [", Input.GetJoystickNames()) + "]";
            if (joysticks != lastJoysticks)
            {
                Logger.LogInfo("Unity joysticks: " + joysticks);
                lastJoysticks = joysticks;
            }

            if (InputManager.Devices == null) return;
            var sb = new StringBuilder();
            foreach (var d in InputManager.Devices) sb.Append("[" + d.Name + "] ");
            if (sb.ToString() != lastDevices)
            {
                Logger.LogInfo("InControl devices: " + sb);
                lastDevices = sb.ToString();
            }
        }

        void OnGUI()
        {
            if (style == null)
                style = new GUIStyle(GUI.skin.box)
                {
                    fontSize = 28,
                    alignment = TextAnchor.MiddleCenter,
                    wordWrap = true,
                };

            string text = step < Steps.Length
                ? "Controller calibration " + (step + 1) + "/" + Steps.Length
                  + "\n\nPress:  " + Steps[step]
                  + (waitingForRelease ? "\n(now release it)" : "")
                  + "\n\nN = skip this one,  R = start over"
                : "Calibration finished.\nQuit the game and check the log.";
            GUI.Box(new Rect(Screen.width / 2f - 350f, 40f, 700f, 240f), text, style);
        }
    }
}
