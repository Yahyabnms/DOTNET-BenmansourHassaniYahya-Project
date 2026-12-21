using BenmansourHassaniYahya_MVC.Data;
using BenmansourHassaniYahya_MVC.Models;

namespace BenmansourHassaniYahya_MVC.Controllers;

public sealed class CategoriesController(ApplicationDbContext dbContext) : CrudController<Categorie>(dbContext)
{
    protected override string EntityName => "Catégories";
}
