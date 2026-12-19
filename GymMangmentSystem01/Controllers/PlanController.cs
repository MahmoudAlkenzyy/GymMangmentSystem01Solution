using GymMangmentSystem01.Contexts;
using GymMangmentSystem01.Entities;
using GymMangmentSystem01.Repositories.Classes;
using GymMangmentSystem01.Repositories.Interfaces;
using GymMangmentSystem01.Services.Interfaces;
using GymMangmentSystem01.ViewModels.Plans;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;


namespace GymMangmentSystem01.Controllers
{
    [Authorize]
    public class PlanController : Controller
    {
        private IPlanService _PlanService;
        private IMembershipRepository _MembershipRepository;

        public PlanController ( IPlanService planService )
        {
            _PlanService = planService;
        }
        public async Task<IActionResult> Index ( )
        {
            var PlansViewModels = await _PlanService.GetAllPlansAsync();
            return View ( PlansViewModels );
        }

        [HttpGet]
        public async Task<IActionResult> Edit ( int id , CancellationToken ct )
        {
            var plan = await _PlanService.GetPlanViewModelAsync ( id  );
            if ( plan is null )
            {
                TempData["ErrorMessage"] = "Plan can't be edited.";
                return RedirectToAction ( "Index" );
            }

            return View ( plan );
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit ( [FromRoute] int id , UpdatePlanViewModel updatedPlan , CancellationToken ct )
        {

            var result = await _PlanService.UpdatePlanAsync ( id , updatedPlan , ct );
            if ( !result )
            {
                TempData["ErrorMessage"] = "Error occurred while updating the plan.";
                return RedirectToAction ( nameof ( Index ) );
            }
            else
            {
                TempData["SuccessMessage"] = "Plan updated successfully.";
            }

            return RedirectToAction ( nameof ( Index ) );
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleStatus ( int id , CancellationToken ct )
        {
            var result = await _PlanService.ToggleStatusAsync ( id , ct );
            if ( result )
            {
                TempData["SuccessMessage"] = "Plan status updated successfully.";
            }
            else
            {
                TempData["ErrorMessage"] = "Error occurred while updating the plan status.";
            }
            return RedirectToAction ( nameof ( Index ) );
        }
    }
}
