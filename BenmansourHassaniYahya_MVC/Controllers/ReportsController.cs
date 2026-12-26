using System.Globalization;
using System.IO.Compression;
using System.Text;
using System.Xml;
using BenmansourHassaniYahya_MVC.Data;
using BenmansourHassaniYahya_MVC.Security;
using BenmansourHassaniYahya_MVC.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace BenmansourHassaniYahya_MVC.Controllers;

[Authorize(Policy = AppPolicies.ViewReports)]
public class ReportsController(ApplicationDbContext context, ILogger<ReportsController> logger) : Controller
{
    private static readonly string[] ReportTypes = ["overview", "sales", "stock", "profit", "suppliers"];
    private static readonly string[] Groupings = ["day", "week", "month", "year"];

    [HttpGet]
    public async Task<IActionResult> Index(ReportFilterViewModel filter)
    {
        if (!ModelState.IsValid) return BadRequest("Dates de rapport invalides.");
        var start = (filter.StartDate ?? DateTime.Today.AddDays(-29)).Date;
        var end = (filter.EndDate ?? DateTime.Today).Date;
        if (start > end || end > DateTime.Today || (end - start).TotalDays > 3660)
        {
            filter.StartDate = DateTime.Today.AddDays(-29);
            filter.EndDate = DateTime.Today;
            ModelState.AddModelError(string.Empty, "Choisissez une période valide, limitée à dix ans et ne dépassant pas aujourd'hui.");
            end = DateTime.Today;
            start = end.AddDays(-29);
        }
        var type = ReportTypes.Contains(filter.Type, StringComparer.Ordinal) ? filter.Type : "overview";
        var groupBy = Groupings.Contains(filter.GroupBy, StringComparer.Ordinal) ? filter.GroupBy : "day";

        try
        {
            var model = await BuildReportAsync(type, groupBy, start, end);
            model.Error = ModelState.ErrorCount > 0 ? ModelState[string.Empty]?.Errors.FirstOrDefault()?.ErrorMessage : null;
            return View(model);
        }
        catch (SqlException exception)
        {
            logger.LogError(exception, "Unable to read reporting data from SQL Server.");
            return View(new ReportsPageViewModel
            {
                Type = type, GroupBy = groupBy, StartDate = start, EndDate = end,
                Error = "Les rapports ne peuvent pas être chargés depuis SQL Server. Consultez les journaux de l'application."
            });
        }
    }

    [HttpGet]
    public async Task<IActionResult> ExportExcel(ReportFilterViewModel filter)
    {
        if (!ModelState.IsValid) return BadRequest("Dates de rapport invalides.");
        var start = (filter.StartDate ?? DateTime.Today.AddDays(-29)).Date;
        var end = (filter.EndDate ?? DateTime.Today).Date;
        if (start > end || end > DateTime.Today || (end - start).TotalDays > 3660)
            return BadRequest("La période doit être valide et ne pas dépasser dix ans.");
        var type = ReportTypes.Contains(filter.Type, StringComparer.Ordinal) ? filter.Type : "overview";
        var groupBy = Groupings.Contains(filter.GroupBy, StringComparer.Ordinal) ? filter.GroupBy : "day";

        try
        {
            var model = await BuildReportAsync(type, groupBy, start, end);
            var file = CreateWorkbook(model);
            return File(file, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                $"rapport-pharma-{type}-{start:yyyyMMdd}-{end:yyyyMMdd}.xlsx");
        }
        catch (SqlException exception)
        {
            logger.LogError(exception, "Unable to export reporting data from SQL Server.");
            return Problem("L'export Excel est indisponible : la base SQL Server n'a pas répondu.", statusCode: 503);
        }
    }

    private async Task<ReportsPageViewModel> BuildReportAsync(string type, string groupBy, DateTime start, DateTime end)
    {
        var endExclusive = end.AddDays(1);
        var needsFinancialData = type is "overview" or "sales" or "profit";
        var dailySales = needsFinancialData
            ? await context.Ventes.AsNoTracking()
                .Where(sale => sale.DateVente >= start && sale.DateVente < endExclusive)
                .GroupBy(sale => sale.DateVente.Date)
                .Select(group => new DailySalesData { Date = group.Key, Revenue = group.Sum(sale => sale.Total), Count = group.Count() })
                .OrderBy(day => day.Date).ToListAsync()
            : [];
        var dailyCosts = needsFinancialData
            ? await context.DetailsVente.AsNoTracking()
                .Where(detail => detail.Vente.DateVente >= start && detail.Vente.DateVente < endExclusive)
                .GroupBy(detail => detail.Vente.DateVente.Date)
                .Select(group => new DailyCostData { Date = group.Key, Cost = group.Sum(detail => detail.Quantite * (detail.Lot.PrixAchatUnitaire > 0 ? detail.Lot.PrixAchatUnitaire : detail.Lot.Medicament.PrixAchat)) })
                .ToListAsync()
            : [];
        var costsByDate = dailyCosts.ToDictionary(item => item.Date, item => item.Cost);
        var periodRows = needsFinancialData ? GroupPeriods(dailySales, costsByDate, groupBy) : Array.Empty<ReportPeriodViewModel>();
        var revenue = dailySales.Sum(item => item.Revenue);
        var count = dailySales.Sum(item => item.Count);
        var costOfGoodsSold = dailyCosts.Sum(item => item.Cost);

        IReadOnlyList<StockReportLineViewModel> stocks = Array.Empty<StockReportLineViewModel>();
        var expiryDays = 30;
        var expiringLots = 0;
        if (type is "overview" or "stock")
        {
            var stockSettings = await context.ParametresSysteme.AsNoTracking()
                .Where(setting => setting.Cle == "Stock.MinimumThreshold" || setting.Cle == "Stock.ExpiryAlertDays")
                .ToDictionaryAsync(setting => setting.Cle, setting => setting.Valeur);
            var defaultThreshold = stockSettings.TryGetValue("Stock.MinimumThreshold", out var thresholdText) && int.TryParse(thresholdText, out var threshold) ? threshold : 10;
            expiryDays = stockSettings.TryGetValue("Stock.ExpiryAlertDays", out var daysText) && int.TryParse(daysText, out var days) ? days : 30;
            var expiryLimit = DateTime.UtcNow.Date.AddDays(expiryDays);
            stocks = await context.Medicaments.AsNoTracking().Where(medicine => medicine.Actif)
                .Select(medicine => new StockReportLineViewModel
                {
                    Id = medicine.Id,
                    Name = medicine.Nom,
                    Reference = medicine.Reference,
                    Available = medicine.Lots.Sum(lot => lot.QuantiteDisponible),
                    AlertThreshold = medicine.SeuilAlerte == 0 ? defaultThreshold : medicine.SeuilAlerte,
                    NearestExpiry = medicine.Lots.Where(lot => lot.QuantiteDisponible > 0)
                        .Select(lot => (DateTime?)lot.DatePeremption).Min()
                }).OrderBy(item => item.Name).ToListAsync();
            foreach (var stock in stocks)
                stock.Status = stock.Available == 0 ? "Rupture" : stock.Available <= stock.AlertThreshold ? "Stock faible" : "Disponible";
            expiringLots = await context.Lots.AsNoTracking()
                .CountAsync(lot => lot.QuantiteDisponible > 0 && lot.DatePeremption <= expiryLimit);
        }

        IReadOnlyList<ProfitReportLineViewModel> profitLines = Array.Empty<ProfitReportLineViewModel>();
        if (type == "profit")
        {
            profitLines = await context.DetailsVente.AsNoTracking()
                .Where(detail => detail.Vente.DateVente >= start && detail.Vente.DateVente < endExclusive)
                .GroupBy(detail => new { detail.Lot.MedicamentId, detail.Lot.Medicament.Nom })
                .Select(group => new ProfitReportLineViewModel
                {
                    Medicine = group.Key.Nom,
                    UnitsSold = group.Sum(detail => detail.Quantite),
                    Revenue = group.Sum(detail => detail.Vente.SousTotal == 0 ? 0m : detail.SousTotal * detail.Vente.Total / detail.Vente.SousTotal),
                    Cost = group.Sum(detail => detail.Quantite * (detail.Lot.PrixAchatUnitaire > 0 ? detail.Lot.PrixAchatUnitaire : detail.Lot.Medicament.PrixAchat)),
                    Profit = group.Sum(detail => detail.Vente.SousTotal == 0 ? 0m : detail.SousTotal * detail.Vente.Total / detail.Vente.SousTotal)
                        - group.Sum(detail => detail.Quantite * (detail.Lot.PrixAchatUnitaire > 0 ? detail.Lot.PrixAchatUnitaire : detail.Lot.Medicament.PrixAchat))
                }).OrderByDescending(item => item.Profit).ToListAsync();
        }

        IReadOnlyList<SupplierReportLineViewModel> supplierLines = Array.Empty<SupplierReportLineViewModel>();
        IReadOnlyList<SupplierPurchaseHistoryViewModel> supplierHistory = Array.Empty<SupplierPurchaseHistoryViewModel>();
        if (type == "suppliers")
        {
            supplierLines = await context.Approvisionnements.AsNoTracking()
                .Where(approval => approval.Date >= start && approval.Date < endExclusive)
                .SelectMany(approval => approval.Lots.Select(lot => new
                {
                    approval.Id, approval.FournisseurId, Supplier = approval.Fournisseur.Nom,
                    Quantity = lot.QuantiteInitiale, EstimatedAmount = lot.QuantiteInitiale * (lot.PrixAchatUnitaire > 0 ? lot.PrixAchatUnitaire : lot.Medicament.PrixAchat)
                }))
                .GroupBy(item => new { item.FournisseurId, item.Supplier })
                .Select(group => new SupplierReportLineViewModel
                {
                    SupplierId = group.Key.FournisseurId, Supplier = group.Key.Supplier,
                    Deliveries = group.Select(item => item.Id).Distinct().Count(),
                    UnitsReceived = group.Sum(item => item.Quantity),
                    EstimatedPurchaseAmount = group.Sum(item => item.EstimatedAmount)
                }).OrderByDescending(item => item.EstimatedPurchaseAmount).ToListAsync();

            supplierHistory = await context.Approvisionnements.AsNoTracking()
                .Where(approval => approval.Date >= start && approval.Date < endExclusive)
                .SelectMany(approval => approval.Lots.Select(lot => new SupplierPurchaseHistoryViewModel
                {
                    Date = approval.Date, DocumentReference = approval.ReferenceDocument,
                    SupplierId = approval.FournisseurId, Supplier = approval.Fournisseur.Nom,
                    Medicine = lot.Medicament.Nom, Lot = lot.NumeroLot, Quantity = lot.QuantiteInitiale,
                    EstimatedAmount = lot.QuantiteInitiale * (lot.PrixAchatUnitaire > 0 ? lot.PrixAchatUnitaire : lot.Medicament.PrixAchat)
                }))
                .OrderByDescending(item => item.Date).Take(1000).ToListAsync();
        }

        IReadOnlyList<SaleReportLineViewModel> sales = Array.Empty<SaleReportLineViewModel>();
        if (type == "sales")
        {
            sales = await context.Ventes.AsNoTracking()
                .Where(sale => sale.DateVente >= start && sale.DateVente < endExclusive)
                .OrderByDescending(sale => sale.DateVente).Take(1000)
                .Select(sale => new SaleReportLineViewModel
                {
                    Id = sale.Id, Date = sale.DateVente, Number = sale.NumeroVente,
                    User = sale.Utilisateur.Prenom + " " + sale.Utilisateur.Nom,
                    PaymentMode = sale.ModePaiement, Amount = sale.Total
                }).ToListAsync();
        }

        return new ReportsPageViewModel
        {
            Type = type, GroupBy = groupBy, StartDate = start, EndDate = end,
            Revenue = revenue, SalesCount = count, CostOfGoodsSold = costOfGoodsSold,
            Profit = revenue - costOfGoodsSold, AverageBasket = count == 0 ? 0 : revenue / count,
            ActiveMedicines = stocks.Count, AvailableUnits = stocks.Sum(item => item.Available),
            LowStockCount = stocks.Count(item => item.Available > 0 && item.Available <= item.AlertThreshold),
            OutOfStockCount = stocks.Count(item => item.Available == 0),
            ExpiringLotsCount = expiringLots, ExpiryAlertDays = expiryDays,
            Periods = periodRows, Stocks = stocks, Profits = profitLines,
            Suppliers = supplierLines, SupplierPurchases = supplierHistory, Sales = sales
        };
    }

    private static IReadOnlyList<ReportPeriodViewModel> GroupPeriods(
        IReadOnlyList<DailySalesData> sales,
        IReadOnlyDictionary<DateTime, decimal> costsByDate,
        string groupBy)
    {
        return sales.GroupBy(day => groupBy switch
            {
                "week" => ISOWeek.GetYear(day.Date) + "-W" + ISOWeek.GetWeekOfYear(day.Date).ToString("D2", CultureInfo.InvariantCulture),
                "month" => day.Date.ToString("yyyy-MM", CultureInfo.InvariantCulture),
                "year" => day.Date.ToString("yyyy", CultureInfo.InvariantCulture),
                _ => day.Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)
            })
            .Select(group => new ReportPeriodViewModel
            {
                Label = groupBy switch
                {
                    "week" => "Semaine " + group.Key,
                    "month" => group.Key,
                    "year" => group.Key,
                    _ => DateTime.ParseExact(group.Key, "yyyy-MM-dd", CultureInfo.InvariantCulture).ToString("dd/MM/yyyy", CultureInfo.GetCultureInfo("fr-MA"))
                },
                Revenue = group.Sum(item => item.Revenue),
                SalesCount = group.Sum(item => item.Count),
                Cost = group.Sum(item => costsByDate.TryGetValue(item.Date, out var cost) ? cost : 0m),
                Profit = group.Sum(item => item.Revenue - (costsByDate.TryGetValue(item.Date, out var cost) ? cost : 0m))
            }).ToList();
    }

    private static byte[] CreateWorkbook(ReportsPageViewModel model)
    {
        var rows = new List<object?[]>();
        switch (model.Type)
        {
            case "sales":
                rows.Add(["Période", "Chiffre d'affaires (MAD)", "Nombre de ventes", "Coût des ventes (MAD)", "Bénéfice estimé (MAD)"]);
                rows.AddRange(model.Periods.Select(item => new object?[] { item.Label, item.Revenue, item.SalesCount, item.Cost, item.Profit }));
                break;
            case "stock":
                rows.Add(["Médicament", "Code", "Disponible", "Seuil", "Expiration proche", "État"]);
                rows.AddRange(model.Stocks.Select(item => new object?[] { item.Name, item.Reference, item.Available, item.AlertThreshold, item.NearestExpiry?.ToString("dd/MM/yyyy"), item.Status }));
                break;
            case "profit":
                rows.Add(["Médicament", "Unités vendues", "Ventes nettes (MAD)", "Coût actuel estimé (MAD)", "Marge estimée (MAD)"]);
                rows.AddRange(model.Profits.Select(item => new object?[] { item.Medicine, item.UnitsSold, item.Revenue, item.Cost, item.Profit }));
                break;
            case "suppliers":
                rows.Add(["Fournisseur", "Approvisionnements", "Unités reçues", "Achats estimés (MAD)"]);
                rows.AddRange(model.Suppliers.Select(item => new object?[] { item.Supplier, item.Deliveries, item.UnitsReceived, item.EstimatedPurchaseAmount }));
                break;
            default:
                rows.Add(["Indicateur", "Valeur"]);
                rows.Add(["Chiffre d'affaires (MAD)", model.Revenue]);
                rows.Add(["Nombre de ventes", model.SalesCount]);
                rows.Add(["Coût des ventes estimé (MAD)", model.CostOfGoodsSold]);
                rows.Add(["Bénéfice estimé (MAD)", model.Profit]);
                rows.Add(["Panier moyen (MAD)", model.AverageBasket]);
                rows.Add(["Unités en stock", model.AvailableUnits]);
                break;
        }

        using var output = new MemoryStream();
        using (var archive = new ZipArchive(output, ZipArchiveMode.Create, true))
        {
            WriteXml(archive, "[Content_Types].xml", writer =>
            {
                writer.WriteStartElement("Types", "http://schemas.openxmlformats.org/package/2006/content-types");
                writer.WriteStartElement("Default"); writer.WriteAttributeString("Extension", "rels"); writer.WriteAttributeString("ContentType", "application/vnd.openxmlformats-package.relationships+xml"); writer.WriteEndElement();
                writer.WriteStartElement("Default"); writer.WriteAttributeString("Extension", "xml"); writer.WriteAttributeString("ContentType", "application/xml"); writer.WriteEndElement();
                writer.WriteStartElement("Override"); writer.WriteAttributeString("PartName", "/xl/workbook.xml"); writer.WriteAttributeString("ContentType", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet.main+xml"); writer.WriteEndElement();
                writer.WriteStartElement("Override"); writer.WriteAttributeString("PartName", "/xl/worksheets/sheet1.xml"); writer.WriteAttributeString("ContentType", "application/vnd.openxmlformats-officedocument.spreadsheetml.worksheet+xml"); writer.WriteEndElement();
                writer.WriteEndElement();
            });
            WriteXml(archive, "_rels/.rels", writer =>
            {
                writer.WriteStartElement("Relationships", "http://schemas.openxmlformats.org/package/2006/relationships");
                writer.WriteStartElement("Relationship"); writer.WriteAttributeString("Id", "rId1"); writer.WriteAttributeString("Type", "http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument"); writer.WriteAttributeString("Target", "xl/workbook.xml"); writer.WriteEndElement();
                writer.WriteEndElement();
            });
            WriteXml(archive, "xl/workbook.xml", writer =>
            {
                writer.WriteStartElement("workbook", "http://schemas.openxmlformats.org/spreadsheetml/2006/main");
                writer.WriteAttributeString("xmlns", "r", null, "http://schemas.openxmlformats.org/officeDocument/2006/relationships");
                writer.WriteStartElement("sheets"); writer.WriteStartElement("sheet"); writer.WriteAttributeString("name", "Rapport"); writer.WriteAttributeString("sheetId", "1"); writer.WriteAttributeString("r", "id", "http://schemas.openxmlformats.org/officeDocument/2006/relationships", "rId1"); writer.WriteEndElement(); writer.WriteEndElement();
                writer.WriteEndElement();
            });
            WriteXml(archive, "xl/_rels/workbook.xml.rels", writer =>
            {
                writer.WriteStartElement("Relationships", "http://schemas.openxmlformats.org/package/2006/relationships");
                writer.WriteStartElement("Relationship"); writer.WriteAttributeString("Id", "rId1"); writer.WriteAttributeString("Type", "http://schemas.openxmlformats.org/officeDocument/2006/relationships/worksheet"); writer.WriteAttributeString("Target", "worksheets/sheet1.xml"); writer.WriteEndElement();
                writer.WriteEndElement();
            });
            WriteXml(archive, "xl/worksheets/sheet1.xml", writer =>
            {
                writer.WriteStartElement("worksheet", "http://schemas.openxmlformats.org/spreadsheetml/2006/main");
                writer.WriteStartElement("sheetData");
                for (var rowIndex = 0; rowIndex < rows.Count; rowIndex++)
                {
                    writer.WriteStartElement("row"); writer.WriteAttributeString("r", (rowIndex + 1).ToString(CultureInfo.InvariantCulture));
                    for (var columnIndex = 0; columnIndex < rows[rowIndex].Length; columnIndex++)
                    {
                        var value = rows[rowIndex][columnIndex];
                        writer.WriteStartElement("c"); writer.WriteAttributeString("r", ColumnName(columnIndex + 1) + (rowIndex + 1).ToString(CultureInfo.InvariantCulture));
                        if (value is byte or short or int or long or decimal or double or float)
                        {
                            writer.WriteStartElement("v"); writer.WriteString(Convert.ToString(value, CultureInfo.InvariantCulture) ?? "0"); writer.WriteEndElement();
                        }
                        else
                        {
                            writer.WriteAttributeString("t", "inlineStr"); writer.WriteStartElement("is"); writer.WriteStartElement("t"); writer.WriteAttributeString("xml", "space", "http://www.w3.org/XML/1998/namespace", "preserve"); writer.WriteString(Convert.ToString(value, CultureInfo.InvariantCulture) ?? string.Empty); writer.WriteEndElement(); writer.WriteEndElement();
                        }
                        writer.WriteEndElement();
                    }
                    writer.WriteEndElement();
                }
                writer.WriteEndElement(); writer.WriteEndElement();
            });
        }
        return output.ToArray();
    }

    private static void WriteXml(ZipArchive archive, string path, Action<XmlWriter> write)
    {
        var entry = archive.CreateEntry(path, CompressionLevel.Fastest);
        using var stream = entry.Open();
        using var writer = XmlWriter.Create(stream, new XmlWriterSettings { Encoding = new UTF8Encoding(false), Indent = true });
        write(writer);
    }

    private static string ColumnName(int column)
    {
        var name = string.Empty;
        while (column > 0)
        {
            column--;
            name = (char)('A' + column % 26) + name;
            column /= 26;
        }
        return name;
    }

    private sealed class DailySalesData
    {
        public DateTime Date { get; set; }
        public decimal Revenue { get; set; }
        public int Count { get; set; }
    }

    private sealed class DailyCostData
    {
        public DateTime Date { get; set; }
        public decimal Cost { get; set; }
    }
}
