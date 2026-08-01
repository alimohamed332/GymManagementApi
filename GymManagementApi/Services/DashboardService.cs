using GymManagementApi.Data;
using GymManagementApi.Data.Entities;
using GymManagementApi.DTOs.Common;
using GymManagementApi.DTOs.DashboardStats;
using Microsoft.EntityFrameworkCore;

namespace GymManagementApi.Services
{
    public interface IDashboardService
    {
        Task<ApiResponse<DashboardStatsDto>> GetStatsAsync();
        Task<ApiResponse<DashboardChartsDto>> GetChartsAsync();
    }

    public class DashboardService : IDashboardService
    {
        private readonly AppDbContext _db;

        // ASSUMPTION: "expiring soon" isn't defined by the spec. Using a 7-day window
        // (active now, but ends within the next week). Adjust here if you meant something else.
        private const int ExpiringSoonWindowDays = 7;

        // Fixed buckets the spec's peakHours example uses. Each check-in is assigned to the
        // nearest bucket by hour-of-day.
        private static readonly (int Hour, string Label)[] PeakHourBuckets =
        {
        (8, "8 AM"), (10, "10 AM"), (12, "12 PM"), (14, "2 PM"),
        (16, "4 PM"), (18, "6 PM"), (20, "8 PM"), (22, "10 PM")
    };

        public DashboardService(AppDbContext db)
        {
            _db = db;
        }

        public async Task<ApiResponse<DashboardStatsDto>> GetStatsAsync()
        {
            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            var monthStart = new DateOnly(today.Year, today.Month, 1);
            var yearStart = new DateOnly(today.Year, 1, 1);
            var expiringCutoff = today.AddDays(ExpiringSoonWindowDays);

            var totalMembers = await _db.Members.CountAsync();
            var activeMembers = await _db.Members.CountAsync(m => m.SubscriptionEndDate >= today);
            var expiredMembers = totalMembers - activeMembers;
            var expiringSoon = await _db.Members.CountAsync(m => /*m.SubscriptionEndDate >= today &&*/ m.SubscriptionEndDate <= expiringCutoff);
            var totalPackages = await _db.Packages.CountAsync();
            var todayAttendance = await _db.Attendances.CountAsync(a => a.AttendanceDate == today);

            var currentMonthRevenue = await _db.Payments.Where(p => p.PaymentDate >= monthStart && p.PaymentDate <= today)
                .SumAsync(p => (decimal?)p.Amount) ?? 0;

            var yearRevenue = await _db.Payments.Where(p => p.PaymentDate >= yearStart && p.PaymentDate <= today)
                .SumAsync(p => (decimal?)p.Amount) ?? 0;

            var stats = new DashboardStatsDto
            {
                TotalMembers = totalMembers,
                ActiveMembers = activeMembers,
                TotalPackages = totalPackages,
                TodayAttendance = todayAttendance,
                ExpiredMembers = expiredMembers,
                ExpiringSoon = expiringSoon,
                CurrentMonthRevenue = currentMonthRevenue,
                YearRevenue = yearRevenue
            };


            return ApiResponse<DashboardStatsDto>.Ok(stats, "Stats has been calculated");
        }

        public async Task<ApiResponse<DashboardChartsDto>> GetChartsAsync()
        {
            var currentYear = DateTime.UtcNow.Year;
            var currentMonth = DateTime.UtcNow.Month;

            var payments = await _db.Payments.Where(p => p.PaymentDate.Year == currentYear)
                .Select(p => new { p.PaymentDate.Month, p.Amount })
                .ToListAsync();

            var revenueByMonth = payments.GroupBy(p => p.Month)
                .ToDictionary(g => g.Key, g => g.Sum(p => p.Amount));

            var monthlyRevenue = Enumerable.Range(1, 12)
                .Select(m => new MonthlyRevenuePoint
                {
                    Month = new DateTime(currentYear, m, 1).ToString("MMMM"),
                    Revenue = revenueByMonth.TryGetValue(m, out var sum) ? sum : 0
                })
                .ToList();

            // ASSUMPTION: counts every member ever assigned to a package (not just active ones) —
            // matches "distribution" more naturally than only counting currently-active members.
            var packageDistribution = await _db.Packages
                .Select(pkg => new PackageDistributionPoint
                {
                    PackageName = pkg.Name,
                    Count = _db.Members.Count(m => m.PackageId == pkg.Id)
                })
                .ToListAsync();

            // ASSUMPTION: peak hours aggregate ALL-TIME check-ins, not just today's — a single
            // day's data would be too sparse to show a meaningful "peak hour" pattern.
            var checkInHours = await _db.Attendances.Where(a => a.AttendanceDate.Month == currentMonth) //last month only
                .Select(a => a.CheckInTime.Hour)
                .ToListAsync();

            var peakHours = PeakHourBuckets
                .Select(bucket => new PeakHourPoint
                {
                    Hour = bucket.Label,
                    CheckIns = checkInHours.Count(h => NearestBucketHour(h) == bucket.Hour)
                })
                .ToList();

            var maleCount = await _db.Members.CountAsync(m => m.Gender == Gender.male);
            var femaleCount = await _db.Members.CountAsync(m => m.Gender == Gender.female);

           var charts =  new DashboardChartsDto
           {
               MonthlyRevenue = monthlyRevenue,
               PackageDistribution = packageDistribution,
               PeakHours = peakHours,
               GenderDistribution = new GenderDistributionDto { Male = maleCount, Female = femaleCount }
           };

            return ApiResponse<DashboardChartsDto>.Ok(charts, "Charts has been calculated");
        }

        private static int NearestBucketHour(int hour)
        {
            var bucketHours = PeakHourBuckets.Select(b => b.Hour).ToArray();
            return bucketHours.OrderBy(b => Math.Min(Math.Abs(b - hour), 24 - Math.Abs(b - hour))).First();
        }
    }
}
