using BenmansourHassaniYahya_MVC.Data;
using BenmansourHassaniYahya_MVC.Entities;

namespace BenmansourHassaniYahya_MVC.Controllers;

public sealed class ParametresSystemeController : CrudController
{
    private readonly ApplicationDbContext dbContext;

    public ParametresSystemeController(ApplicationDbContext dbContext) : base(dbContext)
    {
        this.dbContext = dbContext;
    }

    protected override string EntityName => "Paramètres système";
    protected override Type EntityType => typeof(ParametreSysteme);
    protected override IQueryable EntitySet => dbContext.ParametresSysteme;
}
