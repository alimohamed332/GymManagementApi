namespace GymManagementApi.DTOs.DashboardStats
{
    public class DashboardChartsDto
    {
        public List<MonthlyRevenuePoint> MonthlyRevenue { get; set; } = new();
        public List<PackageDistributionPoint> PackageDistribution { get; set; } = new();
        public List<PeakHourPoint> PeakHours { get; set; } = new();
        public GenderDistributionDto GenderDistribution { get; set; } = new();
    }
}
