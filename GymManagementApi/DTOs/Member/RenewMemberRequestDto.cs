using System.ComponentModel.DataAnnotations;

namespace GymManagementApi.DTOs.Member
{
    public class RenewMemberRequestDto
    {
        [Required(ErrorMessage = "The packageId field is required.")]
        public int PackageId { get; set; } 
    }
}
