using BenmansourHassaniYahya_MVC.Data;
using BenmansourHassaniYahya_MVC.Entities;

namespace BenmansourHassaniYahya_MVC.Controllers;

public sealed class ApprovisionnementsController(ApplicationDbContext dbContext) : CrudController<Approvisionnement>(dbContext)
{
    protected override string EntityName => "Approvisionnements";
}
