namespace rab.Api.Models
{
    public class SystemMetrics
    {
        public float CpuUsagePercent { get; set; }
        public int CpuCoreCount { get; set; }
        public float RamUsedPercent { get; set; }
        public float RamUsedGB { get; set; }
        public float RamTotalGB { get; set; }
        public List<DriveMetric> Drives { get; set; } = new();
        public DateTime Timestamp { get; set; }
    }

    public class DriveMetric
    {
        public string Name { get; set; } = string.Empty;
        public float TotalGB { get; set; }
        public float FreeGB { get; set; }
        public float UsedPercent { get; set; }
    }
}
