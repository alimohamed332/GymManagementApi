namespace GymManagementApi.Data.Entities
{
    public class Member
    {
        public int Id { get; set; }          
        public string Name { get; set; } = default!;
        public string Phone { get; set; } = default!;
        public Gender Gender { get; set; }
        public int? PackageId { get; set; }
        public Package? Package { get; set; }
        public DateOnly SubscriptionStartDate { get; set; }
        public DateOnly SubscriptionEndDate { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        public MemberStatus ComputeStatus(DateOnly today) =>
            SubscriptionEndDate >= today ? MemberStatus.active : MemberStatus.expired;
    }
}
