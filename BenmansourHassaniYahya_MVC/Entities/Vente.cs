using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BenmansourHassaniYahya_MVC.Entities;

public class Vente
{
    public int Id { get; set; }

    [Required, StringLength(50)]
    public string NumeroVente { get; set; } = string.Empty;

    public DateTime DateVente { get; set; } = DateTime.UtcNow;

    [Column(TypeName = "decimal(18,2)")]
    public decimal SousTotal { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    [Range(typeof(decimal), "0", "999999999")]
    public decimal Remise { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal Total { get; set; }

    [Required, StringLength(30)]
    public string ModePaiement { get; set; } = "Espèces";

    public int UtilisateurId { get; set; }
    public Utilisateur Utilisateur { get; set; } = null!;

    public ICollection<DetailVente> DetailsVente { get; set; } = new List<DetailVente>();
}
