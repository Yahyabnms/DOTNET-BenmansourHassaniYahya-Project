using BenmansourHassaniYahya_MVC.Entities;
using Microsoft.EntityFrameworkCore;

namespace BenmansourHassaniYahya_MVC.Data;

public static class DemoCatalogSeeder
{
    private static readonly (string Libelle, string Description)[] Categories =
    [
        ("Antalgiques", "Catégorie d’exemple."),
        ("Anti-inflammatoires", "Catégorie d’exemple."),
        ("Antibiotiques", "Catégorie d’exemple."),
        ("Antihistaminiques", "Catégorie d’exemple."),
        ("Gastro-entérologie", "Catégorie d’exemple."),
        ("Compléments alimentaires", "Catégorie d’exemple.")
    ];

    private static readonly (string Reference, string Nom, string Categorie)[] Medicaments =
    [
        ("DEMO-MED-001", "Paracétamol 500 mg comprimé", "Antalgiques"),
        ("DEMO-MED-002", "Ibuprofène 200 mg comprimé", "Anti-inflammatoires"),
        ("DEMO-MED-003", "Amoxicilline 500 mg gélule", "Antibiotiques"),
        ("DEMO-MED-004", "Cétirizine 10 mg comprimé", "Antihistaminiques"),
        ("DEMO-MED-005", "Oméprazole 20 mg gélule", "Gastro-entérologie"),
        ("DEMO-MED-006", "Vitamine C 500 mg comprimé", "Compléments alimentaires")
    ];

    public static async Task SeedAsync(IServiceProvider services)
    {
        await using var scope = services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        var existingCategories = await context.Categories.ToListAsync();
        var categoriesByName = existingCategories.ToDictionary(
            category => category.Libelle,
            StringComparer.OrdinalIgnoreCase);

        foreach (var categorySeed in Categories)
        {
            if (categoriesByName.ContainsKey(categorySeed.Libelle))
            {
                continue;
            }

            var category = new Categorie
            {
                Libelle = categorySeed.Libelle,
                Description = categorySeed.Description
            };
            context.Categories.Add(category);
            categoriesByName.Add(category.Libelle, category);
        }

        await context.SaveChangesAsync();

        var existingReferences = (await context.Medicaments
                .Select(medicament => medicament.Reference)
                .ToListAsync())
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        foreach (var medicamentSeed in Medicaments)
        {
            if (!existingReferences.Add(medicamentSeed.Reference))
            {
                continue;
            }

            context.Medicaments.Add(new Medicament
            {
                Reference = medicamentSeed.Reference,
                Nom = medicamentSeed.Nom,
                Description = "Médicament d’exemple : vérifier les informations avant utilisation.",
                CategorieId = categoriesByName[medicamentSeed.Categorie].Id,
                PrixAchat = 0m,
                PrixVente = 0m,
                SeuilAlerte = 5
            });
        }

        await context.SaveChangesAsync();
    }
}
