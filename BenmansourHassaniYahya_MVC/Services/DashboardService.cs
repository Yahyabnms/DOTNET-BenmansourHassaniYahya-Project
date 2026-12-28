using BenmansourHassaniYahya_MVC.Data;
using BenmansourHassaniYahya_MVC.Entities;
using Microsoft.EntityFrameworkCore;

namespace BenmansourHassaniYahya_MVC.Services;

public interface IDashboardService
{
    Task<DashboardStatistics> GetStatisticsAsync();
}

public class DashboardStatistics
{
    public int TotalMedicaments { get; set; }
    public decimal VentesAujourdhui { get; set; }
    public int ProduitsEnRupture { get; set; }
    public int ProduitsBientotExpires { get; set; }
    public List<VenteData> VentesRecentes { get; set; } = new();
    public List<AlerteStock> AlertesStock { get; set; } = new();
    public List<ProduitExpiration> ProduitsExpires { get; set; } = new();
}

public class VenteData
{
    public string NumeroVente { get; set; }
    public DateTime DateVente { get; set; }
    public decimal Total { get; set; }
    public string Utilisateur { get; set; }
}

public class AlerteStock
{
    public int MedicamentId { get; set; }
    public string NomMedicament { get; set; }
    public int QuantiteDisponible { get; set; }
    public int SeuilAlerte { get; set; }
    public string Urgence { get; set; }
}

public class ProduitExpiration
{
    public int LotId { get; set; }
    public string NomMedicament { get; set; }
    public DateTime DatePeremption { get; set; }
    public int JoursAvantExpiration { get; set; }
    public string NumeroLot { get; set; }
}

public class DashboardService : IDashboardService
{
    private readonly ApplicationDbContext _dbContext;

    public DashboardService(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<DashboardStatistics> GetStatisticsAsync()
    {
        var statistiques = new DashboardStatistics();

        // Nombre total de médicaments
        statistiques.TotalMedicaments = await _dbContext.Medicaments
            .CountAsync(m => m.Actif);

        // Ventes du jour
        var dateAujourdhui = DateTime.Now.Date;
        statistiques.VentesAujourdhui = await _dbContext.Ventes
            .Where(v => v.DateVente.Date == dateAujourdhui)
            .SumAsync(v => v.Total);

        // Produits en rupture de stock
        var ruptures = await _dbContext.Lots
            .Where(l => l.QuantiteDisponible == 0 && l.Medicament.Actif)
            .GroupBy(l => l.MedicamentId)
            .CountAsync();
        statistiques.ProduitsEnRupture = ruptures;

        // Produits bientôt expirés (dans les 30 jours)
        var dateExpiration = DateTime.Now.AddDays(30).Date;
        var produitsExpires = await _dbContext.Lots
            .Where(l => l.DatePeremption.Date <= dateExpiration && 
                       l.DatePeremption.Date >= DateTime.Now.Date &&
                       l.QuantiteDisponible > 0)
            .Include(l => l.Medicament)
            .OrderBy(l => l.DatePeremption)
            .ToListAsync();

        statistiques.ProduitsBientotExpires = produitsExpires.Count;

        // Ventes récentes
        statistiques.VentesRecentes = await _dbContext.Ventes
            .OrderByDescending(v => v.DateVente)
            .Take(10)
            .Include(v => v.Utilisateur)
            .Select(v => new VenteData
            {
                NumeroVente = v.NumeroVente,
                DateVente = v.DateVente,
                Total = v.Total,
                Utilisateur = $"{v.Utilisateur.Prenom} {v.Utilisateur.Nom}"
            })
            .ToListAsync();

        // Alertes de stock
        var lotsParMedicament = await _dbContext.Lots
            .Where(l => l.Medicament.Actif)
            .GroupBy(l => l.MedicamentId)
            .Select(g => new
            {
                MedicamentId = g.Key,
                Medicament = g.First().Medicament,
                QuantiteDisponible = g.Sum(l => l.QuantiteDisponible)
            })
            .ToListAsync();

        statistiques.AlertesStock = lotsParMedicament
            .Where(m => m.QuantiteDisponible <= m.Medicament.SeuilAlerte)
            .Select(m => new AlerteStock
            {
                MedicamentId = m.MedicamentId,
                NomMedicament = m.Medicament.Nom,
                QuantiteDisponible = m.QuantiteDisponible,
                SeuilAlerte = m.Medicament.SeuilAlerte,
                Urgence = m.QuantiteDisponible == 0 ? "CRITIQUE" : 
                         m.QuantiteDisponible <= m.Medicament.SeuilAlerte / 2 ? "URGENT" : "ALERTE"
            })
            .OrderBy(a => a.QuantiteDisponible)
            .ToList();

        // Produits bientôt expirés (détails)
        statistiques.ProduitsExpires = produitsExpires
            .Select(l => new ProduitExpiration
            {
                LotId = l.Id,
                NomMedicament = l.Medicament.Nom,
                DatePeremption = l.DatePeremption,
                JoursAvantExpiration = (int)(l.DatePeremption.Date - DateTime.Now.Date).TotalDays,
                NumeroLot = l.NumeroLot
            })
            .ToList();

        return statistiques;
    }
}
