using BenmansourHassaniYahya_MVC.Data;
using BenmansourHassaniYahya_MVC.Entities;

namespace BenmansourHassaniYahya_MVC.Controllers;

public sealed class LotsController(ApplicationDbContext dbContext) : CrudController<Lot>(dbContext)
{
    protected override string EntityName => "Lots";
}
