using BenmansourHassaniYahya_MVC.Data;
using BenmansourHassaniYahya_MVC.Security;
using BenmansourHassaniYahya_MVC.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BenmansourHassaniYahya_MVC.Controllers;

[Authorize(Roles = AppRoles.Admin + "," + AppRoles.Pharmacien + "," + AppRoles.Employe)]
public class DashboardController(ApplicationDbContext context) : Controller
{
    public async Task<IActionResult> Index()
    {
        var today = DateTime.Today;
        var tomorrow = today.AddDays(1);
        var stockSettings = await context.ParametresSysteme.AsNoTracking()
            .Where(setting => setting.Cle == "Stock.EnableOutOfStockAlerts" || setting.Cle == "Stock.ExpiryAlertDays")
            .ToDictionaryAsync(setting => setting.Cle, setting => setting.Valeur);
        var showOutOfStockAlerts = !stockSettings.TryGetValue("Stock.EnableOutOfStockAlerts", out var alertText) || !bool.TryParse(alertText, out var enabled) || enabled;
        var expiryAlertDays = stockSettings.TryGetValue("Stock.ExpiryAlertDays", out var daysText) && int.TryParse(daysText, out var days) ? days : 30;
        var expirationLimit = today.AddDays(expiryAlertDays);
        var canViewReports = User.IsInRole(AppRoles.Admin) || User.IsInRole(AppRoles.Pharmacien);

        var medicaments = await context.Medicaments
            .AsNoTracking()
            .Include(m => m.Lots)
            .ToListAsync();

        var ventesDuJour = 0;
        var chiffreAffaires = 0m;
        IReadOnlyList<RecentSaleViewModel> ventesRecentes = Array.Empty<RecentSaleViewModel>();
        IReadOnlyList<SalesChartPointViewModel> ventesGraphique = Array.Empty<SalesChartPointViewModel>();
        var totalCategories = 0;
        var totalFournisseurs = 0;

        if (canViewReports)
        {
            var ventesAujourdhui = await context.Ventes
                .AsNoTracking()
                .Where(v => v.DateVente >= today && v.DateVente < tomorrow)
                .Select(v => v.Total)
                .ToListAsync();
            ventesDuJour = ventesAujourdhui.Count;
            chiffreAffaires = ventesAujourdhui.Sum();

            ventesRecentes = await context.Ventes
                .AsNoTracking()
                .OrderByDescending(v => v.DateVente)
                .Take(5)
                .Select(v => new RecentSaleViewModel
                {
                    Id = v.Id,
                    NumeroVente = v.NumeroVente,
                    DateVente = v.DateVente,
                    Total = v.Total
                })
                .ToListAsync();

            var firstDay = today.AddDays(-6);
            var ventesWeek = await context.Ventes
                .AsNoTracking()
                .Where(v => v.DateVente >= firstDay && v.DateVente < tomorrow)
                .GroupBy(v => v.DateVente.Date)
                .Select(g => new { Date = g.Key, Total = g.Sum(v => v.Total) })
                .ToListAsync();

            ventesGraphique = Enumerable.Range(0, 7)
                .Select(offset =>
                {
                    var date = firstDay.AddDays(offset);
                    var total = ventesWeek.FirstOrDefault(v => v.Date == date)?.Total ?? 0m;
                    return new SalesChartPointViewModel
                    {
                        Date = date.ToString("dd/MM"),
                        Total = total
                    };
                })
                .ToList();

            totalCategories = await context.Categories.CountAsync();
            totalFournisseurs = await context.Fournisseurs.CountAsync();
        }

        var model = new DashboardViewModel
        {
            CanViewReports = canViewReports,
            TotalMedicaments = medicaments.Count,
            TotalCategories = totalCategories,
            TotalFournisseurs = totalFournisseurs,
            VentesDuJour = ventesDuJour,
            ChiffreAffaires = chiffreAffaires,
            MedicamentsEnRupture = showOutOfStockAlerts ? medicaments.Count(m => m.Lots.Sum(l => l.QuantiteDisponible) == 0) : 0,
            MedicamentsExpirationProche = medicaments.Count(m => m.Lots.Any(l =>
                l.QuantiteDisponible > 0 && l.DatePeremption >= today && l.DatePeremption <= expirationLimit)),
            ExpiryAlertDays = expiryAlertDays,
            ShowOutOfStockAlerts = showOutOfStockAlerts,
            DernieresVentes = ventesRecentes,
            VentesGraphique = ventesGraphique
        };

        return View(model);
    }
}
