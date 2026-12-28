using BenmansourHassaniYahya_MVC.Data;
using BenmansourHassaniYahya_MVC.Entities;

namespace BenmansourHassaniYahya_MVC.Controllers;

public sealed class DetailsVenteController : CrudController
{
    private readonly ApplicationDbContext dbContext;

    public DetailsVenteController(ApplicationDbContext dbContext) : base(dbContext)
    {
        this.dbContext = dbContext;
    }

    protected override string EntityName => "Détails des ventes";
    protected override Type EntityType => typeof(DetailVente);
    protected override IQueryable EntitySet => dbContext.DetailsVente;
}
