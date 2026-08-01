namespace GymManagementApi.DTOs.Member
{
    public class MemberResponseDto
    {
        public int Id { get; set; } 
        public int MemberCode { get; set; }
        public string Name { get; set; } = default!;
        public string Phone { get; set; } = default!;
        public string Gender { get; set; } = default!;
        public int? PackageId { get; set; }
        public string SubscriptionType { get; set; } = default!;  // package display name
        public string StartDate { get; set; } = default!;          // yyyy-MM-dd
        public string EndDate { get; set; } = default!;
        public string Status { get; set; } = default!;             // Arabic label, see Common.ArabicText// "active" / "expired"
    }
}
