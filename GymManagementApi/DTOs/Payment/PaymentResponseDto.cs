namespace GymManagementApi.DTOs.Payment
{
    public class PaymentResponseDto
    {
        public int Id { get; set; } = default!;
        public int? SubscriberCode { get; set; } = default!;   // = Member.Id (spec's "SUB-xxxx" example looks like a typo/inconsistency vs MEM- elsewhere)
        public string SubscriberName { get; set; } = default!;
        public string Gender { get; set; } = default!;
        public string Type { get; set; } = default!;              // machine value: new_subscription / renewal
        public string PackageName { get; set; } = default!;
        public string TransactionType { get; set; } = default!;   // Arabic display string, see Common.ArabicText
        public decimal Amount { get; set; }
        public string Date { get; set; } = default!;               // yyyy-MM-dd
        public string Time { get; set; } = default!;               // HH:mm
        public string CreatedAt { get; set; } = default!;          // ISO-8601 with timezone
    }
}
