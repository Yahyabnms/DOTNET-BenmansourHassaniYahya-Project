using System.ComponentModel.DataAnnotations;

namespace BenmansourHassaniYahya_MVC.Entities;

public class Approvisionnement
{
    public int Id { get; set; }

    public int FournisseurId { get; set; }
    public Fournisseur Fournisseur { get; set; } = null!;

    public DateTime Date { get; set; } = DateTime.UtcNow;

    [Required, StringLength(100)]
    public string ReferenceDocument { get; set; } = string.Empty;

    public ICollection<Lot> Lots { get; set; } = new List<Lot>();
}
