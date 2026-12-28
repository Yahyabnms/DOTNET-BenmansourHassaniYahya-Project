using System.ComponentModel.DataAnnotations;

namespace BenmansourHassaniYahya_MVC.Entities;

public class MouvementStock
{
    public int Id { get; set; }

    public int LotId { get; set; }
    public Lot Lot { get; set; } = null!;

    [Required, StringLength(30)]
    public string Type { get; set; } = string.Empty;

    [Range(-int.MaxValue, int.MaxValue)]
    public int Quantite { get; set; }

    public DateTime Date { get; set; } = DateTime.UtcNow;

    [StringLength(500)]
    public string? Motif { get; set; }

    public int UtilisateurId { get; set; }
    public Utilisateur Utilisateur { get; set; } = null!;

    public int? VenteId { get; set; }
    public Vente? Vente { get; set; }
}
