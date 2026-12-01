using System.Runtime.InteropServices;
using rab.Api.Models;

namespace rab.Api.Services
{
    /// <summary>
    /// System metrics (CPU / RAM / drives) sampled via leak-free Win32 APIs.
    ///
    /// HISTORY: this used the Hardware.Info library, whose RefreshCPUList/
    /// RefreshMemoryStatus/RefreshDriveList go through WMI (ManagementObjectSearcher
    /// over COM). Polled every couple of seconds by MetricsBroadcaster, that leaked
    /// native/handle memory steadily (w3wp.exe climbing to tens of GB while the
    /// managed heap stayed small). We now read the same numbers with GetSystemTimes
    /// (CPU), GlobalMemoryStatusEx (RAM) and DriveInfo (drives) — none of which
    /// allocate unmanaged resources that need disposal.
    /// </summary>
    public class SystemMetricsService
    {
        private readonly object _lock = new();

        // Previous CPU time sample (raw 100ns ticks) for delta-based CPU%.
        private ulong _prevIdle;
        private ulong _prevKernel;
        private ulong _prevUser;
        private bool _hasPrevSample;

        public SystemMetrics GetMetrics()
        {
            lock (_lock)
            {
                var (usedPercent, usedGB, totalGB) = GetMemory();
                return new SystemMetrics
                {
                    CpuUsagePercent = MathF.Round(GetCpuUsagePercent(), 1),
                    CpuCoreCount = Environment.ProcessorCount,
                    RamUsedPercent = MathF.Round(usedPercent, 1),
                    RamUsedGB = MathF.Round(usedGB, 2),
                    RamTotalGB = MathF.Round(totalGB, 2),
                    Drives = GetDrives(),
                    Timestamp = DateTime.UtcNow,
                };
            }
        }

        // ── CPU ───────────────────────────────────────────────────────────────
        private float GetCpuUsagePercent()
        {
            if (!GetSystemTimes(out var idleFt, out var kernelFt, out var userFt))
                return 0f;

            // Kernel time INCLUDES idle time; busy = (kernel + user) - idle.
            var idle = ToTicks(idleFt);
            var kernel = ToTicks(kernelFt);
            var user = ToTicks(userFt);

            if (!_hasPrevSample)
            {
                _prevIdle = idle; _prevKernel = kernel; _prevUser = user;
                _hasPrevSample = true;
                return 0f; // first sample establishes the baseline
            }

            var idleDelta = idle - _prevIdle;
            var totalDelta = (kernel - _prevKernel) + (user - _prevUser);

            _prevIdle = idle; _prevKernel = kernel; _prevUser = user;

            if (totalDelta == 0) return 0f;
            var busy = totalDelta - idleDelta;
            return (float)(busy * 100.0 / totalDelta);
        }

        // ── RAM ───────────────────────────────────────────────────────────────
        private static (float usedPercent, float usedGB, float totalGB) GetMemory()
        {
            var status = new MEMORYSTATUSEX { dwLength = (uint)Marshal.SizeOf<MEMORYSTATUSEX>() };
            if (!GlobalMemoryStatusEx(ref status))
                return (0f, 0f, 0f);

            const double gb = 1024.0 * 1024 * 1024;
            var totalGB = (float)(status.ullTotalPhys / gb);
            var availGB = (float)(status.ullAvailPhys / gb);
            var usedGB = totalGB - availGB;
            var usedPercent = totalGB > 0 ? (usedGB / totalGB) * 100f : 0f;
            return (usedPercent, usedGB, totalGB);
        }

        // ── Drives ────────────────────────────────────────────────────────────
        private static List<DriveMetric> GetDrives()
        {
            var drives = new List<DriveMetric>();
            const double gb = 1024.0 * 1024 * 1024;

            foreach (var drive in DriveInfo.GetDrives())
            {
                try
                {
                    if (!drive.IsReady) continue;
                    var totalGB = (float)(drive.TotalSize / gb);
                    if (totalGB <= 0) continue;

                    var freeGB = (float)(drive.TotalFreeSpace / gb);
                    var usedPercent = ((totalGB - freeGB) / totalGB) * 100f;
                    var name = !string.IsNullOrEmpty(drive.VolumeLabel) ? drive.VolumeLabel : drive.Name;

                    drives.Add(new DriveMetric
                    {
                        Name = name,
                        TotalGB = MathF.Round(totalGB, 2),
                        FreeGB = MathF.Round(freeGB, 2),
                        UsedPercent = MathF.Round(usedPercent, 1)
                    });
                }
                catch { /* unreadable/unmapped drive — skip */ }
            }
            return drives;
        }

        private static ulong ToTicks(FILETIME ft) =>
            ((ulong)(uint)ft.dwHighDateTime << 32) | (uint)ft.dwLowDateTime;

        // ── Win32 interop ──────────────────────────────────────────────────────
        [StructLayout(LayoutKind.Sequential)]
        private struct FILETIME { public int dwLowDateTime; public int dwHighDateTime; }

        [StructLayout(LayoutKind.Sequential)]
        private struct MEMORYSTATUSEX
        {
            public uint dwLength;
            public uint dwMemoryLoad;
            public ulong ullTotalPhys;
            public ulong ullAvailPhys;
            public ulong ullTotalPageFile;
            public ulong ullAvailPageFile;
            public ulong ullTotalVirtual;
            public ulong ullAvailVirtual;
            public ulong ullAvailExtendedVirtual;
        }

        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool GetSystemTimes(out FILETIME lpIdleTime, out FILETIME lpKernelTime, out FILETIME lpUserTime);

        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool GlobalMemoryStatusEx(ref MEMORYSTATUSEX lpBuffer);
    }
}
