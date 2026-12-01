using GymMangmentSystem01.Entities;
using GymMangmentSystem01.Repositories.Classes;
using GymMangmentSystem01.Repositories.Interfaces;
using GymMangmentSystem01.Services.Interfaces;
using GymMangmentSystem01.ViewModels.Plans;
using Microsoft.AspNetCore.Components.Forms;

namespace GymMangmentSystem01.Services.Classes
{
    public class PlanService : IPlanService
    {
        private readonly IPlanRepository _PlanRepository;
        private readonly IMembershipRepository _MembershipRepository;
        public PlanService ( IPlanRepository planRepository , IMembershipRepository membershipRepository )
        {
            _PlanRepository = planRepository;
            _MembershipRepository = membershipRepository;
        }

        public async Task<IEnumerable<PlanViewModel>> GetAllPlansAsync ( CancellationToken ct = default )
        {
            var Plans = await _PlanRepository.GetAllAsync();
            return Plans.Select ( p => new ViewModels.Plans.PlanViewModel
            {
                Id = p.Id ,
                Name = p.Name ,
                DurationDays = p.DurationDays ,
                Price = p.Price ,
                Description = p.Description ,
                IsActive = p.IsActive
            } ).OrderBy ( p => p.DurationDays );
        }

        public async Task<UpdatePlanViewModel?> GetPlanViewModelAsync ( int PlanId , CancellationToken ct = default )
        {
            var plan = await _PlanRepository.GetPlanByIdAsync ( PlanId , ct );
            if ( plan is null || !plan.IsActive ) return null;
            if ( await _MembershipRepository.AnyAsync ( m => m.PlanId == PlanId && m.EndDate > DateTime.Now , ct ) ) return null;

            return new UpdatePlanViewModel ( )
            {
                PlanName = plan.Name ,
                DurationDays = plan.DurationDays ,
                Price = plan.Price ,
                Description = plan.Description
            };

        }

        public async Task<bool> UpdatePlanAsync ( int id , UpdatePlanViewModel model , CancellationToken ct = default )
        {
            var plan = await _PlanRepository.GetPlanByIdAsync ( id , ct );
            if ( plan is null || !plan.IsActive ) return false;
            if ( await _MembershipRepository.AnyAsync ( m => m.PlanId == id && m.EndDate > DateTime.Now , ct ) ) return false;
            plan.DurationDays = model.DurationDays;
            plan.Price = model.Price;
            plan.Description = model.Description;
            plan.UpdatedAt = DateTime.Now;
            return await _PlanRepository.UpdateAsync ( ct ) > 0;

        }
        public async Task<bool> ToggleStatusAsync ( int id , CancellationToken ct = default )
        {
            var plan = await _PlanRepository.GetPlanByIdAsync ( id , ct );
            if ( plan is null || await _MembershipRepository.AnyAsync ( m => m.PlanId == id && m.EndDate > DateTime.Now , ct ) ) return false;
            plan.IsActive = !plan.IsActive;
            plan.UpdatedAt = DateTime.Now;
            return await _PlanRepository.UpdateAsync ( ) > 0;
        }

    }
}
