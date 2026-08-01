using GymManagementApi.DTOs.Common;

namespace GymManagementApi.DTOs.Attendance
{
    public class PresenceListQuery : PaginationQuery
    {
        public string? Search { get; set; }
        public string Gender { get; set; } = "all";
        public string? SubscriptionType { get; set; }
        public string? Date { get; set; }                        // defaults to today if omitted, per spec
    }
}
