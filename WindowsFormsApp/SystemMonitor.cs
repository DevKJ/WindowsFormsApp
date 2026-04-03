using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Management;

namespace WindowsFormsApp
{
    public class DiskUsageInfo
    {
        public string DriveName { get; set; } = "C:";
        public float UsagePercent { get; set; }
        public double UsedSpaceGb { get; set; }
        public double FreeSpaceGb { get; set; }
        public double TotalSpaceGb { get; set; }

        public string StatusText
        {
            get
            {
                if (UsagePercent >= 85)
                {
                    return "위험";
                }

                if (UsagePercent >= 70)
                {
                    return "주의";
                }

                return "정상";
            }
        }
    }

    public class SystemMonitor
    {
        private PerformanceCounter cpuCounter;
        private PerformanceCounter ramCounter;
        private PerformanceCounter networkSentCounter;
        private PerformanceCounter networkReceivedCounter;

        public SystemMonitor()
        {
            InitializeCounters();
        }

        private void InitializeCounters()
        {
            try
            {
                cpuCounter = new PerformanceCounter("Processor", "% Processor Time", "_Total");
                ramCounter = new PerformanceCounter("Memory", "Available MBytes");

                // 네트워크 어댑터 찾기
                var category = new PerformanceCounterCategory("Network Interface");
                var instanceNames = category.GetInstanceNames();

                if (instanceNames.Length > 0)
                {
                    // 첫 번째 활성 네트워크 어댑터 사용
                    string networkInstance = instanceNames[0];
                    networkSentCounter = new PerformanceCounter("Network Interface", "Bytes Sent/sec", networkInstance);
                    networkReceivedCounter = new PerformanceCounter("Network Interface", "Bytes Received/sec", networkInstance);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error initializing counters: {ex.Message}");
            }
        }

        public float GetCpuUsage()
        {
            try
            {
                return cpuCounter?.NextValue() ?? 0;
            }
            catch
            {
                return 0;
            }
        }

        public float GetMemoryUsage()
        {
            try
            {
                var availableMB = ramCounter?.NextValue() ?? 0;
                var totalMemory = GetTotalMemoryMB();
                var usedMemory = totalMemory - availableMB;
                return totalMemory > 0 ? (usedMemory / totalMemory) * 100 : 0;
            }
            catch
            {
                return 0;
            }
        }

        public long GetUsedMemoryMB()
        {
            try
            {
                var availableMB = ramCounter?.NextValue() ?? 0;
                var totalMemory = GetTotalMemoryMB();
                return (long)(totalMemory - availableMB);
            }
            catch
            {
                return 0;
            }
        }

        private long? cachedTotalMemoryMB = null;

        public long GetTotalMemoryMB()
        {
            if (cachedTotalMemoryMB.HasValue)
                return cachedTotalMemoryMB.Value;

            try
            {
                using (ManagementObjectSearcher searcher = new ManagementObjectSearcher("SELECT TotalVisibleMemorySize FROM Win32_OperatingSystem"))
                {
                    foreach (ManagementObject obj in searcher.Get())
                    {
                        var totalKB = Convert.ToInt64(obj["TotalVisibleMemorySize"]);
                        cachedTotalMemoryMB = totalKB / 1024;
                        return cachedTotalMemoryMB.Value;
                    }
                }
            }
            catch { }

            cachedTotalMemoryMB = 16384; // Default 16GB
            return cachedTotalMemoryMB.Value;
        }

        public float GetDiskUsage()
        {
            return GetDiskUsageInfo().UsagePercent;
        }

        public DiskUsageInfo GetDiskUsageInfo()
        {
            try
            {
                DriveInfo systemDrive = DriveInfo.GetDrives().FirstOrDefault(d => d.IsReady && d.Name.StartsWith("C"));
                if (systemDrive != null)
                {
                    long totalSpace = systemDrive.TotalSize;
                    long usedSpace = totalSpace - systemDrive.TotalFreeSpace;
                    return new DiskUsageInfo
                    {
                        DriveName = systemDrive.Name.TrimEnd('\\'),
                        UsagePercent = totalSpace > 0 ? ((float)usedSpace / totalSpace) * 100 : 0,
                        UsedSpaceGb = usedSpace / 1024d / 1024d / 1024d,
                        FreeSpaceGb = systemDrive.TotalFreeSpace / 1024d / 1024d / 1024d,
                        TotalSpaceGb = totalSpace / 1024d / 1024d / 1024d
                    };
                }
            }
            catch { }

            return new DiskUsageInfo();
        }

        public (float upload, float download) GetNetworkSpeed()
        {
            try
            {
                float sent = networkSentCounter?.NextValue() ?? 0;
                float received = networkReceivedCounter?.NextValue() ?? 0;
                // Mbps로 변환 (bytes/sec -> Mbits/sec)
                float uploadMbps = (sent * 8) / (1024 * 1024);
                float downloadMbps = (received * 8) / (1024 * 1024);
                return (uploadMbps, downloadMbps);
            }
            catch
            {
                return (0, 0);
            }
        }

        public void Dispose()
        {
            cpuCounter?.Dispose();
            ramCounter?.Dispose();
            networkSentCounter?.Dispose();
            networkReceivedCounter?.Dispose();
        }
    }
}
