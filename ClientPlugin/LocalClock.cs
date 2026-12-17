using System;
using System.Globalization;
using System.IO;
using Sandbox.Graphics;
using VRage.Game.Components;
using VRage.Input;
using VRage.Plugins;
using VRage.Utils;
using VRageMath;

namespace LocalClock
{
    public sealed class Plugin : IPlugin
    {
        public void Init(object game) { }
        public void Update() { }
        public void Dispose() { }
    }

    [MySessionComponentDescriptor(MyUpdateOrder.NoUpdate)]
    public sealed class Clock : MySessionComponentBase
    {
        readonly string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "SpaceEngineers", "LocalClock.ini");
        int mode;
        bool seconds = true;
        bool held;
        string display, notice;
        DateTime until;
        long last = -1;
        static readonly string[] names = { "System", "12 hour", "24 hour" };

        public override void LoadData()
        {
            try {
                if (!File.Exists(path)) return;
                foreach (string line in File.ReadAllLines(path)) {
                    if (line == "Format=12") mode = 1;
                    if (line == "Format=24") mode = 2;
                    if (line == "Seconds=False") seconds = false;
                }
            } catch (IOException) { Warn(); }
              catch (UnauthorizedAccessException) { Warn(); }
        }

        void Warn() {
            notice = "Clock settings unavailable";
            until = DateTime.UtcNow.AddSeconds(5);
        }

        void Save() {
            last = -1;
            notice = names[mode] + (seconds ? " + seconds" : " / minutes");
            until = DateTime.UtcNow.AddSeconds(2);
            try {
                File.WriteAllLines(path, new [] { "Format=" + new [] {"System","12","24"}[mode], "Seconds=" + seconds });
            } catch (IOException) { Warn(); }
              catch (UnauthorizedAccessException) { Warn(); }
        }

        public static string Format(DateTime time, int choice, bool withSeconds, CultureInfo culture) {
            bool twelve = choice == 1 || (choice == 0 && culture.DateTimeFormat.ShortTimePattern.Contains("h"));
            string pattern = (twelve ? "h:mm" : "HH:mm") + (withSeconds ? ":ss" : "");
            if (!twelve) return time.ToString(pattern, culture);
            string marker = time.ToString("tt", culture);
            return time.ToString(pattern, culture) + " " + (String.IsNullOrWhiteSpace(marker) ? time.ToString("tt", CultureInfo.InvariantCulture) : marker);
        }

        [System.Runtime.InteropServices.DllImport("kernel32.dll", CharSet=System.Runtime.InteropServices.CharSet.Unicode, ExactSpelling=true)]
        static extern int GetUserDefaultLocaleName(System.Text.StringBuilder name, int length);
        static string NativeLocale() {
            var name = new System.Text.StringBuilder(85);
            return GetUserDefaultLocaleName(name, 85) > 0 ? name.ToString() : CultureInfo.CurrentCulture.Name;
        }

        public override void Draw() {
            var input = MyInput.Static;
            bool combo = input != null && input.IsAnyCtrlKeyPressed() && input.IsAnyShiftKeyPressed();
            bool f = combo && input.IsKeyPress(MyKeys.F9);
            bool s = combo && input.IsKeyPress(MyKeys.F10);
            if (!held && (f || s)) {
                if (f) mode = (mode + 1) % 3;
                else seconds = !seconds;
                Save();
            }
            held = f || s;
            var now = DateTime.Now;
            long stamp = now.Ticks / TimeSpan.TicksPerSecond;
            if (stamp != last) {
                display = Format(now, mode, seconds, new CultureInfo(NativeLocale(), true));
                last = stamp;
            }
            Label(display, .016f, .88f);
            if (DateTime.UtcNow < until) Label(notice, .05f, .65f);
        }

        static void Label(string text, float y, float scale) {
            var pos = new Vector2(.5f, y);
            var align = MyGuiDrawAlignEnum.HORISONTAL_CENTER_AND_VERTICAL_TOP;
            MyGuiManager.DrawString("White", text, pos + new Vector2(.001f,.002f), scale, Color.Black, align);
            MyGuiManager.DrawString("White", text, pos, scale, Color.White, align);
        }
    }
}

