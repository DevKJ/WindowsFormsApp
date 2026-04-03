using System.Diagnostics;
using System.Management;

namespace SystemMonitorNet8;

public class SystemMonitor : IDisposable
{
    private PerformanceCounter? cpuCounter;
    private PerformanceCounter? ramCounter;
    private PerformanceCounter? networkSentCounter;
    private PerformanceCounter? networkReceivedCounter;
    private long? cachedTotalMemoryMB;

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

            var category = new PerformanceCounterCategory("Network Interface");
            var instanceNames = category.GetInstanceNames();

            if (instanceNames.Length > 0)
            {
                string networkInstance = instanceNames[0];
                networkSentCounter = new PerformanceCounter("Network Interface", "Bytes Sent/sec", networkInstance);
                networkReceivedCounter = new PerformanceCounter("Network Interface", "Bytes Received/sec", networkInstance);
            }
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Error initializing counters: {ex.Message}");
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

    public long GetTotalMemoryMB()
    {
        if (cachedTotalMemoryMB.HasValue)
            return cachedTotalMemoryMB.Value;

        try
        {
            // .NET 8에서는 GCMemoryInfo 사용 가능
            var gcMemory = GC.GetGCMemoryInfo();
            cachedTotalMemoryMB = gcMemory.TotalAvailableMemoryBytes / (1024 * 1024);
            return cachedTotalMemoryMB.Value;
        }
        catch
        {
            // Fallback: WMI 사용
            try
            {
                using var searcher = new ManagementObjectSearcher("SELECT TotalVisibleMemorySize FROM Win32_OperatingSystem");
                foreach (ManagementObject obj in searcher.Get())
                {
                    var totalKB = Convert.ToInt64(obj["TotalVisibleMemorySize"]);
                    cachedTotalMemoryMB = totalKB / 1024;
                    return cachedTotalMemoryMB.Value;
                }
            }
            catch { }
        }

        cachedTotalMemoryMB = 16384;
        return cachedTotalMemoryMB.Value;
    }

    public float GetDiskUsage()
    {
        try
        {
            var systemDrive = DriveInfo.GetDrives().FirstOrDefault(d => d.IsReady && d.Name.StartsWith("C"));
            if (systemDrive != null)
            {
                long totalSpace = systemDrive.TotalSize;
                long usedSpace = totalSpace - systemDrive.TotalFreeSpace;
                return totalSpace > 0 ? ((float)usedSpace / totalSpace) * 100 : 0;
            }
        }
        catch { }
        return 0;
    }

    public (float upload, float download) GetNetworkSpeed()
    {
        try
        {
            float sent = networkSentCounter?.NextValue() ?? 0;
            float received = networkReceivedCounter?.NextValue() ?? 0;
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
        GC.SuppressFinalize(this);
    }
}
