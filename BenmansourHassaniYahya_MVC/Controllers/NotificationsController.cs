using System.Data;
using System.Security.Claims;
using BenmansourHassaniYahya_MVC.Data;
using BenmansourHassaniYahya_MVC.Entities;
using BenmansourHassaniYahya_MVC.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace BenmansourHassaniYahya_MVC.Controllers;

[Authorize(Policy = AppPolicies.ViewStock)]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public class NotificationsController(
    ApplicationDbContext context,
    ILogger<NotificationsController> logger) : Controller
{
    [HttpGet]
    public async Task<IActionResult> List()
    {
        if (!TryGetUserId(out var userId)) return Challenge();

        try
        {
            await SynchronizeStockAlertsAsync(userId);
            var notifications = await context.Notifications.AsNoTracking()
                .Where(item => item.UtilisateurId == userId && item.Active)
                .OrderByDescending(item => item.CreeLe).ThenByDescending(item => item.Id)
                .Take(30)
                .Select(item => new
                {
                    id = item.Id,
                    type = item.Type,
                    title = item.Titre,
                    message = item.Message,
                    url = item.Url,
                    createdAt = item.CreeLe,
                    isRead = item.Lue
                }).ToListAsync();
            var unreadCount = await context.Notifications.AsNoTracking()
                .CountAsync(item => item.UtilisateurId == userId && item.Active && !item.Lue);
            return Json(new { unreadCount, notifications });
        }
        catch (SqlException exception)
        {
            logger.LogError(exception, "Unable to load stock notifications for user {UserId}.", userId);
            return Problem("Les notifications sont temporairement indisponibles.", statusCode: 503);
        }
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> MarkRead(int id)
    {
        if (!TryGetUserId(out var userId)) return Challenge();

        try
        {
            var notification = await context.Notifications.SingleOrDefaultAsync(item =>
                item.Id == id && item.UtilisateurId == userId && item.Active);
            if (notification is null) return NotFound();

            if (!notification.Lue)
            {
                notification.Lue = true;
                notification.LueLe = DateTime.UtcNow;
                await context.SaveChangesAsync();
            }

            var unreadCount = await context.Notifications.AsNoTracking()
                .CountAsync(item => item.UtilisateurId == userId && item.Active && !item.Lue);
            return Json(new { unreadCount });
        }
        catch (SqlException exception)
        {
            logger.LogError(exception, "Unable to mark notification {NotificationId} as read for user {UserId}.", id, userId);
            return Problem("La notification n'a pas pu être mise à jour.", statusCode: 503);
        }
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> MarkAllRead()
    {
        if (!TryGetUserId(out var userId)) return Challenge();

        try
        {
            var readAt = DateTime.UtcNow;
            await context.Notifications
                .Where(item => item.UtilisateurId == userId && item.Active && !item.Lue)
                .ExecuteUpdateAsync(update => update
                    .SetProperty(item => item.Lue, true)
                    .SetProperty(item => item.LueLe, readAt));
            return Json(new { unreadCount = 0 });
        }
        catch (SqlException exception)
        {
            logger.LogError(exception, "Unable to mark all notifications as read for user {UserId}.", userId);
            return Problem("Les notifications n'ont pas pu être mises à jour.", statusCode: 503);
        }
    }

    private async Task SynchronizeStockAlertsAsync(int userId)
    {
        var settings = await context.ParametresSysteme.AsNoTracking()
            .Where(item => item.Cle == "Stock.MinimumThreshold"
                || item.Cle == "Stock.EnableOutOfStockAlerts"
                || item.Cle == "Stock.ExpiryAlertDays")
            .ToDictionaryAsync(item => item.Cle, item => item.Valeur);
        var defaultThreshold = settings.TryGetValue("Stock.MinimumThreshold", out var thresholdText)
            && int.TryParse(thresholdText, out var threshold) ? threshold : 10;
        var showOutOfStockAlerts = !settings.TryGetValue("Stock.EnableOutOfStockAlerts", out var alertText)
            || !bool.TryParse(alertText, out var alertsEnabled) || alertsEnabled;
        var expiryAlertDays = settings.TryGetValue("Stock.ExpiryAlertDays", out var daysText)
            && int.TryParse(daysText, out var days) && days > 0 ? days : 30;
        var today = DateTime.UtcNow.Date;
        var expiryLimit = today.AddDays(expiryAlertDays);
        var alerts = new List<StockAlert>();

        var medicines = await context.Medicaments.AsNoTracking()
            .Where(item => item.Actif)
            .Select(item => new
            {
                item.Id,
                item.Nom,
                item.SeuilAlerte,
                Available = item.Lots.Sum(lot => lot.QuantiteDisponible)
            }).ToListAsync();

        foreach (var medicine in medicines)
        {
            var medicineThreshold = medicine.SeuilAlerte == 0 ? defaultThreshold : medicine.SeuilAlerte;
            if (medicine.Available == 0)
            {
                if (showOutOfStockAlerts)
                {
                    alerts.Add(new StockAlert(
                        $"medicine:{medicine.Id}:out-of-stock", "out-of-stock", "Rupture de stock",
                        $"{medicine.Nom} n'a plus d'unités disponibles.", MedicineUrl(medicine.Id)));
                }
            }
            else if (medicine.Available <= medicineThreshold)
            {
                alerts.Add(new StockAlert(
                    $"medicine:{medicine.Id}:low-stock", "low-stock", "Stock faible",
                    $"{medicine.Nom} : {medicine.Available} unité(s) disponible(s), seuil d'alerte {medicineThreshold}.",
                    MedicineUrl(medicine.Id)));
            }
        }

        var expiringLots = await context.Lots.AsNoTracking()
            .Where(item => item.QuantiteDisponible > 0
                && item.DatePeremption >= today && item.DatePeremption <= expiryLimit
                && item.Medicament.Actif)
            .Select(item => new
            {
                item.Id,
                item.NumeroLot,
                item.DatePeremption,
                item.QuantiteDisponible,
                MedicineId = item.MedicamentId,
                Medicine = item.Medicament.Nom
            }).ToListAsync();
        foreach (var lot in expiringLots)
        {
            alerts.Add(new StockAlert(
                $"lot:{lot.Id}:expiry", "expiry", "Péremption proche",
                $"{lot.Medicine} — lot {lot.NumeroLot}, expiration le {lot.DatePeremption:dd/MM/yyyy} ({lot.QuantiteDisponible} unité(s)).",
                MedicineUrl(lot.MedicineId)));
        }

        await using var transaction = await context.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        var existing = await context.Notifications
            .Where(item => item.UtilisateurId == userId)
            .ToListAsync();
        var byKey = existing.ToDictionary(item => item.Cle, StringComparer.Ordinal);
        var activeKeys = new HashSet<string>(StringComparer.Ordinal);
        var now = DateTime.UtcNow;

        foreach (var alert in alerts)
        {
            activeKeys.Add(alert.Key);
            if (!byKey.TryGetValue(alert.Key, out var notification))
            {
                context.Notifications.Add(new NotificationUtilisateur
                {
                    UtilisateurId = userId,
                    Cle = alert.Key,
                    Type = alert.Type,
                    Titre = alert.Title,
                    Message = alert.Message,
                    Url = alert.Url,
                    CreeLe = now,
                    Active = true
                });
                continue;
            }

            if (!notification.Active)
            {
                notification.CreeLe = now;
                notification.Lue = false;
                notification.LueLe = null;
            }
            notification.Active = true;
            notification.Type = alert.Type;
            notification.Titre = alert.Title;
            notification.Message = alert.Message;
            notification.Url = alert.Url;
        }

        foreach (var notification in existing)
        {
            if (!activeKeys.Contains(notification.Cle)) notification.Active = false;
        }

        await context.SaveChangesAsync();
        await transaction.CommitAsync();
    }

    private string MedicineUrl(int medicineId) =>
        Url.Action("Details", "Medicaments", new { id = medicineId }) ?? "/Medicaments";

    private bool TryGetUserId(out int userId) =>
        int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out userId);

    private sealed record StockAlert(string Key, string Type, string Title, string Message, string Url);
}
