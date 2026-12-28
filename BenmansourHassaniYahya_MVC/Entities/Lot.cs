using System.ComponentModel.DataAnnotations;

namespace BenmansourHassaniYahya_MVC.Entities;

public class Lot
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string NumeroLot { get; set; } = string.Empty;

    [Required]
    public DateTime DateReception { get; set; }

    [Required]
    public DateTime DatePeremption { get; set; }

    [Range(0, int.MaxValue)]
    public int QuantiteInitiale { get; set; }

    [Range(0, int.MaxValue)]
    public int QuantiteDisponible { get; set; }

    [Range(0, 10000000)]
    public decimal PrixAchatUnitaire { get; set; }

    public int MedicamentId { get; set; }
    public Medicament Medicament { get; set; } = null!;

    public int? ApprovisionnementId { get; set; }
    public Approvisionnement? Approvisionnement { get; set; }

    public ICollection<DetailVente> DetailsVente { get; set; } = new List<DetailVente>();
    public ICollection<MouvementStock> MouvementsStock { get; set; } = new List<MouvementStock>();
}
