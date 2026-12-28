using BenmansourHassaniYahya_MVC.Data;
using BenmansourHassaniYahya_MVC.Entities;
using Microsoft.AspNetCore.Identity;

namespace BenmansourHassaniYahya_MVC.Controllers;

public sealed class UtilisateursController(ApplicationDbContext dbContext) : CrudController<Utilisateur>(dbContext)
{
    private readonly PasswordHasher<Utilisateur> _passwordHasher = new();

    protected override string EntityName => "Utilisateurs";

    protected override void PrepareForCreate(Utilisateur entity)
    {
        if (string.IsNullOrWhiteSpace(entity.MotDePasseHash))
        {
            ModelState.AddModelError(nameof(Utilisateur.MotDePasseHash), "Le mot de passe est obligatoire.");
            return;
        }

        entity.MotDePasseHash = _passwordHasher.HashPassword(entity, entity.MotDePasseHash);
    }

    protected override void PrepareForEdit(Utilisateur submittedEntity, Utilisateur existingEntity)
    {
        submittedEntity.MotDePasseHash = string.IsNullOrWhiteSpace(submittedEntity.MotDePasseHash)
            ? existingEntity.MotDePasseHash
            : _passwordHasher.HashPassword(submittedEntity, submittedEntity.MotDePasseHash);
    }
}
