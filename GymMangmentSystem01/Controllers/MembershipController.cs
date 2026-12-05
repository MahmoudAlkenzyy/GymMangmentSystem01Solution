using GymMangmentSystem01.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GymMangmentSystem01.Controllers
{
    public class MembershipController : Controller
    {
        private readonly IMemberShipService _memberShipService;

        public MembershipController ( IMemberShipService memberShipService )
        {
            _memberShipService = memberShipService;
        }
        public IActionResult Index ( )
        {
            return View ( );
        }
    }
}
