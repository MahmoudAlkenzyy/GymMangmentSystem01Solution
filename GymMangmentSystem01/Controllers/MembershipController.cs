using GymMangmentSystem01.Services.Interfaces;
using GymMangmentSystem01.ViewModels.Memberships;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymMangmentSystem01.Controllers
{
    [Authorize]

    public class MembershipController : Controller
    {
        private readonly IMemberShipService _memberShipService;

        public MembershipController ( IMemberShipService memberShipService )
        {
            _memberShipService = memberShipService;
        }
        public async Task<IActionResult> Index ( CancellationToken ct = default )
        {
            var members = await _memberShipService.GetAllMembershipsAsync (ct );
            return View ( members );
        }

        [HttpGet]
        public async Task<IActionResult> Create ( int? memberId , CancellationToken ct = default )
        {
            await PopulateDropDownsAsync ( ct );
            return View ( new CreateMembershipViewModel ( ) { MemberId = memberId ?? 0 , StartDate = DateTime.Now } );
        }

        private async Task PopulateDropDownsAsync ( CancellationToken ct = default )
        {
            ViewBag.Members = new SelectList ( await _memberShipService.GetMembersForDropDownAsync ( ct ) , "Id" , "Name" );
            ViewBag.Plans = new SelectList ( await _memberShipService.GetPlansForDropDownAsync ( ct ) , "Id" , "Name" );
        }

        public async Task<IActionResult> Create ( CreateMembershipViewModel model , CancellationToken ct = default )
        {
            if ( !ModelState.IsValid )
            {
                await PopulateDropDownsAsync ( ct );
                return View ( model );
            }
            var result = await _memberShipService.CreateMembershipsAsync ( model , ct );
            if ( result )
            {
                TempData["SuccessMessage"] = "Membership created successfully.";
                return RedirectToAction ( nameof ( Index ) );
            }
            else
            {
                ModelState.AddModelError ( string.Empty , "Failed to create membership. Please check the details and try again." );
                await PopulateDropDownsAsync ( ct );
                return View ( model );
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel ( int id , CancellationToken ct = default )
        {
            var result = await _memberShipService.CancleMembershipAsync ( id , ct );
            if ( result )
            {
                TempData["SuccessMessage"] = "Membership canceled successfully.";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to cancel membership. Please try again.";
            }
            return RedirectToAction ( nameof ( Index ) );
        }
    }
}
