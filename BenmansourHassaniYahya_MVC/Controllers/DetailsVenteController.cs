using BenmansourHassaniYahya_MVC.Data;
using BenmansourHassaniYahya_MVC.Models;

namespace BenmansourHassaniYahya_MVC.Controllers;

public sealed class DetailsVenteController(ApplicationDbContext dbContext) : CrudController<DetailVente>(dbContext)
{
    protected override string EntityName => "Détails des ventes";
}
