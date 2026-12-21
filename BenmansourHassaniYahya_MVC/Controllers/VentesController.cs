using BenmansourHassaniYahya_MVC.Data;
using BenmansourHassaniYahya_MVC.Models;

namespace BenmansourHassaniYahya_MVC.Controllers;

public sealed class VentesController(ApplicationDbContext dbContext) : CrudController<Vente>(dbContext)
{
    protected override string EntityName => "Ventes";
}
