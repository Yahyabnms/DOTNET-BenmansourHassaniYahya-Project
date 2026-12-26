using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace BenmansourHassaniYahya_MVC.ViewModels;

public class SettingsPageViewModel
{
    public PharmacySettingsViewModel Pharmacy { get; set; } = new();
    public StockSettingsViewModel Stock { get; set; } = new();
    public SalesSettingsViewModel Sales { get; set; } = new();
    public AppearanceSettingsViewModel Appearance { get; set; } = new();
    public SecuritySettingsViewModel Security { get; set; } = new();
    public IReadOnlyList<ManagedUserViewModel> Users { get; set; } = Array.Empty<ManagedUserViewModel>();
    public IReadOnlyList<LoginHistoryViewModel> LoginHistory { get; set; } = Array.Empty<LoginHistoryViewModel>();
}

public class PharmacySettingsViewModel
{
    [Required, StringLength(150)] public string Name { get; set; } = "Pharma Manager";
    [StringLength(500)] public string? Address { get; set; }
    [Phone, StringLength(50)] public string? Phone { get; set; }
    [EmailAddress, StringLength(255)] public string? Email { get; set; }
    public string? LogoPath { get; set; }
    public IFormFile? LogoFile { get; set; }
}

public class StockSettingsViewModel
{
    [Range(0, 1000000)] public int MinimumThreshold { get; set; } = 10;
    public bool EnableOutOfStockAlerts { get; set; } = true;
    [Range(1, 365)] public int ExpiryAlertDays { get; set; } = 30;
}

public class SalesSettingsViewModel
{
    [Required, StringLength(10)] public string Currency { get; set; } = "MAD";
    [Required, StringLength(100)] public string PaymentModes { get; set; } = "Espèces,Carte bancaire,Chèque,Assurance";
    [Required, StringLength(30)] public string InvoicePrefix { get; set; } = "V";
    [Range(1, 10)] public int InvoiceNumberLength { get; set; } = 4;
}

public class AppearanceSettingsViewModel
{
    [Required, RegularExpression("^#[0-9A-Fa-f]{6}$")] public string PrimaryColor { get; set; } = "#1769aa";
    [Required, RegularExpression("^#[0-9A-Fa-f]{6}$")] public string AccentColor { get; set; } = "#27a8ce";
    public bool CompactSidebar { get; set; }
}

public class SecuritySettingsViewModel
{
    [Range(1, 24)] public int SessionDurationHours { get; set; } = 8;
    [DataType(DataType.Password)] public string CurrentPassword { get; set; } = string.Empty;
    [StringLength(100, MinimumLength = 8), DataType(DataType.Password)] public string NewPassword { get; set; } = string.Empty;
    [Compare(nameof(NewPassword)), DataType(DataType.Password)] public string ConfirmPassword { get; set; } = string.Empty;
}

public class ManagedUserViewModel
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public bool Active { get; set; }
}

public class CreateManagedUserViewModel
{
    [Required, StringLength(100)] public string Nom { get; set; } = string.Empty;
    [Required, StringLength(100)] public string Prenom { get; set; } = string.Empty;
    [Required, EmailAddress, StringLength(255)] public string Email { get; set; } = string.Empty;
    [Required, StringLength(100, MinimumLength = 8), DataType(DataType.Password)] public string Password { get; set; } = string.Empty;
    [Required] public string Role { get; set; } = string.Empty;
}

public class LoginHistoryViewModel
{
    public string Email { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public bool Succeeded { get; set; }
    public string? IpAddress { get; set; }
}
