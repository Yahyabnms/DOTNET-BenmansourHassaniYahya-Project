namespace BenmansourHassaniYahya_MVC.ViewModels;

public class SearchSuggestionViewModel
{
    public string Category { get; set; } = string.Empty;
    public string Label { get; set; } = string.Empty;
    public string Detail { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
}

public class ReportFilterViewModel
{
    public string Type { get; set; } = "overview";
    public string GroupBy { get; set; } = "day";
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
}

public class ReportsPageViewModel
{
    public string Type { get; set; } = "overview";
    public string GroupBy { get; set; } = "day";
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public decimal Revenue { get; set; }
    public int SalesCount { get; set; }
    public decimal CostOfGoodsSold { get; set; }
    public decimal Profit { get; set; }
    public decimal AverageBasket { get; set; }
    public int ActiveMedicines { get; set; }
    public int AvailableUnits { get; set; }
    public int LowStockCount { get; set; }
    public int OutOfStockCount { get; set; }
    public int ExpiringLotsCount { get; set; }
    public int ExpiryAlertDays { get; set; }
    public IReadOnlyList<ReportPeriodViewModel> Periods { get; set; } = Array.Empty<ReportPeriodViewModel>();
    public IReadOnlyList<StockReportLineViewModel> Stocks { get; set; } = Array.Empty<StockReportLineViewModel>();
    public IReadOnlyList<ProfitReportLineViewModel> Profits { get; set; } = Array.Empty<ProfitReportLineViewModel>();
    public IReadOnlyList<SupplierReportLineViewModel> Suppliers { get; set; } = Array.Empty<SupplierReportLineViewModel>();
    public IReadOnlyList<SupplierPurchaseHistoryViewModel> SupplierPurchases { get; set; } = Array.Empty<SupplierPurchaseHistoryViewModel>();
    public IReadOnlyList<SaleReportLineViewModel> Sales { get; set; } = Array.Empty<SaleReportLineViewModel>();
    public string? Error { get; set; }
}

public class ReportPeriodViewModel
{
    public string Label { get; set; } = string.Empty;
    public decimal Revenue { get; set; }
    public int SalesCount { get; set; }
    public decimal Cost { get; set; }
    public decimal Profit { get; set; }
}

public class StockReportLineViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Reference { get; set; } = string.Empty;
    public int Available { get; set; }
    public int AlertThreshold { get; set; }
    public DateTime? NearestExpiry { get; set; }
    public string Status { get; set; } = string.Empty;
}

public class ProfitReportLineViewModel
{
    public string Medicine { get; set; } = string.Empty;
    public int UnitsSold { get; set; }
    public decimal Revenue { get; set; }
    public decimal Cost { get; set; }
    public decimal Profit { get; set; }
}

public class SupplierReportLineViewModel
{
    public int SupplierId { get; set; }
    public string Supplier { get; set; } = string.Empty;
    public int Deliveries { get; set; }
    public int UnitsReceived { get; set; }
    public decimal EstimatedPurchaseAmount { get; set; }
}

public class SupplierPurchaseHistoryViewModel
{
    public DateTime Date { get; set; }
    public string DocumentReference { get; set; } = string.Empty;
    public int SupplierId { get; set; }
    public string Supplier { get; set; } = string.Empty;
    public string Medicine { get; set; } = string.Empty;
    public string Lot { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal EstimatedAmount { get; set; }
}

public class SaleReportLineViewModel
{
    public int Id { get; set; }
    public DateTime Date { get; set; }
    public string Number { get; set; } = string.Empty;
    public string User { get; set; } = string.Empty;
    public string PaymentMode { get; set; } = string.Empty;
    public decimal Amount { get; set; }
}
