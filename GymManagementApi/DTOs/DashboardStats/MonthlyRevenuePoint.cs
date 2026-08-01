namespace GymManagementApi.DTOs.DashboardStats
{
    public class MonthlyRevenuePoint
    {
        public string Month { get; set; } = default!;
        public decimal Revenue { get; set; }
    }
}
