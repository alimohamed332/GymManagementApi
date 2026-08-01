namespace GymManagementApi.Data.Entities
{
    public class Attendance
    {
        public int Id { get; set; }      
        public int MemberId { get; set; }
        public Member? Member { get; set; }
        public TimeOnly CheckInTime { get; set; }
        public DateOnly AttendanceDate { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
