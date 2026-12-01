using GymMangmentSystem01.Services.Classes;
using Microsoft.AspNetCore.Mvc;

namespace GymMangmentSystem01.Controllers
{
    public class MemberController : Controller
    {
        private readonly MemberService _memberService;

        public MemberController ( MemberService memberService )
        {
            _memberService = memberService;
        }
    }
}
