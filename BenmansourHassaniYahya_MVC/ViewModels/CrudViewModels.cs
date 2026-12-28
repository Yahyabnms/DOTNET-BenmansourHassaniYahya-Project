using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Reflection;

namespace BenmansourHassaniYahya_MVC.ViewModels;

public sealed record CrudFieldViewModel(
    string Name,
    string Label,
    string InputType,
    string? Value,
    string DisplayValue,
    bool IsRequired,
    bool IsChecked = false,
    bool IsSensitive = false);

public sealed record CrudRecordViewModel(string Id, IReadOnlyList<CrudFieldViewModel> Fields);

public sealed record CrudIndexViewModel(
    string Title,
    string ControllerName,
    IReadOnlyList<CrudRecordViewModel> Records);

public sealed record CrudFormViewModel(
    string Title,
    string ControllerName,
    string ActionName,
    IReadOnlyList<CrudFieldViewModel> Fields);

public static class CrudViewModelFactory
{
    public static IReadOnlyList<CrudFieldViewModel> CreateFields(object entity, bool forForm, bool isCreate = false, bool includeKey = false)
    {
        return CreateFieldsForType(entity, entity.GetType(), forForm, isCreate, includeKey);
    }

    private static IReadOnlyList<CrudFieldViewModel> CreateFieldsForType(object entity, Type entityType, bool forForm, bool isCreate, bool includeKey)
    {
        return entityType
            .GetProperties(BindingFlags.Instance | BindingFlags.Public)
            .Where(property => property.CanRead && IsScalar(property.PropertyType))
            .Where(property => !forForm || property.CanWrite)
            .Where(property => property.Name != "Id" || (forForm && !isCreate) || includeKey)
            .Where(property => property.Name != "MotDePasseHash" || forForm)
            .Select(property => CreateField(property, entity, forForm, isCreate))
            .Where(field => field is not null)
            .Cast<CrudFieldViewModel>()
            .ToList();
    }

    public static string GetId(object entity)
    {
        var id = entity.GetType().GetProperty("Id", BindingFlags.Instance | BindingFlags.Public);
        return id?.GetValue(entity)?.ToString() ?? string.Empty;
    }

    private static CrudFieldViewModel? CreateField(PropertyInfo property, object entity, bool forForm, bool isCreate)
    {
        var isSensitive = property.Name == "MotDePasseHash";
        var value = property.GetValue(entity);
        var type = Nullable.GetUnderlyingType(property.PropertyType) ?? property.PropertyType;
        var isKey = property.Name == "Id";
        var inputType = GetInputType(property, type, isKey, isSensitive);
        var inputValue = isSensitive ? string.Empty : FormatInputValue(value, type);
        var displayValue = isSensitive ? string.Empty : FormatDisplayValue(value, type);
        var label = isSensitive
            ? isCreate ? "Mot de passe" : "Nouveau mot de passe (laisser vide pour conserver)"
            : SplitName(property.Name);

        return new CrudFieldViewModel(
            property.Name,
            label,
            inputType,
            inputValue,
            displayValue,
            property.GetCustomAttribute<RequiredAttribute>() is not null,
            value is true,
            isSensitive);
    }

    private static bool IsScalar(Type type)
    {
        type = Nullable.GetUnderlyingType(type) ?? type;
        return type.IsPrimitive
            || type.IsEnum
            || type == typeof(string)
            || type == typeof(decimal)
            || type == typeof(DateTime)
            || type == typeof(DateOnly)
            || type == typeof(TimeOnly)
            || type == typeof(Guid);
    }

    private static string GetInputType(PropertyInfo property, Type type, bool isKey, bool isSensitive)
    {
        if (isKey)
        {
            return "hidden";
        }

        if (isSensitive)
        {
            return "password";
        }

        if (property.GetCustomAttribute<EmailAddressAttribute>() is not null)
        {
            return "email";
        }

        if (type == typeof(bool))
        {
            return "checkbox";
        }

        if (type == typeof(DateTime))
        {
            return "datetime-local";
        }

        if (type == typeof(DateOnly))
        {
            return "date";
        }

        if (type == typeof(TimeOnly))
        {
            return "time";
        }

        if (type == typeof(int) || type == typeof(long) || type == typeof(short) || type == typeof(decimal) || type == typeof(double) || type == typeof(float))
        {
            return "number";
        }

        return "text";
    }

    private static string? FormatInputValue(object? value, Type type)
    {
        if (value is null)
        {
            return null;
        }

        return type switch
        {
            var t when t == typeof(DateTime) => ((DateTime)value).ToString("yyyy-MM-ddTHH:mm", CultureInfo.InvariantCulture),
            var t when t == typeof(DateOnly) => ((DateOnly)value).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            var t when t == typeof(TimeOnly) => ((TimeOnly)value).ToString("HH:mm", CultureInfo.InvariantCulture),
            _ => Convert.ToString(value, CultureInfo.InvariantCulture)
        };
    }

    private static string FormatDisplayValue(object? value, Type type)
    {
        if (value is null)
        {
            return string.Empty;
        }

        return type switch
        {
            var t when t == typeof(bool) => (bool)value ? "Oui" : "Non",
            var t when t == typeof(DateTime) => ((DateTime)value).ToString("g", CultureInfo.CurrentCulture),
            var t when t == typeof(DateOnly) => ((DateOnly)value).ToString("d", CultureInfo.CurrentCulture),
            var t when t == typeof(TimeOnly) => ((TimeOnly)value).ToString("t", CultureInfo.CurrentCulture),
            _ => Convert.ToString(value, CultureInfo.CurrentCulture) ?? string.Empty
        };
    }

    private static string SplitName(string name)
    {
        return string.Concat(name.Select((character, index) =>
            index > 0 && char.IsUpper(character) ? $" {character}" : character.ToString()));
    }
}
