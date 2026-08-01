namespace GymManagementApi.DTOs.Attendance
{
    public class PresenceResponseDto
    {
        public int Id { get; set; } = default!;
        public int MemberCode { get; set; } = default!;
        public string Name { get; set; } = default!;
        public string Gender { get; set; } = default!;
        public string Package { get; set; } = default!;
        public string Date { get; set; } = default!;           // yyyy-MM-dd
        public string Time { get; set; } = default!;           // HH:mm
        public string CreatedAt { get; set; } = default!;       // ISO-8601 with timezone
        public string Status { get; set; } = default!;          
    }
}
