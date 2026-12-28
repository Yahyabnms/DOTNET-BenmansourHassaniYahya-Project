using BenmansourHassaniYahya_MVC.Entities;
using Microsoft.EntityFrameworkCore;

namespace BenmansourHassaniYahya_MVC.Data;

public static class DemoOperationsSeeder
{
    private const string DemoContact = "Fournisseur fictif de démonstration";

    private static readonly (string Name, string City)[] SupplierSeeds =
    [
        ("Youssef El Amrani", "Casablanca"),
        ("Salma Bennani", "Rabat"),
        ("Hicham Alaoui", "Marrakech"),
        ("Nadia Berrada", "Fès"),
        ("Omar Chraibi", "Tanger"),
        ("Imane Lahlou", "Agadir"),
        ("Khalid Mansouri", "Meknès"),
        ("Meryem Tazi", "Oujda")
    ];

    private static readonly (string Reference, decimal PurchasePrice, decimal SalePrice)[] DemoPrices =
    [
        ("DEMO-MED-001", 11.00m, 18.00m),
        ("DEMO-MED-002", 15.50m, 25.50m),
        ("DEMO-MED-003", 28.00m, 42.00m),
        ("DEMO-MED-004", 9.00m, 16.00m),
        ("DEMO-MED-005", 21.00m, 33.00m),
        ("DEMO-MED-006", 14.00m, 22.50m)
    ];

    private static readonly (int[] MedicineIndexes, int[] Quantities, string PaymentMode)[] SaleSeeds =
    [
        ([0, 3], [2, 1], "Espèces"),
        ([1, 5], [1, 2], "Carte bancaire"),
        ([0, 4], [1, 1], "Espèces"),
        ([2, 3], [1, 2], "Chèque"),
        ([1, 4, 5], [2, 1, 1], "Carte bancaire"),
        ([0, 2], [1, 1], "Espèces"),
        ([3, 5], [3, 1], "Assurance"),
        ([0, 1, 4], [1, 1, 2], "Carte bancaire")
    ];

    public static async Task SeedAsync(IServiceProvider services)
    {
        await using var scope = services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("DemoOperationsSeeder");
        var user = await context.Utilisateurs.Where(item => item.Actif).OrderBy(item => item.Id).FirstOrDefaultAsync();
        if (user is null)
        {
            logger.LogWarning("Demo supplier and sales data were not seeded because there is no active account for stock and sale records.");
            return;
        }

        var suppliers = await context.Fournisseurs.ToListAsync();
        var demoSuppliers = new List<Fournisseur>(SupplierSeeds.Length);
        for (var index = 0; index < SupplierSeeds.Length; index++)
        {
            var seed = SupplierSeeds[index];
            var email = $"fournisseur.demo{index + 1:00}@example.test";
            var supplier = suppliers.FirstOrDefault(item => string.Equals(item.Email, email, StringComparison.OrdinalIgnoreCase));
            if (supplier is null)
            {
                supplier = new Fournisseur
                {
                    Nom = seed.Name,
                    Telephone = $"+2126000000{index + 1:00}",
                    Email = email,
                    Adresse = $"Quartier central, {seed.City}, Maroc",
                    Contact = DemoContact
                };
                context.Fournisseurs.Add(supplier);
                suppliers.Add(supplier);
            }
            demoSuppliers.Add(supplier);
        }

        await context.SaveChangesAsync();

        var demoMedicaments = await context.Medicaments
            .Where(item => DemoPrices.Select(seed => seed.Reference).Contains(item.Reference))
            .ToListAsync();
        var lots = await context.Lots
            .Where(lot => DemoPrices.Select(seed => seed.Reference).Contains(lot.Medicament.Reference))
            .ToListAsync();

        foreach (var seed in DemoPrices)
        {
            var medicament = demoMedicaments.FirstOrDefault(item => item.Reference == seed.Reference);
            if (medicament is null) continue;
            if (medicament.PrixAchat == 0) medicament.PrixAchat = seed.PurchasePrice;
            if (medicament.PrixVente == 0) medicament.PrixVente = seed.SalePrice;
            var medicineIndex = Array.FindIndex(DemoPrices, item => item.Reference == seed.Reference);
            if (medicament.FournisseurId is null && medicineIndex >= 0)
                medicament.FournisseurId = demoSuppliers[medicineIndex].Id;

            var existingStock = lots.Where(lot => lot.MedicamentId == medicament.Id).Sum(lot => lot.QuantiteDisponible);
            if (existingStock == 0)
            {
                var lot = new Lot
                {
                    NumeroLot = "DEMO-LOT-" + (medicineIndex + 1).ToString("D3"),
                    DateReception = DateTime.UtcNow,
                    DatePeremption = DateTime.UtcNow.Date.AddYears(2).AddDays(medicineIndex * 12),
                    QuantiteInitiale = 50,
                    QuantiteDisponible = 50,
                    PrixAchatUnitaire = medicament.PrixAchat,
                    MedicamentId = medicament.Id
                };
                context.Lots.Add(lot);
                context.MouvementsStock.Add(new MouvementStock
                {
                    Lot = lot,
                    Type = "ENTREE",
                    Quantite = 50,
                    Date = DateTime.UtcNow,
                    Motif = "Stock initial fictif de démonstration",
                    UtilisateurId = user.Id
                });
                lots.Add(lot);
            }
        }

        await context.SaveChangesAsync();

        if (await context.Ventes.AnyAsync(sale => sale.NumeroVente.StartsWith("DEMO-VENTE-")))
        {
            logger.LogInformation("Demo suppliers and inventory are ready; demo sales already exist, so no duplicate sales were created.");
            return;
        }

        var saleDate = DateTime.UtcNow.Date.AddHours(10);
        for (var index = 0; index < SaleSeeds.Length; index++)
        {
            var plan = SaleSeeds[index];
            var sale = new Vente
            {
                NumeroVente = $"DEMO-VENTE-{index + 1:D4}",
                DateVente = saleDate.AddDays(-index).AddMinutes(index * 17),
                ModePaiement = plan.PaymentMode,
                UtilisateurId = user.Id
            };
            var subtotal = 0m;

            for (var line = 0; line < plan.MedicineIndexes.Length; line++)
            {
                var medicament = demoMedicaments.FirstOrDefault(item => item.Reference == DemoPrices[plan.MedicineIndexes[line]].Reference);
                if (medicament is null) continue;
                var remaining = plan.Quantities[line];
                foreach (var lot in lots.Where(item => item.MedicamentId == medicament.Id && item.QuantiteDisponible > 0 && item.DatePeremption > sale.DateVente)
                    .OrderBy(item => item.DatePeremption))
                {
                    if (remaining == 0) break;
                    var taken = Math.Min(remaining, lot.QuantiteDisponible);
                    var detail = new DetailVente
                    {
                        Lot = lot,
                        Quantite = taken,
                        PrixUnitaire = medicament.PrixVente,
                        SousTotal = taken * medicament.PrixVente
                    };
                    sale.DetailsVente.Add(detail);
                    lot.QuantiteDisponible -= taken;
                    remaining -= taken;
                    subtotal += detail.SousTotal;
                    context.MouvementsStock.Add(new MouvementStock
                    {
                        Lot = lot,
                        Type = "VENTE",
                        Quantite = -taken,
                        Date = sale.DateVente,
                        Motif = "Vente fictive de démonstration " + sale.NumeroVente,
                        UtilisateurId = user.Id,
                        Vente = sale
                    });
                }
                if (remaining > 0)
                {
                    logger.LogWarning("Skipped {SaleNumber} because demo inventory was insufficient for {MedicineReference}.", sale.NumeroVente, medicament.Reference);
                    foreach (var movement in context.ChangeTracker.Entries<MouvementStock>()
                        .Where(entry => entry.Entity.Vente == sale).ToList())
                        movement.State = EntityState.Detached;
                    foreach (var detail in sale.DetailsVente)
                    {
                        detail.Lot.QuantiteDisponible += detail.Quantite;
                    }
                    sale.DetailsVente.Clear();
                    subtotal = 0;
                    break;
                }
            }

            if (sale.DetailsVente.Count == 0) continue;
            sale.SousTotal = subtotal;
            sale.Total = subtotal;
            context.Ventes.Add(sale);
        }

        await context.SaveChangesAsync();
        var saleCount = await context.Ventes.CountAsync(sale => sale.NumeroVente.StartsWith("DEMO-VENTE-"));
        logger.LogInformation("Seeded Moroccan demo suppliers and {DemoSalesCount} linked demo sales.", saleCount);
    }
}
