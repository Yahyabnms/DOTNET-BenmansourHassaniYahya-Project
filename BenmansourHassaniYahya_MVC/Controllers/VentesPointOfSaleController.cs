using BenmansourHassaniYahya_MVC.Data;
using BenmansourHassaniYahya_MVC.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BenmansourHassaniYahya_MVC.Controllers;

public class VentesPointOfSaleController : Controller
{
    private readonly ApplicationDbContext _dbContext;
    private readonly ILogger<VentesPointOfSaleController> _logger;

    public VentesPointOfSaleController(ApplicationDbContext dbContext, ILogger<VentesPointOfSaleController> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    public async Task<IActionResult> NewSale()
    {
        ViewData["Title"] = "Nouvelle vente";
        var medicaments = await _dbContext.Medicaments
            .Where(m => m.Actif)
            .Include(m => m.Categorie)
            .OrderBy(m => m.Nom)
            .ToListAsync();

        return View(medicaments);
    }

    [HttpGet]
    public async Task<IActionResult> SearchMedicament(string query)
    {
        var medicaments = await _dbContext.Medicaments
            .Where(m => m.Actif && 
                   (m.Nom.Contains(query) || m.Reference.Contains(query)))
            .Include(m => m.Categorie)
            .Select(m => new
            {
                id = m.Id,
                nom = m.Nom,
                reference = m.Reference,
                prix = m.PrixVente,
                categorie = m.Categorie.Libelle,
                disponible = m.Lots.Sum(l => l.QuantiteDisponible)
            })
            .ToListAsync();

        return Json(medicaments);
    }

    [HttpPost]
    public async Task<IActionResult> ValidateSale([FromBody] POS_VenteRequest request)
    {
        try
        {
            if (request.Details == null || request.Details.Count == 0)
            {
                return BadRequest("Le panier est vide");
            }

            // Créer la vente
            var vente = new Vente
            {
                NumeroVente = GenerateVenteNumber(),
                DateVente = DateTime.Now,
                UtilisateurId = 1, // À adapter avec l'authentification
                Remise = request.Remise,
                SousTotal = request.SousTotal
            };

            var detailsVente = new List<DetailVente>();
            var mouvementsStock = new List<MouvementStock>();

            foreach (var detail in request.Details)
            {
                var lot = await _dbContext.Lots
                    .FirstOrDefaultAsync(l => l.Id == detail.LotId);

                if (lot == null || lot.QuantiteDisponible < detail.Quantite)
                {
                    return BadRequest($"Stock insuffisant pour le lot {detail.LotId}");
                }

                // Créer le détail de vente
                var detailVente = new DetailVente
                {
                    LotId = detail.LotId,
                    Quantite = detail.Quantite,
                    PrixUnitaire = detail.PrixUnitaire,
                    SousTotal = detail.SousTotal,
                    Vente = vente
                };
                detailsVente.Add(detailVente);

                // Réduire le stock
                lot.QuantiteDisponible -= detail.Quantite;

                // Enregistrer le mouvement de stock
                var mouvement = new MouvementStock
                {
                    LotId = lot.Id,
                    Type = "VENTE",
                    Quantite = detail.Quantite,
                    Date = DateTime.Now,
                    Motif = $"Vente {vente.NumeroVente}",
                    UtilisateurId = 1,
                    Vente = vente
                };
                mouvementsStock.Add(mouvement);
            }

            vente.Total = request.SousTotal - request.Remise;

            _dbContext.Ventes.Add(vente);
            _dbContext.DetailsVente.AddRange(detailsVente);
            _dbContext.MouvementsStock.AddRange(mouvementsStock);

            await _dbContext.SaveChangesAsync();

            return Ok(new { venteId = vente.Id, numeroVente = vente.NumeroVente });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors de la validation de la vente");
            return StatusCode(500, "Erreur lors de l'enregistrement de la vente");
        }
    }

    private string GenerateVenteNumber()
    {
        var today = DateTime.Now;
        var prefix = $"V{today:ddMMyy}";
        var lastVente = _dbContext.Ventes
            .Where(v => v.NumeroVente.StartsWith(prefix))
            .OrderByDescending(v => v.NumeroVente)
            .FirstOrDefault();

        int sequence = 1;
        if (lastVente != null)
        {
            var lastSequence = int.TryParse(lastVente.NumeroVente.Substring(prefix.Length), out int seq) ? seq : 0;
            sequence = lastSequence + 1;
        }

        return $"{prefix}{sequence:D4}";
    }
}

public class POS_VenteRequest
{
    public List<POS_DetailVente> Details { get; set; } = new();
    public decimal SousTotal { get; set; }
    public decimal Remise { get; set; }
}

public class POS_DetailVente
{
    public int LotId { get; set; }
    public int Quantite { get; set; }
    public decimal PrixUnitaire { get; set; }
    public decimal SousTotal { get; set; }
}
