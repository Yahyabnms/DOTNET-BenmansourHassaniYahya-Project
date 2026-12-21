using BenmansourHassaniYahya_MVC.Data;
using BenmansourHassaniYahya_MVC.Models;

namespace BenmansourHassaniYahya_MVC.Controllers;

public sealed class MedicamentsController(ApplicationDbContext dbContext) : CrudController<Medicament>(dbContext)
{
    protected override string EntityName => "Médicaments";
}
