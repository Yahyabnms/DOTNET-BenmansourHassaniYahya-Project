using System.ComponentModel.DataAnnotations;

namespace BenmansourHassaniYahya_MVC.Entities;

public class Fournisseur
{
    public int Id { get; set; }

    [Required, StringLength(150)]
    public string Nom { get; set; } = string.Empty;

    [StringLength(50)]
    public string? Telephone { get; set; }

    [EmailAddress, StringLength(255)]
    public string? Email { get; set; }

    [StringLength(500)]
    public string? Adresse { get; set; }

    [StringLength(100)]
    public string? Contact { get; set; }

    public ICollection<Approvisionnement> Approvisionnements { get; set; } = new List<Approvisionnement>();
    public ICollection<Medicament> Medicaments { get; set; } = new List<Medicament>();
}
