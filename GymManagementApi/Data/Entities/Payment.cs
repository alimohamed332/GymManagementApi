namespace GymManagementApi.Data.Entities
{
    public class Payment
    {
        public int Id { get; set; }
        public int? MemberId { get; set; }
        public Member? Member { get; set; }
        public int? PackageId { get; set; }
        public Package? Package { get; set; }
        public decimal Amount { get; set; }
        public TransactionType Type { get; set; }
        public DateOnly PaymentDate { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
