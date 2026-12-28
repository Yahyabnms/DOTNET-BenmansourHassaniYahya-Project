using System.ComponentModel.DataAnnotations;

namespace BenmansourHassaniYahya_MVC.Entities;

public class HistoriqueConnexion
{
    public int Id { get; set; }

    [Required, EmailAddress, StringLength(255)]
    public string Email { get; set; } = string.Empty;

    public DateTime Date { get; set; } = DateTime.UtcNow;
    public bool Reussie { get; set; }

    [StringLength(64)]
    public string? AdresseIp { get; set; }
}
