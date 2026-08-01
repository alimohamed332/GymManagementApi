using System.ComponentModel.DataAnnotations;

namespace GymManagementApi.DTOs.Member
{
    public class MemberRequestDto
    {
        [Required(ErrorMessage = "The name field is required.")]
        [MinLength(3, ErrorMessage = "The name must be at least 3 characters.")]
        public string Name { get; set; } = default!;

        [Required(ErrorMessage = "The phone field is required.")]
        [RegularExpression(@"^01[0125]\d{8}$", ErrorMessage = "The phone must be a valid Egyptian mobile number.")]
        public string Phone { get; set; } = default!;

        [Required(ErrorMessage = "The gender field is required.")]
        [RegularExpression("^(male|female)$", ErrorMessage = "The gender must be male or female.")]
        public string Gender { get; set; } = default!;

        [Required(ErrorMessage = "The packageId field is required.")]
        public int PackageId { get; set; } 
    }
}
