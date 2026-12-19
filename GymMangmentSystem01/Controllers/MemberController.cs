using GymMangmentSystem01.Services.Interfaces;
using GymMangmentSystem01.ViewModels.Members;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GymMangmentSystem01.Controllers
{
    [Authorize]
    public class MemberController : Controller
    {
        private readonly IMemberService _memberService;

        public MemberController ( IMemberService memberService )
        {
            _memberService = memberService;
        }

        public async Task<IActionResult> Index ( CancellationToken cn = default )
        {
            var members =await _memberService.GetAllMembersAsync ( cn );
            return View ( members );
        }

        public async Task<IActionResult> Details ( int id , CancellationToken cn = default )
        {
            var memberDetails =await _memberService.GetMemberDetailsAsync ( id , cn );
            if ( memberDetails == null )
            {
                TempData["ErrorMessage"] = $"Member with ID {id} not found.";
                return RedirectToAction ( nameof ( Index ) );
            }
            return View ( memberDetails );
        }

        [HttpGet]
        public async Task<IActionResult> Create ( )
        {
            return View ( );
        }

        [HttpPost]
        public async Task<IActionResult> Create ( CreateMemberViewModel model )
        {
            if ( !ModelState.IsValid ) return View ( model );

            var result =await _memberService.CreateMemberAsync ( model );
            if ( !result )
            {
                ModelState.AddModelError ( string.Empty , "A member with the same email or phone number already exists or is not old enough." );
                return View ( model );
            }

            TempData["SuccessMessage"] = "Member created successfully.";
            return RedirectToAction ( nameof ( Index ) );
        }

        [HttpGet]
        public async Task<IActionResult> Edit ( int id , CancellationToken cn = default )
        {
            var member =await _memberService.GetMemberToUpdateAsync ( id , cn );
            if ( member == null )
            {
                TempData["ErrorMessage"] = $"Member with ID {id} not found.";
                return RedirectToAction ( nameof ( Index ) );
            }

            return View ( member );
        }

        [HttpPost]
        [IgnoreAntiforgeryToken]
        public async Task<IActionResult> Edit ( int id , UpdateMemberViewModel model , CancellationToken ct )
        {
            if ( !ModelState.IsValid ) return View ( model );
            var result=await _memberService.UpdateMemberDetailsAsync(id,model,ct);
            if ( !result )
            {
                ModelState.AddModelError ( string.Empty , "no changes were saved." );
                return View ( model );
            }
            TempData["SuccessMessage"] = "Member updated successfully.";
            return RedirectToAction ( nameof ( Index ) );
        }
        [HttpGet]
        public async Task<IActionResult> Delete ( int id , CancellationToken cn = default )
        {
            var member = await _memberService.GetMemberDetailsAsync ( id , cn );
            if ( member is null )
            {
                TempData["ErrorMessage"] = $"Member with ID {id} not found.";
                return RedirectToAction ( nameof ( Index ) );
            }
            return View ( member );
        }

        [HttpPost]
        [ActionName ( "Delete" )]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed ( int id , CancellationToken ct )
        {
            var result = await _memberService.RemoveMemberAsync ( id , ct );
            if ( !result )
            {
                TempData["ErrorMessage"] = $"Member with ID {id} could not be deleted. It may have an active membership.";
                return RedirectToAction ( nameof ( Index ) );
            }
            TempData["SuccessMessage"] = "Member deleted successfully.";
            return RedirectToAction ( nameof ( Index ) );
        }
    }
}
