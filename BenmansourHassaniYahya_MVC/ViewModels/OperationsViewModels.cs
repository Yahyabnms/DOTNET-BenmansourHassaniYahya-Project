using System.ComponentModel.DataAnnotations;

namespace BenmansourHassaniYahya_MVC.ViewModels;

public class FournisseurFormViewModel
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
    public string? InformationsComplementaires { get; set; }
}

public class FournisseurListViewModel
{
    public int Id { get; set; }
    public string Nom { get; set; } = string.Empty;
    public string? Telephone { get; set; }
    public string? Email { get; set; }
    public string? Adresse { get; set; }
    public int NombreMedicaments { get; set; }
}

public class EntreeStockViewModel
{
    [Required]
    public int MedicamentId { get; set; }

    [Required, StringLength(100)]
    public string NumeroLot { get; set; } = string.Empty;

    [Required]
    public DateTime DatePeremption { get; set; } = DateTime.UtcNow.AddYears(1);

    [Range(1, int.MaxValue)]
    public int Quantite { get; set; }

    public int? FournisseurId { get; set; }

    [Range(0, 10000000)]
    public decimal? PrixAchatUnitaire { get; set; }

    [StringLength(100)]
    public string? ReferenceDocument { get; set; }

    [StringLength(500)]
    public string? Motif { get; set; }
}

public class SortieStockViewModel
{
    [Required]
    public int LotId { get; set; }

    [Range(1, int.MaxValue)]
    public int Quantite { get; set; }

    [Required, StringLength(500)]
    public string Motif { get; set; } = string.Empty;
}
