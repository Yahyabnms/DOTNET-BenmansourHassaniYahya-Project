using BenmansourHassaniYahya_MVC.Data;
using BenmansourHassaniYahya_MVC.Entities;

namespace BenmansourHassaniYahya_MVC.Controllers;

public sealed class LotsController : CrudController
{
    private readonly ApplicationDbContext dbContext;

    public LotsController(ApplicationDbContext dbContext) : base(dbContext)
    {
        this.dbContext = dbContext;
    }

    protected override string EntityName => "Lots";
    protected override Type EntityType => typeof(Lot);
    protected override IQueryable EntitySet => dbContext.Lots;
}
