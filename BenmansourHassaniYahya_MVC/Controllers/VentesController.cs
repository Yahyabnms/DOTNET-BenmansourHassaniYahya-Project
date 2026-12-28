using System.Security.Claims;
using BenmansourHassaniYahya_MVC.Data;
using BenmansourHassaniYahya_MVC.Entities;
using BenmansourHassaniYahya_MVC.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BenmansourHassaniYahya_MVC.Controllers;

[Authorize]
public class VentesController(ApplicationDbContext context) : Controller
{
    [Authorize(Policy = AppPolicies.PerformSales)]
    public async Task<IActionResult> Index()
    {
        var ventes = await context.Ventes.AsNoTracking()
            .Include(v => v.Utilisateur).Include(v => v.DetailsVente)
            .OrderByDescending(v => v.DateVente).Take(100).ToListAsync();
        return View(ventes);
    }

    [Authorize(Policy = AppPolicies.PerformSales)]
    public async Task<IActionResult> Pos()
    {
        var paymentModes = await context.ParametresSysteme.AsNoTracking()
            .Where(setting => setting.Cle == "Sales.PaymentModes")
            .Select(setting => setting.Valeur).SingleOrDefaultAsync();
        ViewBag.PaymentModes = string.IsNullOrWhiteSpace(paymentModes)
            ? new[] { "Espèces", "Carte bancaire", "Chèque", "Assurance" }
            : paymentModes.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        return View();
    }

    [HttpGet]
    [Authorize(Policy = AppPolicies.PerformSales)]
    public async Task<IActionResult> Search(string term)
    {
        if (string.IsNullOrWhiteSpace(term)) return Json(Array.Empty<object>());
        var value = term.Trim();
        var items = await context.Medicaments.AsNoTracking().Where(m => m.Actif &&
            (m.Nom.Contains(value) || m.Reference.Contains(value))).Where(m => m.Lots.Sum(l => l.QuantiteDisponible) > 0)
            .OrderBy(m => m.Nom).Take(15)
            .Select(m => new { m.Id, m.Nom, CodeBarres = m.Reference, m.PrixVente,
                Stock = m.Lots.Sum(l => l.QuantiteDisponible) }).ToListAsync();
        return Json(items);
    }

    [HttpPost, ValidateAntiForgeryToken]
    [Authorize(Policy = AppPolicies.PerformSales)]
    public async Task<IActionResult> Checkout(List<int> medicamentId, List<int> quantite, decimal remise, string modePaiement)
    {
        if (medicamentId.Count != quantite.Count || medicamentId.Count == 0)
            return RedirectToAction(nameof(Pos));

        if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var utilisateurId))
            return Challenge();

        var configuredModes = await context.ParametresSysteme.AsNoTracking()
            .Where(setting => setting.Cle == "Sales.PaymentModes")
            .Select(setting => setting.Valeur).SingleOrDefaultAsync();
        var allowedModes = string.IsNullOrWhiteSpace(configuredModes)
            ? new[] { "Espèces", "Carte bancaire", "Chèque", "Assurance" }
            : configuredModes.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        if (!allowedModes.Contains(modePaiement, StringComparer.Ordinal) || remise < 0)
        {
            TempData["ErrorMessage"] = "Mode de paiement invalide ou remise incorrecte.";
            return RedirectToAction(nameof(Pos));
        }

        await using var transaction = await context.Database.BeginTransactionAsync();
        var vente = new Vente
        {
            NumeroVente = await GenerateNumeroAsync(), DateVente = DateTime.UtcNow,
            Remise = remise, ModePaiement = modePaiement, UtilisateurId = utilisateurId
        };
        decimal sousTotal = 0;

        for (var i = 0; i < medicamentId.Count; i++)
        {
            var quantity = quantite[i];
            if (quantity <= 0) continue;
            var medicament = await context.Medicaments.Include(m => m.Lots)
                .SingleOrDefaultAsync(m => m.Id == medicamentId[i] && m.Actif);
            if (medicament is null) continue;

            var remaining = quantity;
            foreach (var lot in medicament.Lots.Where(l => l.QuantiteDisponible > 0)
                .OrderBy(l => l.DatePeremption).ThenBy(l => l.Id))
            {
                if (remaining == 0) break;
                var taken = Math.Min(remaining, lot.QuantiteDisponible);
                var detail = new DetailVente { Lot = lot, Quantite = taken,
                    PrixUnitaire = medicament.PrixVente, SousTotal = taken * medicament.PrixVente };
                vente.DetailsVente.Add(detail); lot.QuantiteDisponible -= taken; remaining -= taken; sousTotal += detail.SousTotal;
                context.MouvementsStock.Add(new MouvementStock
                {
                    Lot = lot, Type = "VENTE", Quantite = -taken, Date = DateTime.UtcNow,
                    Motif = "Vente " + vente.NumeroVente, UtilisateurId = utilisateurId, Vente = vente
                });
            }
            if (remaining > 0)
            {
                await transaction.RollbackAsync();
                TempData["ErrorMessage"] = "Stock insuffisant pour " + medicament.Nom + ".";
                return RedirectToAction(nameof(Pos));
            }
        }

        vente.SousTotal = sousTotal;
        vente.Total = Math.Max(0, sousTotal - remise);
        context.Ventes.Add(vente);
        await context.SaveChangesAsync();
        await transaction.CommitAsync();
        TempData["SuccessMessage"] = "Vente " + vente.NumeroVente + " validée.";
        return RedirectToAction(nameof(Facture), new { id = vente.Id });
    }

    [Authorize(Policy = AppPolicies.PerformSales)]
    public async Task<IActionResult> Details(int id)
    {
        var vente = await context.Ventes.AsNoTracking().Include(v => v.Utilisateur)
            .Include(v => v.DetailsVente).ThenInclude(d => d.Lot).ThenInclude(l => l.Medicament)
            .SingleOrDefaultAsync(v => v.Id == id);
        return vente is null ? NotFound() : View(vente);
    }

    [Authorize(Policy = AppPolicies.PerformSales)]
    public async Task<IActionResult> Facture(int id)
    {
        var vente = await context.Ventes.AsNoTracking().Include(v => v.Utilisateur)
            .Include(v => v.DetailsVente).ThenInclude(d => d.Lot).ThenInclude(l => l.Medicament)
            .SingleOrDefaultAsync(v => v.Id == id);
        return vente is null ? NotFound() : View(vente);
    }

    private async Task<string> GenerateNumeroAsync()
    {
        var configured = await context.ParametresSysteme.AsNoTracking()
            .Where(setting => setting.Cle == "Sales.InvoicePrefix" || setting.Cle == "Sales.InvoiceNumberLength")
            .ToDictionaryAsync(setting => setting.Cle, setting => setting.Valeur);
        var prefix = configured.TryGetValue("Sales.InvoicePrefix", out var value) && !string.IsNullOrWhiteSpace(value) ? value : "V";
        var digits = configured.TryGetValue("Sales.InvoiceNumberLength", out var lengthText) && int.TryParse(lengthText, out var parsedLength) && parsedLength is >= 1 and <= 10 ? parsedLength : 4;
        var date = DateTime.UtcNow.ToString("yyyyMMdd");
        var count = await context.Ventes.CountAsync(v => v.DateVente.Date == DateTime.UtcNow.Date) + 1;
        return $"{prefix}-{date}-{count.ToString("D" + digits)}";
    }
}
