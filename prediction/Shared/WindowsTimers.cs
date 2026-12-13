#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
using System;
using System.Runtime.InteropServices;
#endif

namespace PredictionBench
{
    // Windows 11 gives a process with no visible window coarse timers and may slow its clock, which turns a 60 fps cap
    // into about 32 for some processes of a case and not others. Every player asks for neither, so all keep their rate.
    public static class WindowsTimers
    {
#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
        [StructLayout(LayoutKind.Sequential)]
        private struct PowerThrottling { public uint version, controlMask, stateMask; }
        private const int ProcessPowerThrottling = 4;
        private const uint ExecutionSpeed = 1, IgnoreTimerResolution = 4;
        [DllImport("kernel32.dll")] private static extern IntPtr GetCurrentProcess();
        [DllImport("kernel32.dll")] private static extern bool SetProcessInformation(IntPtr process, int kind, ref PowerThrottling value, int size);
        [DllImport("winmm.dll")] private static extern uint timeBeginPeriod(uint milliseconds);

        public static void Keep()
        {
            var state = new PowerThrottling { version = 1, controlMask = ExecutionSpeed | IgnoreTimerResolution, stateMask = 0 };
            SetProcessInformation(GetCurrentProcess(), ProcessPowerThrottling, ref state, Marshal.SizeOf<PowerThrottling>());
            timeBeginPeriod(1);
        }
#else
        public static void Keep() { }
#endif
    }
}
