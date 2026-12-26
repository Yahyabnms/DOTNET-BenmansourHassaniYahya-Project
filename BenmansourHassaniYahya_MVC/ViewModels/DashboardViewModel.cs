namespace BenmansourHassaniYahya_MVC.ViewModels;

public class DashboardViewModel
{
    public bool CanViewReports { get; set; }
    public int TotalMedicaments { get; set; }
    public int TotalCategories { get; set; }
    public int TotalFournisseurs { get; set; }
    public int VentesDuJour { get; set; }
    public decimal ChiffreAffaires { get; set; }
    public int MedicamentsEnRupture { get; set; }
    public int MedicamentsExpirationProche { get; set; }
    public int ExpiryAlertDays { get; set; } = 30;
    public bool ShowOutOfStockAlerts { get; set; } = true;
    public IReadOnlyList<RecentSaleViewModel> DernieresVentes { get; set; } = Array.Empty<RecentSaleViewModel>();
    public IReadOnlyList<SalesChartPointViewModel> VentesGraphique { get; set; } = Array.Empty<SalesChartPointViewModel>();
}

public class RecentSaleViewModel
{
    public int Id { get; set; }
    public string NumeroVente { get; set; } = string.Empty;
    public DateTime DateVente { get; set; }
    public decimal Total { get; set; }
}

public class SalesChartPointViewModel
{
    public string Date { get; set; } = string.Empty;
    public decimal Total { get; set; }
}
