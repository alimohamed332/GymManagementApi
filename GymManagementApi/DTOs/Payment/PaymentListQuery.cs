using GymManagementApi.DTOs.Common;

namespace GymManagementApi.DTOs.Payment
{
    public class PaymentListQuery : PaginationQuery
    {
        public string? Search { get; set; }
        public string Gender { get; set; } = "all";
        public string TransactionType { get; set; } = "all"; // all / new_subscription / renewal
        public string? Date { get; set; }                     // yyyy-MM-dd
    }
}
