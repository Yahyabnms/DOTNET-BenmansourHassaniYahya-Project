using BenmansourHassaniYahya_MVC.Data;
using BenmansourHassaniYahya_MVC.Entities;

namespace BenmansourHassaniYahya_MVC.Controllers;

public sealed class MouvementsStockController(ApplicationDbContext dbContext) : CrudController<MouvementStock>(dbContext)
{
    protected override string EntityName => "Mouvements de stock";
}
