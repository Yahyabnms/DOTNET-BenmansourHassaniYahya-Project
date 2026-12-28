using System.ComponentModel.DataAnnotations;

namespace BenmansourHassaniYahya_MVC.Entities;

public class ParametreSysteme
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string Cle { get; set; } = string.Empty;

    [Required, StringLength(500)]
    public string Valeur { get; set; } = string.Empty;
}
