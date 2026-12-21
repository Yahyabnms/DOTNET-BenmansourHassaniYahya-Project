using BenmansourHassaniYahya_MVC.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BenmansourHassaniYahya_MVC.Controllers;

public class StockDashboardController : Controller
{
    private readonly ApplicationDbContext _dbContext;

    public StockDashboardController(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IActionResult> Index()
    {
        ViewData["Title"] = "Suivi des stocks";

        var stockData = await _dbContext.Medicaments
            .Where(m => m.Actif)
            .Include(m => m.Lots)
            .Include(m => m.Categorie)
            .Select(m => new StockViewModel
            {
                Id = m.Id,
                Nom = m.Nom,
                Reference = m.Reference,
                Categorie = m.Categorie.Libelle,
                SeuilAlerte = m.SeuilAlerte,
                QuantiteDisponible = m.Lots.Sum(l => l.QuantiteDisponible),
                QuantiteTotale = m.Lots.Sum(l => l.QuantiteInitiale),
                Statut = GetStockStatus(m.Lots.Sum(l => l.QuantiteDisponible), m.SeuilAlerte),
                PrixVente = m.PrixVente
            })
            .OrderBy(m => m.QuantiteDisponible)
            .ToListAsync();

        return View(stockData);
    }

    public async Task<IActionResult> Ruptures()
    {
        ViewData["Title"] = "Produits en rupture";

        var ruptures = await _dbContext.Medicaments
            .Where(m => m.Actif && m.Lots.Sum(l => l.QuantiteDisponible) == 0)
            .Include(m => m.Lots)
            .Include(m => m.Categorie)
            .Select(m => new StockViewModel
            {
                Id = m.Id,
                Nom = m.Nom,
                Reference = m.Reference,
                Categorie = m.Categorie.Libelle,
                SeuilAlerte = m.SeuilAlerte,
                QuantiteDisponible = 0,
                Statut = "RUPTURE"
            })
            .ToListAsync();

        return View("Index", ruptures);
    }

    public async Task<IActionResult> Alertes()
    {
        ViewData["Title"] = "Alertes de stock";

        var alertes = await _dbContext.Medicaments
            .Where(m => m.Actif)
            .Include(m => m.Lots)
            .Include(m => m.Categorie)
            .Select(m => new StockViewModel
            {
                Id = m.Id,
                Nom = m.Nom,
                Reference = m.Reference,
                Categorie = m.Categorie.Libelle,
                SeuilAlerte = m.SeuilAlerte,
                QuantiteDisponible = m.Lots.Sum(l => l.QuantiteDisponible),
                Statut = GetStockStatus(m.Lots.Sum(l => l.QuantiteDisponible), m.SeuilAlerte)
            })
            .Where(m => m.Statut == "ALERTE" || m.Statut == "CRITIQUE" || m.Statut == "RUPTURE")
            .ToListAsync();

        return View("Index", alertes);
    }

    private string GetStockStatus(int quantite, int seuil)
    {
        return quantite switch
        {
            0 => "RUPTURE",
            <= 0 => "RUPTURE",
            _ when quantite <= seuil / 2 => "CRITIQUE",
            _ when quantite <= seuil => "ALERTE",
            _ => "BON"
        };
    }
}

public class StockViewModel
{
    public int Id { get; set; }
    public string Nom { get; set; }
    public string Reference { get; set; }
    public string Categorie { get; set; }
    public int SeuilAlerte { get; set; }
    public int QuantiteDisponible { get; set; }
    public int QuantiteTotale { get; set; }
    public string Statut { get; set; }
    public decimal PrixVente { get; set; }
}
