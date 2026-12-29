using System;
using System.Diagnostics;
using System.Runtime.InteropServices;

// A slip contains aggregate counters only.
sealed class Slip {
    public readonly int Number;
    public readonly long Keys;
    public readonly long Clicks;
    public long Total { get { return Keys + Clicks; } }
    public readonly TimeSpan Duration;
    public readonly DateTime Printed;
    public Slip(int number, long keys, long clicks, TimeSpan duration, DateTime printed) {
        Number = number; Keys = keys; Clicks = clicks; Duration = duration; Printed = printed;
    }
    public string Serial { get { return Number.ToString("D4"); } }
    public string Elapsed {
        get { return Duration.TotalHours >= 1 ? ((int)Duration.TotalHours).ToString("D2") + ":" + Duration.ToString(@"mm\:ss") : Duration.ToString(@"mm\:ss"); }
    }
    public long Rate { get { return (long)Math.Round(Keys / Math.Max(1, Duration.TotalMinutes)); } }
    public int Level { get { return Total == 0 ? 0 : Total < 30 ? 1 : Total < 100 ? 2 : Total < 300 ? 3 : Total < 800 ? 4 : Total < 2000 ? 5 : 6; } }
    public string Title { get {
        if (Clicks > Keys && Level == 4) return "深海点按员";
        if (Clicks > Keys && Level == 5) return "鼠标冲浪王";
        return new [] { "等待开张", "浅水试探员", "带薪潜水员", "摸鱼小能手", "深海打字员", "键盘冲浪王", "赛博八爪鱼" }[Level];
    } }
    public string Quote { get { return new [] {
        "敲敲键盘，让小鱼游起来吧。", "水温刚好，适合慢慢来。", "人坐在工位，心已经下海。",
        "忙了这么久，该歇会儿了。", "这一带的鱼都被你惊醒了。", "浪花没追上你的手速。", "快让另外六只手也休息一下！"
    }[Level]; } }
}

sealed class Session {
    readonly Stopwatch clock = new Stopwatch();
    public long Keys { get; private set; }
    public long Clicks { get; private set; }
    public bool Empty { get { return Keys == 0 && Clicks == 0; } }
    public bool Paused { get; private set; }
    public int Number { get; private set; }
    public Session() { Number = 1; }
    public void Tap(int mousePresses = 0) {
        if (Paused) return;
        if (Empty) clock.Start();
        if (mousePresses == 0) Keys++;
        else Clicks += mousePresses;
    }
    public void Toggle() {
        Paused = !Paused;
        if (Paused) clock.Stop();
        else if (!Empty) clock.Start();
    }
    public Slip Snapshot() { return new Slip(Number, Keys, Clicks, clock.Elapsed, DateTime.Now); }
    public Slip Tear() {
        if (Empty) return null;
        Slip slip = Snapshot();
        clock.Reset(); Keys = Clicks = 0; Number++;
        return slip;
    }
}

static class TapInput {
    [StructLayout(LayoutKind.Sequential)]
    struct Device {
        public ushort usagePage, usage;
        public uint flags;
        public IntPtr target;
    }
    [DllImport("user32.dll", SetLastError = true)]
    static extern bool RegisterRawInputDevices(Device[] devices, uint count, uint size);
    // RAWINPUTHEADER followed by the larger of RAWMOUSE and RAWKEYBOARD.
    // A blittable stack buffer avoids a heap allocation on every mouse move.
    [StructLayout(LayoutKind.Explicit, Size=24)]
    struct Payload {
        [FieldOffset(2)] public ushort keyFlags;
        [FieldOffset(4)] public ushort mouseButtons;
    }
    [StructLayout(LayoutKind.Sequential)]
    struct Packet {
        public uint type, size;
        public IntPtr device, param;
        public Payload body;
    }
    [StructLayout(LayoutKind.Sequential)]
    struct ScreenPoint { public int x, y; }
    [DllImport("user32.dll")]
    static extern uint GetRawInputData(IntPtr input, uint cmd, out Packet data, ref uint size, uint header);
    [DllImport("user32.dll")]
    static extern uint GetMessagePos();
    [DllImport("user32.dll")]
    static extern IntPtr WindowFromPoint(ScreenPoint point);
    [DllImport("user32.dll")]
    static extern uint GetWindowThreadProcessId(IntPtr window, out uint process);
    static readonly uint ownProcess = (uint)Process.GetCurrentProcess().Id;

    public const int Message = 0xff; // WM_INPUT
    public static bool Listen(IntPtr window) {
        Device keyboard = new Device { usagePage = 1, usage = 6,
            flags = window == IntPtr.Zero ? 1u : 0x100u, target = window };
        Device mouse = keyboard;
        mouse.usage = 2;
        return RegisterRawInputDevices(new[] { keyboard, mouse }, 2, (uint)Marshal.SizeOf(keyboard));
    }
    static bool OverFishSlip() {
        uint p = GetMessagePos(), process;
        var point = new ScreenPoint { x = (short)p, y = (short)(p >> 16) };
        GetWindowThreadProcessId(WindowFromPoint(point), out process);
        return process == ownProcess;
    }
    internal static int PressCount(int flags) {
        // Only left, right, middle, X1 and X2 DOWN flags. A packet can carry several.
        int count = 0;
        for (int bits = flags & 0x155; bits != 0; bits &= bits - 1) count++;
        return count;
    }
    public static bool Record(IntPtr input, Session session) {
        uint header = (uint)(8 + 2 * IntPtr.Size);
        uint size = header + 24;
        Packet data;
        uint read = GetRawInputData(input, 0x10000003, out data, ref size, header);
        if (read == header + 16 && data.type == 1 && (data.body.keyFlags & 1) != 0) {
            session.Tap();
            return true;
        }
        if (read != header + 24 || data.type != 0) return false;
        int presses = PressCount(data.body.mouseButtons);
        if (presses == 0 || OverFishSlip()) return false;
        session.Tap(presses);
        return true;
    }
}
