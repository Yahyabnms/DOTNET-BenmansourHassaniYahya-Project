using BenmansourHassaniYahya_MVC.Services;
using Microsoft.AspNetCore.Mvc;

namespace BenmansourHassaniYahya_MVC.Controllers;

public class HomeController : Controller
{
    private readonly IDashboardService _dashboardService;
    private readonly ILogger<HomeController> _logger;

    public HomeController(IDashboardService dashboardService, ILogger<HomeController> logger)
    {
        _dashboardService = dashboardService;
        _logger = logger;
    }

    public async Task<IActionResult> Dashboard()
    {
        try
        {
            var statistics = await _dashboardService.GetStatisticsAsync();
            ViewData["Title"] = "Tableau de bord";
            return View(statistics);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors de la récupération du tableau de bord");
            return View("Dashboard", new DashboardStatistics());
        }
    }

    public IActionResult Index()
    {
        return RedirectToAction(nameof(Dashboard));
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View();
    }
}
