namespace GymMangmentSystem01.ViewModels.Members
{
    public class MemberDetailsViewModel : MemberViewModel
    {
        public DateOnly DateOfBirth { get; set; }
        public string Address { get; set; } = null!;
        public string? PlanName { get; set; } = null!;
        public string? MembershipStatus { get; set; } = null!;
        public string? MembershipStartDate { get; set; }
        public string? MembershipEndDate { get; set; }
    }
}
