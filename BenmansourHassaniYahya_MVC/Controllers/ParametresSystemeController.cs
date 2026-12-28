using BenmansourHassaniYahya_MVC.Data;
using BenmansourHassaniYahya_MVC.Entities;

namespace BenmansourHassaniYahya_MVC.Controllers;

public sealed class ParametresSystemeController(ApplicationDbContext dbContext) : CrudController<ParametreSysteme>(dbContext)
{
    protected override string EntityName => "Paramètres système";
}
