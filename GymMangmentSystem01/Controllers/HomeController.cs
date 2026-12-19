using GymMangmentSystem01.Models;
using GymMangmentSystem01.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace GymMangmentSystem01.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IAnalyticsService _analyticsService;

        public HomeController ( ILogger<HomeController> logger , IAnalyticsService analyticsService )
        {
            _logger = logger;
            _analyticsService = analyticsService;
        }

        public async Task<IActionResult> Index ( CancellationToken ct )
        {
            var VM = await _analyticsService.GetAnalyticsDataAsync(ct);
            return View ( VM );
        }

        public IActionResult Privacy ( )
        {
            return View ( );
        }

        [ResponseCache ( Duration = 0 , Location = ResponseCacheLocation.None , NoStore = true )]
        public IActionResult Error ( )
        {
            return View ( new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier } );
        }
    }
}
