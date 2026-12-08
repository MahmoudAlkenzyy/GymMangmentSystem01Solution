using System.ComponentModel.DataAnnotations;

namespace GymMangmentSystem01.ViewModels.Memberships
{
    public class CreateMembershipViewModel
    {
        [Range ( 1 , int.MaxValue , ErrorMessage = "Please select a valid plan." )]

        [Display ( Name = "Plan" )]
        public int PlanId { get; set; }
        [Range ( 1 , int.MaxValue , ErrorMessage = "Please select a valid member." )]

        [Display ( Name = "Member" )]
        public int MemberId { get; set; }

        [DataType ( DataType.Date )]
        [Display ( Name = "Start Date" )]
        public DateTime? StartDate { get; set; }
    }
}
