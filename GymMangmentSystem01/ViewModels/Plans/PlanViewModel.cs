using System.ComponentModel.DataAnnotations;

namespace GymMangmentSystem01.ViewModels.Plans
{
    public class PlanViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; }

        [Range ( 1 , 365 , ErrorMessage = "Out Of Duration Range" )]
        public int DurationDays { get; set; }
        public decimal Price { get; set; }
        public string Description { get; set; } = default!;
        public bool IsActive { get; set; }
    }
}
