using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace BenmansourHassaniYahya_MVC.ViewModels;

public class MedicamentFormViewModel
{
    public int Id { get; set; }

    [Required, StringLength(150)]
    [Display(Name = "Nom")]
    public string Nom { get; set; } = string.Empty;

    [Required, StringLength(50)]
    [Display(Name = "Code-barres")]
    public string CodeBarres { get; set; } = string.Empty;

    [StringLength(1000)]
    [Display(Name = "Description")]
    public string? Description { get; set; }

    [Required, Display(Name = "Catégorie")]
    public int? CategorieId { get; set; }

    [Display(Name = "Fournisseur")]
    public int? FournisseurId { get; set; }

    [Range(typeof(decimal), "0", "999999999")]
    [Display(Name = "Prix d'achat")]
    public decimal PrixAchat { get; set; }

    [Range(typeof(decimal), "0", "999999999")]
    [Display(Name = "Prix de vente")]
    public decimal PrixVente { get; set; }

    [Range(0, int.MaxValue)]
    [Display(Name = "Seuil d'alerte")]
    public int SeuilAlerte { get; set; }

    [Range(0, int.MaxValue)]
    [Display(Name = "Quantité initiale")]
    public int QuantiteInitiale { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Date d'expiration du lot initial")]
    public DateTime? DatePeremption { get; set; }

    public IReadOnlyList<SelectListItem> Categories { get; set; } = Array.Empty<SelectListItem>();
    public IReadOnlyList<SelectListItem> Fournisseurs { get; set; } = Array.Empty<SelectListItem>();
}

public class MedicamentListItemViewModel
{
    public int Id { get; set; }
    public string Nom { get; set; } = string.Empty;
    public string CodeBarres { get; set; } = string.Empty;
    public string Categorie { get; set; } = string.Empty;
    public string? Fournisseur { get; set; }
    public decimal PrixVente { get; set; }
    public int QuantiteDisponible { get; set; }
    public int SeuilAlerte { get; set; }
    public DateTime? DatePeremptionProche { get; set; }
    public bool Actif { get; set; }
}

public class MedicamentDetailsViewModel : MedicamentListItemViewModel
{
    public int CategorieId { get; set; }
    public string? Description { get; set;}
    public decimal PrixAchat { get; set; }
    public IReadOnlyList<LotDetailsViewModel> Lots { get; set; } = Array.Empty<LotDetailsViewModel>();
}

public class LotDetailsViewModel
{
    public string NumeroLot { get; set; } = string.Empty;
    public DateTime DatePeremption { get; set; }
    public int QuantiteDisponible { get; set; }
}
