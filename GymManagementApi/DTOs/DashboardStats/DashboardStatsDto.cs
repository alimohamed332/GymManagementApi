namespace GymManagementApi.DTOs.DashboardStats
{
    public class DashboardStatsDto
    {
        public int TotalMembers { get; set; }
        public int ActiveMembers { get; set; }
        public int TotalPackages { get; set; }
        public int TodayAttendance { get; set; }
        public int ExpiredMembers { get; set; }
        public int ExpiringSoon { get; set; }
        public decimal CurrentMonthRevenue { get; set; }
        public decimal YearRevenue { get; set; }
    }
}
