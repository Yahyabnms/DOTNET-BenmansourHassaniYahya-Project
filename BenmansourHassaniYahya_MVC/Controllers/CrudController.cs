using BenmansourHassaniYahya_MVC.Data;
using BenmansourHassaniYahya_MVC.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace BenmansourHassaniYahya_MVC.Controllers;

public abstract class CrudController<T> : Controller where T : class, new()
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

    public async Task<IActionResult> Index()
    {
        var records = await _dbContext.Set<T>().AsNoTracking().ToListAsync();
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

        var entity = await _dbContext.Set<T>().FindAsync(id.Value);
        return entity is null
            ? NotFound()
            : View(DetailsViewPath, new CrudFormViewModel(EntityName, ControllerName, string.Empty,
                CrudViewModelFactory.CreateFields(entity, forForm: false, includeKey: true)));
    }

    public IActionResult Create()
    {
        return View(FormViewPath, BuildForm(new T(), nameof(Create), isCreate: true));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(T entity)
    {
        PrepareForCreate(entity);
        if (!ModelState.IsValid)
        {
            return View(FormViewPath, BuildForm(entity, nameof(Create), isCreate: true));
        }

        var cleanEntity = new T();
        _dbContext.Entry(cleanEntity).CurrentValues.SetValues(entity);
        ResetGeneratedKey(cleanEntity);
        _dbContext.Set<T>().Add(cleanEntity);
        await _dbContext.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var entity = await _dbContext.Set<T>().FindAsync(id.Value);
        return entity is null
            ? NotFound()
            : View(FormViewPath, BuildForm(entity, nameof(Edit), isCreate: false));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, T entity)
    {
        var existingEntity = await _dbContext.Set<T>().FindAsync(id);
        if (existingEntity is null)
        {
            return NotFound();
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

        var entity = await _dbContext.Set<T>().FindAsync(id.Value);
        return entity is null
            ? NotFound()
            : View(DeleteViewPath, new CrudFormViewModel(EntityName, ControllerName, string.Empty,
                CrudViewModelFactory.CreateFields(entity, forForm: false, includeKey: true)));
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var entity = await _dbContext.Set<T>().FindAsync(id);
        if (entity is null)
        {
            return NotFound();
        }

        _dbContext.Set<T>().Remove(entity);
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

    protected virtual void PrepareForCreate(T entity)
    {
    }

    protected virtual void PrepareForEdit(T submittedEntity, T existingEntity)
    {
    }

    private void ResetGeneratedKey(T entity)
    {
        var key = _dbContext.Model.FindEntityType(typeof(T))?.FindPrimaryKey()?.Properties
            .SingleOrDefault(property => property.ValueGenerated == Microsoft.EntityFrameworkCore.Metadata.ValueGenerated.OnAdd);
        if (key?.PropertyInfo is not null && key.ClrType.IsValueType)
        {
            key.PropertyInfo.SetValue(entity, Activator.CreateInstance(key.ClrType));
        }
    }

    private CrudFormViewModel BuildForm(T entity, string actionName, bool isCreate)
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
