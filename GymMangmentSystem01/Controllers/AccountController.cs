using GymMangmentSystem01.Entities.Identity;
using GymMangmentSystem01.ViewModels.AccountViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace GymMangmentSystem01.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;

        public AccountController ( UserManager<ApplicationUser> userManager , SignInManager<ApplicationUser> signInManager )
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }
        [HttpGet, AllowAnonymous]
        public IActionResult Login ( )
        {
            return View ( );
        }

        [HttpPost, AllowAnonymous, ValidateAntiForgeryToken]
        public async Task<IActionResult> Login ( LoginViewModel model )
        {
            if ( !ModelState.IsValid ) return View ( model );

            var user  = await _userManager.FindByEmailAsync ( model.Email );
            if ( user is not null )
            {
                var result = await _signInManager.PasswordSignInAsync ( user , model.Password , model.RememberMe , lockoutOnFailure:true );
                if ( result.Succeeded )
                {
                    return RedirectToAction ( "Index" , "Home" );
                }
                if ( result.IsLockedOut )
                {
                    ModelState.AddModelError ( "" , "Your account is locked. Please try again later." );
                    return View ( model );
                }

            }
            ModelState.AddModelError ( "" , "Invalid login attempt." );
            return View ( model );
        }
    }
}
