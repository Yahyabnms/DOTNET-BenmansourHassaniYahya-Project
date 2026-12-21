using BenmansourHassaniYahya_MVC.Data;
using BenmansourHassaniYahya_MVC.Models;

namespace BenmansourHassaniYahya_MVC.Controllers;

public sealed class FournisseursController(ApplicationDbContext dbContext) : CrudController<Fournisseur>(dbContext)
{
    protected override string EntityName => "Fournisseurs";
}
