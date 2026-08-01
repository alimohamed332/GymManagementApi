using GymManagementApi.DTOs.Common;

namespace GymManagementApi.DTOs.Member
{
    public class MemberListQuery : PaginationQuery
    {
        public string? Search { get; set; }
        public string Gender { get; set; } = "all";
        public string Status { get; set; } = "all";
        public string? SubscriptionType { get; set; }
    }
}
