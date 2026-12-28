using BenmansourHassaniYahya_MVC.Data;
using BenmansourHassaniYahya_MVC.Entities;

namespace BenmansourHassaniYahya_MVC.Services;

public interface IDataSeederService
{
    Task SeedDatabaseAsync();
}

public class DataSeederService : IDataSeederService
{
    private readonly ApplicationDbContext _dbContext;
    private readonly ILogger<DataSeederService> _logger;

    public DataSeederService(ApplicationDbContext dbContext, ILogger<DataSeederService> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    public async Task SeedDatabaseAsync()
    {
        try
        {
            // Vérifier si les données existent déjà
            if (_dbContext.Utilisateurs.Any())
            {
                _logger.LogInformation("Base de données déjà initialisée");
                return;
            }

            _logger.LogInformation("Initialisation de la base de données...");

            // Créer un utilisateur par défaut
            var user = new Utilisateur
            {
                Nom = "Admin",
                Prenom = "Système",
                Email = "admin@pharmatech.com",
                MotDePasseHash = "password123", // À hashifier en production
                Role = "ADMIN",
                Actif = true
            };
            _dbContext.Utilisateurs.Add(user);
            await _dbContext.SaveChangesAsync();

            // Créer les catégories
            var categories = new List<Categorie>
            {
                new Categorie { Libelle = "Analgésiques", Description = "Médicaments contre la douleur" },
                new Categorie { Libelle = "Antibiotiques", Description = "Médicaments contre les infections" },
                new Categorie { Libelle = "Antihistaminiques", Description = "Médicaments contre les allergies" },
                new Categorie { Libelle = "Vitamines", Description = "Compléments alimentaires" },
                new Categorie { Libelle = "Antiseptiques", Description = "Produits de nettoyage" }
            };
            _dbContext.Categories.AddRange(categories);
            await _dbContext.SaveChangesAsync();

            // Créer les fournisseurs
            var suppliers = new List<Fournisseur>
            {
                new Fournisseur
                {
                    Nom = "PharmaCorp International",
                    Telephone = "021 123 4567",
                    Email = "contact@pharmacorp.com",
                    Adresse = "123 Rue de la Pharmacie, Alger",
                    Contact = "Mohamed Belkaid"
                },
                new Fournisseur
                {
                    Nom = "MediSupply Ltd",
                    Telephone = "029 876 5432",
                    Email = "sales@medisupply.com",
                    Adresse = "456 Avenue Médicale, Oran",
                    Contact = "Fatima Bouhadda"
                }
            };
            _dbContext.Fournisseurs.AddRange(suppliers);
            await _dbContext.SaveChangesAsync();

            // Créer les médicaments
            var medicaments = new List<Medicament>
            {
                new Medicament
                {
                    Reference = "ASPIR001",
                    Nom = "Aspirine 500mg",
                    Description = "Comprimés d'aspirine pour la douleur",
                    PrixVente = 150.00m,
                    SeuilAlerte = 50,
                    Actif = true,
                    CategorieId = categories[0].Id
                },
                new Medicament
                {
                    Reference = "AMOX002",
                    Nom = "Amoxicilline 500mg",
                    Description = "Antibiotique à large spectre",
                    PrixVente = 350.00m,
                    SeuilAlerte = 30,
                    Actif = true,
                    CategorieId = categories[1].Id
                },
                new Medicament
                {
                    Reference = "HIST003",
                    Nom = "Cétirizine 10mg",
                    Description = "Antihistaminique pour les allergies",
                    PrixVente = 200.00m,
                    SeuilAlerte = 25,
                    Actif = true,
                    CategorieId = categories[2].Id
                },
                new Medicament
                {
                    Reference = "VITC004",
                    Nom = "Vitamine C 1000mg",
                    Description = "Complément vitaminé",
                    PrixVente = 400.00m,
                    SeuilAlerte = 40,
                    Actif = true,
                    CategorieId = categories[3].Id
                }
            };
            _dbContext.Medicaments.AddRange(medicaments);
            await _dbContext.SaveChangesAsync();

            // Créer les lots
            var today = DateTime.Now;
            var lots = new List<Lot>
            {
                new Lot
                {
                    NumeroLot = "LOT001-2026",
                    DateReception = today.AddMonths(-6),
                    DatePeremption = today.AddMonths(6),
                    QuantiteInitiale = 100,
                    QuantiteDisponible = 85,
                    MedicamentId = medicaments[0].Id,
                    ApprovisionnementId = null
                },
                new Lot
                {
                    NumeroLot = "LOT002-2026",
                    DateReception = today.AddMonths(-3),
                    DatePeremption = today.AddMonths(3),
                    QuantiteInitiale = 50,
                    QuantiteDisponible = 15,
                    MedicamentId = medicaments[1].Id,
                    ApprovisionnementId = null
                },
                new Lot
                {
                    NumeroLot = "LOT003-2026",
                    DateReception = today.AddMonths(-2),
                    DatePeremption = today.AddMonths(10),
                    QuantiteInitiale = 75,
                    QuantiteDisponible = 72,
                    MedicamentId = medicaments[2].Id,
                    ApprovisionnementId = null
                },
                new Lot
                {
                    NumeroLot = "LOT004-2026",
                    DateReception = today.AddDays(-15),
                    DatePeremption = today.AddMonths(12),
                    QuantiteInitiale = 120,
                    QuantiteDisponible = 118,
                    MedicamentId = medicaments[3].Id,
                    ApprovisionnementId = null
                }
            };
            _dbContext.Lots.AddRange(lots);
            await _dbContext.SaveChangesAsync();

            _logger.LogInformation("Base de données initialisée avec succès");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors de l'initialisation de la base de données");
        }
    }
}
