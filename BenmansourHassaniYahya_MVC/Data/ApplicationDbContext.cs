using BenmansourHassaniYahya_MVC.Models;
using Microsoft.EntityFrameworkCore;

namespace BenmansourHassaniYahya_MVC.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Utilisateur> Utilisateurs => Set<Utilisateur>();
    public DbSet<Categorie> Categories => Set<Categorie>();
    public DbSet<Medicament> Medicaments => Set<Medicament>();
    public DbSet<Fournisseur> Fournisseurs => Set<Fournisseur>();
    public DbSet<Lot> Lots => Set<Lot>();
    public DbSet<Vente> Ventes => Set<Vente>();
    public DbSet<DetailVente> DetailsVente => Set<DetailVente>();
    public DbSet<MouvementStock> MouvementsStock => Set<MouvementStock>();
    public DbSet<Approvisionnement> Approvisionnements => Set<Approvisionnement>();
    public DbSet<ParametreSysteme> ParametresSysteme => Set<ParametreSysteme>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Utilisateur>(entity =>
        {
            entity.HasIndex(e => e.Email).IsUnique();
        });

        modelBuilder.Entity<Categorie>(entity =>
        {
            entity.HasIndex(e => e.Libelle).IsUnique();
        });

        modelBuilder.Entity<Medicament>(entity =>
        {
            entity.HasIndex(e => e.Reference).IsUnique();
            entity.HasOne(e => e.Categorie)
                .WithMany(e => e.Medicaments)
                .HasForeignKey(e => e.CategorieId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Fournisseur>(entity =>
        {
            entity.HasIndex(e => e.Nom);
        });

        modelBuilder.Entity<Lot>(entity =>
        {
            entity.HasIndex(e => new { e.MedicamentId, e.NumeroLot }).IsUnique();
            entity.HasOne(e => e.Medicament)
                .WithMany(e => e.Lots)
                .HasForeignKey(e => e.MedicamentId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.Approvisionnement)
                .WithMany(e => e.Lots)
                .HasForeignKey(e => e.ApprovisionnementId)
                .OnDelete(DeleteBehavior.SetNull);
            entity.ToTable(t => t.HasCheckConstraint("CK_Lot_QuantitesPositives",
                "[QuantiteInitiale] >= 0 AND [QuantiteDisponible] >= 0"));
        });

        modelBuilder.Entity<Vente>(entity =>
        {
            entity.HasIndex(e => e.NumeroVente).IsUnique();
            entity.HasOne(e => e.Utilisateur)
                .WithMany(e => e.Ventes)
                .HasForeignKey(e => e.UtilisateurId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.ToTable(t => t.HasCheckConstraint("CK_Vente_RemisePositive", "[Remise] >= 0"));
        });

        modelBuilder.Entity<DetailVente>(entity =>
        {
            entity.HasIndex(e => new { e.VenteId, e.LotId }).IsUnique();
            entity.HasOne(e => e.Vente)
                .WithMany(e => e.DetailsVente)
                .HasForeignKey(e => e.VenteId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.Lot)
                .WithMany(e => e.DetailsVente)
                .HasForeignKey(e => e.LotId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.ToTable(t => t.HasCheckConstraint("CK_DetailVente_QuantitePositive", "[Quantite] > 0"));
        });

        modelBuilder.Entity<MouvementStock>(entity =>
        {
            entity.HasOne(e => e.Lot)
                .WithMany(e => e.MouvementsStock)
                .HasForeignKey(e => e.LotId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.Utilisateur)
                .WithMany(e => e.MouvementsStock)
                .HasForeignKey(e => e.UtilisateurId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.ToTable(t => t.HasCheckConstraint("CK_MouvementStock_Type", "[Type] IN ('ENTREE','VENTE','CORRECTION','RETOUR')"));
        });

        modelBuilder.Entity<Approvisionnement>(entity =>
        {
            entity.HasIndex(e => e.ReferenceDocument).IsUnique();
            entity.HasOne(e => e.Fournisseur)
                .WithMany(e => e.Approvisionnements)
                .HasForeignKey(e => e.FournisseurId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<ParametreSysteme>(entity =>
        {
            entity.HasIndex(e => e.Cle).IsUnique();
        });
    }
}
