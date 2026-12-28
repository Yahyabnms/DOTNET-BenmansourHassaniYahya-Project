using BenmansourHassaniYahya_MVC.Data;
using BenmansourHassaniYahya_MVC.Entities;
using Microsoft.AspNetCore.Identity;

namespace BenmansourHassaniYahya_MVC.Controllers;

public sealed class UtilisateursController : CrudController
{
    private readonly ApplicationDbContext dbContext;
    private readonly PasswordHasher<Utilisateur> _passwordHasher = new();

    public UtilisateursController(ApplicationDbContext dbContext) : base(dbContext)
    {
        this.dbContext = dbContext;
    }

    protected override string EntityName => "Utilisateurs";
    protected override Type EntityType => typeof(Utilisateur);
    protected override IQueryable EntitySet => dbContext.Utilisateurs;

    protected override void PrepareForCreate(object value)
    {
        var entity = (Utilisateur)value;
        if (string.IsNullOrWhiteSpace(entity.MotDePasseHash))
        {
            ModelState.AddModelError(nameof(Utilisateur.MotDePasseHash), "Le mot de passe est obligatoire.");
            return;
        }

        entity.MotDePasseHash = _passwordHasher.HashPassword(entity, entity.MotDePasseHash);
    }

    protected override void PrepareForEdit(object submittedValue, object existingValue)
    {
        var submittedEntity = (Utilisateur)submittedValue;
        var existingEntity = (Utilisateur)existingValue;
        submittedEntity.MotDePasseHash = string.IsNullOrWhiteSpace(submittedEntity.MotDePasseHash)
            ? existingEntity.MotDePasseHash
            : _passwordHasher.HashPassword(submittedEntity, submittedEntity.MotDePasseHash);
    }
}
