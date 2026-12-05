using System.ComponentModel.DataAnnotations;

namespace GymMangmentSystem01.ViewModels.Members
{
    public class UpdateMemberViewModel
    {
        public string? Name { get; set; }
        [Required ( ErrorMessage = "Email is required." )]
        [EmailAddress ( ErrorMessage = "Invalid email format." )]
        [StringLength ( 100 , ErrorMessage = "Email cannot exceed 100 characters." )]
        public string Email { get; set; } = default!;

        [Required ( ErrorMessage = "Phone is required." )]
        [RegularExpression ( @"^(010|011|012)\d{8}$" , ErrorMessage = "Invalid phone number format" )]

        public string Phone { get; set; } = default!;

        [Required ( ErrorMessage = "Building number is required" )]
        [Range ( 1 , 9000 , ErrorMessage = "Building number must be a positive integer" )]
        [Display ( Name = "Building No." )]
        public int BuildingNumber { get; set; }

        [Required ( ErrorMessage = "Street is required" )]
        [StringLength ( 100 , ErrorMessage = "Street cannot exceed 100 characters" )]
        [RegularExpression ( @"^[a-zA-Z\s]+$" , ErrorMessage = "Street can only contain letters and spaces" )]
        public string Street { get; set; } = default!;

        [Required ( ErrorMessage = "City is required" )]
        [StringLength ( 100 , MinimumLength = 3 , ErrorMessage = "City cannot exceed 100 characters" )]
        [RegularExpression ( @"^[a-zA-Z\s]+$" , ErrorMessage = "City can only contain letters and spaces" )]
        public string City { get; set; } = default!;
    }
}
