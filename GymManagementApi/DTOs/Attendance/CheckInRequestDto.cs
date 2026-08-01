using System.ComponentModel.DataAnnotations;

namespace GymManagementApi.DTOs.Attendance
{
    public class CheckInRequestDto
    {
        [Required(ErrorMessage = "The memberCode field is required.")]
        public int MemberCode { get; set; }
    }
}
