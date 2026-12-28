using System.ComponentModel.DataAnnotations;

namespace BenmansourHassaniYahya_MVC.Entities;

public class Categorie
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string Libelle { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Description { get; set; }

    public ICollection<Medicament> Medicaments { get; set; } = new List<Medicament>();
}
