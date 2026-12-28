using System.Security.Claims;
using BenmansourHassaniYahya_MVC.Data;
using BenmansourHassaniYahya_MVC.Entities;
using BenmansourHassaniYahya_MVC.Security;
using BenmansourHassaniYahya_MVC.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace BenmansourHassaniYahya_MVC.Controllers;

[Authorize]
public class StocksController(ApplicationDbContext context) : Controller
{
    [Authorize(Policy = AppPolicies.ViewStock)]
    public async Task<IActionResult> Index()
    {
        var now = DateTime.UtcNow;
        var settings = await context.ParametresSysteme.AsNoTracking()
            .Where(setting => setting.Cle == "Stock.MinimumThreshold" || setting.Cle == "Stock.EnableOutOfStockAlerts" || setting.Cle == "Stock.ExpiryAlertDays")
            .ToDictionaryAsync(setting => setting.Cle, setting => setting.Valeur);
        var minimumThreshold = settings.TryGetValue("Stock.MinimumThreshold", out var thresholdText) && int.TryParse(thresholdText, out var threshold) ? threshold : 10;
        var outOfStockAlerts = !settings.TryGetValue("Stock.EnableOutOfStockAlerts", out var alertText) || !bool.TryParse(alertText, out var enabled) || enabled;
        var expiryDays = settings.TryGetValue("Stock.ExpiryAlertDays", out var daysText) && int.TryParse(daysText, out var days) ? days : 30;
        var expiryDate = now.AddDays(expiryDays);
        ViewBag.TotalMedicaments = await context.Medicaments.CountAsync(m => m.Actif);
        ViewBag.Unites = await context.Lots.SumAsync(l => (int?)l.QuantiteDisponible) ?? 0;
        ViewBag.StockFaible = await context.Medicaments.CountAsync(m => m.Actif && m.Lots.Sum(l => l.QuantiteDisponible) > 0 && m.Lots.Sum(l => l.QuantiteDisponible) <= (m.SeuilAlerte == 0 ? minimumThreshold : m.SeuilAlerte));
        ViewBag.Ruptures = outOfStockAlerts ? await context.Medicaments.CountAsync(m => m.Actif && m.Lots.Sum(l => l.QuantiteDisponible) == 0) : 0;
        ViewBag.ShowOutOfStockAlerts = outOfStockAlerts;
        ViewBag.ExpiryDays = expiryDays;
        ViewBag.Expirations = await context.Lots.CountAsync(l => l.QuantiteDisponible > 0 && l.DatePeremption >= now && l.DatePeremption <= expiryDate);

        ViewBag.LotsProches = await context.Lots.AsNoTracking().Include(l => l.Medicament)
            .Where(l => l.QuantiteDisponible > 0 && l.DatePeremption <= expiryDate)
            .OrderBy(l => l.DatePeremption).Take(20).ToListAsync();
        ViewBag.Mouvements = await context.MouvementsStock.AsNoTracking().Include(m => m.Lot).ThenInclude(l => l.Medicament)
            .Include(m => m.Utilisateur).OrderByDescending(m => m.Date).Take(30).ToListAsync();
        return View();
    }

    [Authorize(Policy = AppPolicies.ManageStock)]
    public async Task<IActionResult> Entree()
    {
        await LoadSelectionsAsync();
        return View(new EntreeStockViewModel());
    }

    [HttpPost, ValidateAntiForgeryToken]
    [Authorize(Policy = AppPolicies.ManageStock)]
    public async Task<IActionResult> Entree(EntreeStockViewModel model)
    {
        if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var utilisateurId)) return Challenge();

        var medicament = await context.Medicaments.SingleOrDefaultAsync(m => m.Id == model.MedicamentId);
        if (medicament is null) ModelState.AddModelError(nameof(model.MedicamentId), "Médicament introuvable.");

        Fournisseur? fournisseur = null;
        if (model.FournisseurId.HasValue)
        {
            fournisseur = await context.Fournisseurs.SingleOrDefaultAsync(item => item.Id == model.FournisseurId.Value);
            if (fournisseur is null)
                ModelState.AddModelError(nameof(model.FournisseurId), "Fournisseur introuvable.");
            if (string.IsNullOrWhiteSpace(model.ReferenceDocument))
                ModelState.AddModelError(nameof(model.ReferenceDocument), "La référence du document fournisseur est obligatoire.");
            else if (await context.Approvisionnements.AnyAsync(item => item.ReferenceDocument == model.ReferenceDocument.Trim()))
                ModelState.AddModelError(nameof(model.ReferenceDocument), "Cette référence d'approvisionnement existe déjà.");
            if (!model.PrixAchatUnitaire.HasValue || model.PrixAchatUnitaire <= 0)
                ModelState.AddModelError(nameof(model.PrixAchatUnitaire), "Indiquez le prix d'achat unitaire fourni.");
        }

        if (!ModelState.IsValid || medicament is null)
        {
            await LoadSelectionsAsync();
            return View(model);
        }

        var now = DateTime.UtcNow;
        Approvisionnement? approvisionnement = null;
        if (fournisseur is not null)
        {
            approvisionnement = new Approvisionnement
            {
                FournisseurId = fournisseur.Id,
                ReferenceDocument = model.ReferenceDocument!.Trim(),
                Date = now
            };
            context.Approvisionnements.Add(approvisionnement);
        }

        var lot = new Lot
        {
            NumeroLot = model.NumeroLot.Trim(), DateReception = now,
            DatePeremption = model.DatePeremption, QuantiteInitiale = model.Quantite,
            QuantiteDisponible = model.Quantite,
            PrixAchatUnitaire = model.PrixAchatUnitaire ?? medicament.PrixAchat,
            MedicamentId = medicament.Id, Approvisionnement = approvisionnement
        };
        context.Lots.Add(lot);
        context.MouvementsStock.Add(new MouvementStock
        {
            Lot = lot, Type = "ENTREE", Quantite = model.Quantite, Date = now,
            Motif = model.Motif?.Trim() ?? "Entrée de stock", UtilisateurId = utilisateurId
        });
        await context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Entrée de stock enregistrée.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Policy = AppPolicies.ManageStock)]
    public async Task<IActionResult> Sortie()
    {
        ViewBag.Lots = await context.Lots.AsNoTracking().Include(l => l.Medicament)
            .Where(l => l.QuantiteDisponible > 0).OrderBy(l => l.Medicament.Nom)
            .Select(l => new SelectListItem { Value = l.Id.ToString(), Text = l.Medicament.Nom + " - Lot " + l.NumeroLot + " (" + l.QuantiteDisponible + ")" }).ToListAsync();
        return View(new SortieStockViewModel());
    }

    [HttpPost, ValidateAntiForgeryToken]
    [Authorize(Policy = AppPolicies.ManageStock)]
    public async Task<IActionResult> Sortie(SortieStockViewModel model)
    {
        if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var utilisateurId)) return Challenge();
        var lot = await context.Lots.SingleOrDefaultAsync(l => l.Id == model.LotId);
        if (lot is null) return NotFound();
        if (model.Quantite > lot.QuantiteDisponible)
        {
            ModelState.AddModelError(nameof(model.Quantite), "La quantité dépasse le stock disponible.");
        }
        if (!ModelState.IsValid)
        {
            ViewBag.Lots = await context.Lots.AsNoTracking().Include(l => l.Medicament).Where(l => l.QuantiteDisponible > 0)
                .Select(l => new SelectListItem { Value = l.Id.ToString(), Text = l.Medicament.Nom + " - Lot " + l.NumeroLot + " (" + l.QuantiteDisponible + ")" }).ToListAsync();
            return View(model);
        }
        lot.QuantiteDisponible -= model.Quantite;
        context.MouvementsStock.Add(new MouvementStock { Lot = lot, Type = "CORRECTION", Quantite = -model.Quantite,
            Date = DateTime.UtcNow, Motif = model.Motif.Trim(), UtilisateurId = utilisateurId });
        await context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Sortie de stock enregistrée.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Policy = AppPolicies.ViewStock)]
    public async Task<IActionResult> Historique()
    {
        var mouvements = await context.MouvementsStock.AsNoTracking().Include(m => m.Lot).ThenInclude(l => l.Medicament)
            .Include(m => m.Utilisateur).Include(m => m.Vente)
            .OrderByDescending(m => m.Date).Take(500).ToListAsync();
        return View(mouvements);
    }

    private async Task LoadSelectionsAsync()
    {
        ViewBag.Medicaments = await context.Medicaments.AsNoTracking().Where(m => m.Actif).OrderBy(m => m.Nom)
            .Select(m => new SelectListItem { Value = m.Id.ToString(), Text = m.Nom + " (" + m.Reference + ")" }).ToListAsync();
        ViewBag.Fournisseurs = await context.Fournisseurs.AsNoTracking().OrderBy(f => f.Nom)
            .Select(f => new SelectListItem { Value = f.Id.ToString(), Text = f.Nom }).ToListAsync();
    }
}
