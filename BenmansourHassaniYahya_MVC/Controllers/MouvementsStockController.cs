using BenmansourHassaniYahya_MVC.Data;
using BenmansourHassaniYahya_MVC.Entities;

namespace BenmansourHassaniYahya_MVC.Controllers;

public sealed class MouvementsStockController : CrudController
{
    private readonly ApplicationDbContext dbContext;

    public MouvementsStockController(ApplicationDbContext dbContext) : base(dbContext)
    {
        this.dbContext = dbContext;
    }

    protected override string EntityName => "Mouvements de stock";
    protected override Type EntityType => typeof(MouvementStock);
    protected override IQueryable EntitySet => dbContext.MouvementsStock;
}
