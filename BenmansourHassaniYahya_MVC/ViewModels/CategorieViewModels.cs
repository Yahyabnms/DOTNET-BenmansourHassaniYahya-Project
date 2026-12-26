using System.ComponentModel.DataAnnotations;

namespace BenmansourHassaniYahya_MVC.ViewModels;

public class CategorieFormViewModel
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    [Display(Name = "Libellé")]
    public string Libelle { get; set; } = string.Empty;

    [StringLength(500)]
    [Display(Name = "Description")]
    public string? Description { get; set; }
}

public class CategorieListItemViewModel
{
    public int Id { get; set; }
    public string Libelle { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int NombreMedicaments { get; set; }
}

public class CategorieDetailsViewModel
{
    public int Id { get; set; }
    public string Libelle { get; set; } = string.Empty;
    public string? Description { get; set; }
    public IReadOnlyList<MedicamentListItemViewModel> Medicaments { get; set; } = Array.Empty<MedicamentListItemViewModel>();
}
