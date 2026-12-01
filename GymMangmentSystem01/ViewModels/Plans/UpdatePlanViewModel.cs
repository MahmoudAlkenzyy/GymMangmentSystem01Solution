using System.ComponentModel.DataAnnotations;

namespace GymMangmentSystem01.ViewModels.Plans
{
    public class UpdatePlanViewModel
    {
        [Display ( Name = "plan" )]
        public string PlanName { get; set; } = default!;
        [Required ( ErrorMessage = "Description is required" )]
        [StringLength ( 200 , ErrorMessage = "Description is too long" )]
        public string Description { get; set; } = default!;

        [Required ( ErrorMessage = "Duration is required" )]
        [Range ( 1 , 365 , ErrorMessage = "Duration is out of range" )]
        [Display ( Name = "Duration (days)" )]
        public int DurationDays { get; set; }

        [Required ( ErrorMessage = "Price is required" )]
        [Range ( 0.01 , 10000 , ErrorMessage = "Price is out of range " )]
        [Display ( Name = "Price (EGP)" )]
        public decimal Price { get; set; }

    }
}

