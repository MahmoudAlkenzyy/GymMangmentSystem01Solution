
using GymMangmentSystem01.Entities.Enums;
using System.ComponentModel.DataAnnotations;
namespace GymMangmentSystem01.ViewModels.Members
{
    public class CreateMemberViewModel
    {
        [Required ( ErrorMessage = "Photo is required" )]
        [Display ( Name = "Profile Photo" )]
        public IFormFile PhotoFile { get; set; } = default!;

        [Required ( ErrorMessage = "Name is required" )]
        [StringLength ( 50 , MinimumLength = 2 , ErrorMessage = "Name cannot exceed 100 characters" )]
        [RegularExpression ( @"^[a-zA-Z\s]+$" , ErrorMessage = "Name can only contain letters and spaces" )]
        public string Name { get; set; } = default!;


        [Required ( ErrorMessage = "Email is required" )]
        [StringLength ( 100 , MinimumLength = 2 , ErrorMessage = "Email cannot exceed 100 characters" )]
        [EmailAddress ( ErrorMessage = "Invalid email format" )]
        [DataType ( DataType.EmailAddress )]
        public string Email { get; set; }


        [Required ( ErrorMessage = "Phone is required" )]
        [RegularExpression ( @"^(010|011|012)\d{8}$" , ErrorMessage = "Invalid phone number format" )]
        [DataType ( DataType.PhoneNumber )]
        public string Phone { get; set; }


        [Required ( ErrorMessage = "Date of birth is required" )]
        [DataType ( DataType.Date )]
        [Display ( Name = "Date of Birth" )]
        public DateOnly DateOfBirth { get; set; }


        [Required ( ErrorMessage = "Gender is required" )]
        [EnumDataType ( typeof ( Gender ) , ErrorMessage = "Gender is invalid" )]
        public Gender Gender { get; set; }


        [Required ( ErrorMessage = "Building number is required" )]
        [Range ( 1 , 9000 , ErrorMessage = "Building number must be a positive integer" )]
        [Display ( Name = "Building No." )]
        public int BuildingNumber { get; set; }


        [Required ( ErrorMessage = "City is required" )]
        [StringLength ( 100 , MinimumLength = 3 , ErrorMessage = "City cannot exceed 100 characters" )]
        [RegularExpression ( @"^[a-zA-Z\s]+$" , ErrorMessage = "City can only contain letters and spaces" )]
        public string City { get; set; }


        [Required ( ErrorMessage = "Street is required" )]
        [StringLength ( 100 , ErrorMessage = "Street cannot exceed 100 characters" )]
        [RegularExpression ( @"^[a-zA-Z\s]+$" , ErrorMessage = "Street can only contain letters and spaces" )]
        public string Street { get; set; }

    }
}
