using System;
using System.Diagnostics;
using System.Runtime.InteropServices;

// A slip contains aggregate counters only.
sealed class Slip {
    public readonly int Number;
    public readonly long Keys;
    public readonly TimeSpan Duration;
    public readonly DateTime Printed;
    public Slip(int number, long keys, TimeSpan duration, DateTime printed) {
        Number = number; Keys = keys; Duration = duration; Printed = printed;
    }
    public string Serial { get { return Number.ToString("D4"); } }
    public string Elapsed {
        get { return Duration.TotalHours >= 1 ? ((int)Duration.TotalHours).ToString("D2") + ":" + Duration.ToString(@"mm\:ss") : Duration.ToString(@"mm\:ss"); }
    }
    public long Rate { get { return (long)Math.Round(Keys / Math.Max(1, Duration.TotalMinutes)); } }
    public int Level { get { return Keys == 0 ? 0 : Keys < 30 ? 1 : Keys < 100 ? 2 : Keys < 300 ? 3 : Keys < 800 ? 4 : Keys < 2000 ? 5 : 6; } }
    public string Title { get { return new [] { "等待开张", "浅水试探员", "带薪潜水员", "摸鱼小能手", "深海打字员", "键盘冲浪王", "赛博八爪鱼" }[Level]; } }
    public string Quote { get { return new [] {
        "敲敲键盘，让小鱼游起来吧。", "水温刚好，适合慢慢来。", "人坐在工位，心已经下海。",
        "该敲的都敲了，该歇会儿了。", "这一带的鱼都被你敲醒了。", "浪花没追上你的手速。", "快让另外六只手也休息一下！"
    }[Level]; } }
}

sealed class Session {
    readonly Stopwatch clock = new Stopwatch();
    public long Keys { get; private set; }
    public bool Paused { get; private set; }
    public int Number { get; private set; }
    public Session() { Number = 1; }
    public void Tap() {
        if (Paused) return;
        if (Keys == 0) clock.Start();
        Keys++;
    }
    public void Toggle() {
        Paused = !Paused;
        if (Paused) clock.Stop();
        else if (Keys > 0) clock.Start();
    }
    public Slip Snapshot() { return new Slip(Number, Keys, clock.Elapsed, DateTime.Now); }
    public Slip Tear() {
        if (Keys == 0) return null;
        Slip slip = Snapshot();
        clock.Reset(); Keys = 0; Number++;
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
    [DllImport("user32.dll")]
    static extern uint GetRawInputData(IntPtr input, uint cmd, IntPtr data, ref uint size, uint header);

    public const int Message = 0xff; // WM_INPUT
    public static bool Listen(IntPtr window) {
        Device d = new Device { usagePage = 1, usage = 6,
            flags = window == IntPtr.Zero ? 1u : 0x100u, target = window };
        return RegisterRawInputDevices(new[] { d }, 1, (uint)Marshal.SizeOf(d));
    }
    public static bool IsRelease(IntPtr input) {
        // RAWINPUTHEADER = two DWORDs + two pointer-sized fields.
        // Read only device type and RI_KEY_BREAK. Never decode a key.
        uint header = (uint)(8 + 2 * IntPtr.Size);
        uint size = header + 16;
        IntPtr data = Marshal.AllocHGlobal((int)size);
        try {
            uint read = GetRawInputData(input, 0x10000003, data, ref size, header);
            return read == header + 16 && Marshal.ReadInt32(data) == 1 &&
                   (Marshal.ReadInt16(data, (int)header + 2) & 1) != 0;
        } finally { Marshal.FreeHGlobal(data); }
    }
}
