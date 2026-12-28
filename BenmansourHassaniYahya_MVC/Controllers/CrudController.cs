using BenmansourHassaniYahya_MVC.Data;
using BenmansourHassaniYahya_MVC.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace BenmansourHassaniYahya_MVC.Controllers;

public abstract class CrudController : Controller
{
    private const string IndexViewPath = "~/Views/Shared/Crud/Index.cshtml";
    private const string FormViewPath = "~/Views/Shared/Crud/Form.cshtml";
    private const string DetailsViewPath = "~/Views/Shared/Crud/Details.cshtml";
    private const string DeleteViewPath = "~/Views/Shared/Crud/Delete.cshtml";
    private readonly ApplicationDbContext _dbContext;

    protected CrudController(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    protected abstract string EntityName { get; }
    protected abstract Type EntityType { get; }
    protected abstract IQueryable EntitySet { get; }

    public async Task<IActionResult> Index()
    {
        var records = await EntitySet.Cast<object>().ToListAsync();
        var rows = records.Select(entity => new CrudRecordViewModel(
            CrudViewModelFactory.GetId(entity),
            CrudViewModelFactory.CreateFields(entity, forForm: false))).ToList();

        return View(IndexViewPath, new CrudIndexViewModel(EntityName, ControllerName, rows));
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var entity = await _dbContext.FindAsync(EntityType, id.Value);
        return entity is null
            ? NotFound()
            : View(DetailsViewPath, new CrudFormViewModel(EntityName, ControllerName, string.Empty,
                CrudViewModelFactory.CreateFields(entity, forForm: false, includeKey: true)));
    }

    public IActionResult Create()
    {
        return View(FormViewPath, BuildForm(CreateEntity(), nameof(Create), isCreate: true));
    }

    [HttpPost]
    [ActionName("Create")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateSubmitted()
    {
        var entity = CreateEntity();
        if (!await TryUpdateModelAsync(entity, EntityType, string.Empty))
        {
            return View(FormViewPath, BuildForm(entity, nameof(Create), isCreate: true));
        }

        PrepareForCreate(entity);
        if (!ModelState.IsValid)
        {
            return View(FormViewPath, BuildForm(entity, nameof(Create), isCreate: true));
        }

        var cleanEntity = CreateEntity();
        _dbContext.Entry(cleanEntity).CurrentValues.SetValues(entity);
        ResetGeneratedKey(cleanEntity);
        _dbContext.Add(cleanEntity);
        await _dbContext.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var entity = await _dbContext.FindAsync(EntityType, id.Value);
        return entity is null
            ? NotFound()
            : View(FormViewPath, BuildForm(entity, nameof(Edit), isCreate: false));
    }

    [HttpPost]
    [ActionName("Edit")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditSubmitted(int id)
    {
        var existingEntity = await _dbContext.FindAsync(EntityType, id);
        if (existingEntity is null)
        {
            return NotFound();
        }

        var entity = CreateEntity();
        if (!await TryUpdateModelAsync(entity, EntityType, string.Empty))
        {
            return View(FormViewPath, BuildForm(entity, nameof(Edit), isCreate: false));
        }

        PrepareForEdit(entity, existingEntity);
        if (!ModelState.IsValid)
        {
            return View(FormViewPath, BuildForm(entity, nameof(Edit), isCreate: false));
        }

        var entry = _dbContext.Entry(existingEntity);
        var keyProperties = entry.Metadata.FindPrimaryKey()?.Properties ?? Array.Empty<IProperty>();
        var keyValues = keyProperties.ToDictionary(
            property => property.Name,
            property => entry.Property(property.Name).CurrentValue);

        entry.CurrentValues.SetValues(entity);
        foreach (var key in keyValues)
        {
            entry.Property(key.Key).CurrentValue = key.Value;
        }

        await _dbContext.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var entity = await _dbContext.FindAsync(EntityType, id.Value);
        return entity is null
            ? NotFound()
            : View(DeleteViewPath, new CrudFormViewModel(EntityName, ControllerName, string.Empty,
                CrudViewModelFactory.CreateFields(entity, forForm: false, includeKey: true)));
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var entity = await _dbContext.FindAsync(EntityType, id);
        if (entity is null)
        {
            return NotFound();
        }

        _dbContext.Remove(entity);
        try
        {
            await _dbContext.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError(string.Empty,
                $"Impossible de supprimer cet élément : il est peut-être encore utilisé par d'autres données.");
            return View(DeleteViewPath, new CrudFormViewModel(EntityName, ControllerName, string.Empty,
                CrudViewModelFactory.CreateFields(entity, forForm: false, includeKey: true)));
        }

        return RedirectToAction(nameof(Index));
    }

    protected virtual object CreateEntity()
    {
        return Activator.CreateInstance(EntityType)
            ?? throw new InvalidOperationException($"Impossible de créer une instance de {EntityType.Name}.");
    }

    protected virtual void PrepareForCreate(object entity)
    {
    }

    protected virtual void PrepareForEdit(object submittedEntity, object existingEntity)
    {
    }

    private void ResetGeneratedKey(object entity)
    {
        var key = _dbContext.Model.FindEntityType(EntityType)?.FindPrimaryKey()?.Properties
            .SingleOrDefault(property => property.ValueGenerated == Microsoft.EntityFrameworkCore.Metadata.ValueGenerated.OnAdd);
        if (key?.PropertyInfo is not null && key.ClrType.IsValueType)
        {
            key.PropertyInfo.SetValue(entity, Activator.CreateInstance(key.ClrType));
        }
    }

    private CrudFormViewModel BuildForm(object entity, string actionName, bool isCreate)
    {
        var fields = CrudViewModelFactory.CreateFields(entity, forForm: true, isCreate: isCreate);
        var fieldsWithPostedValues = fields.Select(field =>
        {
            if (ModelState.TryGetValue(field.Name, out var value) && value.AttemptedValue is not null && !field.IsSensitive)
            {
                return field with { Value = value.AttemptedValue };
            }

            return field;
        }).ToList();

        return new CrudFormViewModel(
            $"{(isCreate ? "Créer" : "Modifier")} - {EntityName}",
            ControllerName,
            actionName,
            fieldsWithPostedValues);
    }

    private string ControllerName => GetType().Name.Replace("Controller", string.Empty, StringComparison.Ordinal);
}
