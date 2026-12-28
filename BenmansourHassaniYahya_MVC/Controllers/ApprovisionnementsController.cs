using BenmansourHassaniYahya_MVC.Data;
using BenmansourHassaniYahya_MVC.Entities;

namespace BenmansourHassaniYahya_MVC.Controllers;

public sealed class ApprovisionnementsController : CrudController
{
    private readonly ApplicationDbContext dbContext;

    public ApprovisionnementsController(ApplicationDbContext dbContext) : base(dbContext)
    {
        this.dbContext = dbContext;
    }

    protected override string EntityName => "Approvisionnements";
    protected override Type EntityType => typeof(Approvisionnement);
    protected override IQueryable EntitySet => dbContext.Approvisionnements;
}
