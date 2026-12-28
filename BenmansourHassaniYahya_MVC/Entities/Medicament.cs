using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BenmansourHassaniYahya_MVC.Entities;

public class Medicament
{
    public int Id { get; set; }

    [Required, StringLength(50)]
    public string Reference { get; set; } = string.Empty;

    [Required, StringLength(150)]
    public string Nom { get; set; } = string.Empty;

    [StringLength(1000)]
    public string? Description { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    [Range(typeof(decimal), "0", "999999999")]
    public decimal PrixAchat { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    [Range(typeof(decimal), "0", "999999999")]
    public decimal PrixVente { get; set; }

    [Range(0, int.MaxValue)]
    public int SeuilAlerte { get; set; }

    public bool Actif { get; set; } = true;

    public int CategorieId { get; set; }
    public Categorie Categorie { get; set; } = null!;

    public int? FournisseurId { get; set; }
    public Fournisseur? Fournisseur { get; set; }

    public ICollection<Lot> Lots { get; set; } = new List<Lot>();
}
