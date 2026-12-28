using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BenmansourHassaniYahya_MVC.Entities;

public class DetailVente
{
    public int Id { get; set; }

    public int VenteId { get; set; }
    public Vente Vente { get; set; } = null!;

    public int LotId { get; set; }
    public Lot Lot { get; set; } = null!;

    [Range(1, int.MaxValue)]
    public int Quantite { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal PrixUnitaire { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal SousTotal { get; set; }
}
