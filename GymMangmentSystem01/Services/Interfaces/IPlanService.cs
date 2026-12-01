using GymMangmentSystem01.ViewModels.Plans;

namespace GymMangmentSystem01.Services.Interfaces
{
    public interface IPlanService
    {
        Task<IEnumerable<PlanViewModel>> GetAllPlansAsync ( CancellationToken ct = default );
        Task<UpdatePlanViewModel?> GetPlanViewModelAsync ( int PlanId , CancellationToken ct = default );
        Task<bool> UpdatePlanAsync ( int id , UpdatePlanViewModel viewModel , CancellationToken ct = default );
        Task<bool> ToggleStatusAsync ( int id , CancellationToken ct = default );
    }
}
