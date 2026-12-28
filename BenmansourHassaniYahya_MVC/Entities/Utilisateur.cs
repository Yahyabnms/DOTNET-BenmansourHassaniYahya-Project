using System.ComponentModel.DataAnnotations;

namespace BenmansourHassaniYahya_MVC.Entities;

public class Utilisateur
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string Nom { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string Prenom { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(255)]
    public string Email { get; set; } = string.Empty;

    [Required, StringLength(512)]
    public string MotDePasseHash { get; set; } = string.Empty;

    [Required, StringLength(20)]
    public string Role { get; set; } = string.Empty;

    public bool Actif { get; set; } = true;

    public ICollection<Vente> Ventes { get; set; } = new List<Vente>();
    public ICollection<MouvementStock> MouvementsStock { get; set; } = new List<MouvementStock>();
}
