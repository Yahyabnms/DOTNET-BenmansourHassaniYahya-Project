using System.ComponentModel.DataAnnotations;

namespace BenmansourHassaniYahya_MVC.Entities;

public class NotificationUtilisateur
{
    public int Id { get; set; }

    public int UtilisateurId { get; set; }

    [Required, StringLength(160)]
    public string Cle { get; set; } = string.Empty;

    [Required, StringLength(40)]
    public string Type { get; set; } = string.Empty;

    [Required, StringLength(150)]
    public string Titre { get; set; } = string.Empty;

    [Required, StringLength(500)]
    public string Message { get; set; } = string.Empty;

    [Required, StringLength(500)]
    public string Url { get; set; } = string.Empty;

    public DateTime CreeLe { get; set; } = DateTime.UtcNow;

    public bool Lue { get; set; }

    public DateTime? LueLe { get; set; }

    public bool Active { get; set; } = true;
}
