# 📚 Guide d'Extension - PharmaMgt

## Ajouter une nouvelle fonctionnalité

### Exemple 1: Ajouter les Rapports PDF

#### Étape 1: Installer le package
```bash
dotnet add package iTextSharp
```

#### Étape 2: Créer un service de rapport
```csharp
// Services/ReportService.cs
public interface IReportService
{
	Task<byte[]> GenerateSalesReportAsync(DateTime startDate, DateTime endDate);
	Task<byte[]> GenerateStockReportAsync();
}

public class ReportService : IReportService
{
	private readonly ApplicationDbContext _dbContext;

	public async Task<byte[]> GenerateSalesReportAsync(DateTime startDate, DateTime endDate)
	{
		// 1. Récupérer les données
		var ventes = await _dbContext.Ventes
			.Where(v => v.DateVente.Date >= startDate && v.DateVente.Date <= endDate)
			.Include(v => v.DetailsVente).ThenInclude(d => d.Lot).ThenInclude(l => l.Medicament)
			.ToListAsync();

		// 2. Générer le PDF
		using (var memoryStream = new MemoryStream())
		{
			// Créer et remplir le document PDF
			// ...
			return memoryStream.ToArray();
		}
	}
}
```

#### Étape 3: Enregistrer le service
```csharp
// Program.cs
builder.Services.AddScoped<IReportService, ReportService>();
```

#### Étape 4: Créer le contrôleur
```csharp
// Controllers/ReportsController.cs
public class ReportsController : Controller
{
	private readonly IReportService _reportService;

	[HttpGet]
	public async Task<IActionResult> SalesReport(DateTime startDate, DateTime endDate)
	{
		var pdf = await _reportService.GenerateSalesReportAsync(startDate, endDate);
		return File(pdf, "application/pdf", "rapport-ventes.pdf");
	}
}
```

---

### Exemple 2: Ajouter les Graphiques

#### Étape 1: Vue avec Chart.js
```html
<!-- Views/Reports/Charts.cshtml -->
<div class="card">
	<div class="card-header">Ventes par jour</div>
	<div class="card-body">
		<canvas id="salesChart"></canvas>
	</div>
</div>

<script>
	// Récupérer les données depuis le serveur
	fetch('@Url.Action("GetSalesData", "Reports")')
		.then(r => r.json())
		.then(data => {
			new Chart(document.getElementById('salesChart'), {
				type: 'line',
				data: {
					labels: data.labels,
					datasets: [{
						label: 'Ventes (DA)',
						data: data.values,
						borderColor: '#003d99',
						backgroundColor: 'rgba(0, 61, 153, 0.1)'
					}]
				}
			});
		});
</script>
```

#### Étape 2: API pour les données
```csharp
[HttpGet]
public async Task<IActionResult> GetSalesData()
{
	var today = DateTime.Now.Date;
	var last30Days = Enumerable.Range(0, 30)
		.Select(i => today.AddDays(-i))
		.OrderBy(d => d)
		.ToList();

	var ventes = await _dbContext.Ventes
		.GroupBy(v => v.DateVente.Date)
		.Select(g => new { Date = g.Key, Total = g.Sum(v => v.Total) })
		.ToListAsync();

	var data = last30Days.Select(d => ventes.FirstOrDefault(v => v.Date == d)?.Total ?? 0m);

	return Json(new 
	{ 
		labels = last30Days.Select(d => d.ToString("dd/MM")),
		values = data
	});
}
```

---

### Exemple 3: Ajouter les Codes-barres

#### Étape 1: Installer le package
```bash
dotnet add package BarcodeLib
```

#### Étape 2: Créer un service
```csharp
public class BarcodeService
{
	public byte[] GenerateBarcode(string reference)
	{
		var barcode = new Barcode();
		barcode.IncludeLabel = true;
		var image = barcode.Encode(BarcodeLib.TYPE.CODE128, reference, 
								   Color.Black, Color.White, 300, 100);

		using (var ms = new MemoryStream())
		{
			image.Save(ms, ImageFormat.Png);
			return ms.ToArray();
		}
	}
}
```

#### Étape 3: Afficher dans la vue
```html
<!-- Views/Medicaments/Details.cshtml -->
<img src="@Url.Action("GetBarcode", "Medicaments", new { reference = Model.Reference })" 
	 alt="Barcode" />
```

---

### Exemple 4: Ajouter l'Authentification

#### Étape 1: Installer Identity
```bash
dotnet add package Microsoft.AspNetCore.Identity.EntityFrameworkCore
dotnet add package Microsoft.AspNetCore.Identity.UI
```

#### Étape 2: Mettre à jour le DbContext
```csharp
public class ApplicationDbContext : IdentityDbContext<IdentityUser>
{
	// Ajouter les DbSets existants
	public DbSet<Medicament> Medicaments { get; set; }
	// ...
}
```

#### Étape 3: Configurer dans Program.cs
```csharp
builder.Services.AddIdentity<IdentityUser, IdentityRole>()
	.AddEntityFrameworkStores<ApplicationDbContext>();

app.UseAuthentication();
app.UseAuthorization();
```

#### Étape 4: Protéger les contrôleurs
```csharp
[Authorize(Roles = "Admin")]
public class MedicamentsController : Controller
{
	// ...
}
```

---

### Exemple 5: Ajouter une API REST

#### Étape 1: Créer un contrôleur API
```csharp
// Controllers/Api/MedicamentsApiController.cs
[ApiController]
[Route("api/[controller]")]
public class MedicamentsApiController : ControllerBase
{
	private readonly ApplicationDbContext _dbContext;

	[HttpGet]
	public async Task<IActionResult> GetAll()
	{
		var medicaments = await _dbContext.Medicaments
			.Include(m => m.Lots)
			.ToListAsync();

		return Ok(medicaments);
	}

	[HttpGet("{id}")]
	public async Task<IActionResult> GetById(int id)
	{
		var medicament = await _dbContext.Medicaments
			.Include(m => m.Lots)
			.FirstOrDefaultAsync(m => m.Id == id);

		return medicament == null ? NotFound() : Ok(medicament);
	}

	[HttpPost]
	public async Task<IActionResult> Create([FromBody] CreateMedicamentDto dto)
	{
		var medicament = new Medicament
		{
			Reference = dto.Reference,
			Nom = dto.Nom,
			PrixVente = dto.PrixVente,
			// ...
		};

		_dbContext.Medicaments.Add(medicament);
		await _dbContext.SaveChangesAsync();

		return CreatedAtAction(nameof(GetById), new { id = medicament.Id }, medicament);
	}
}
```

#### Étape 2: Configurer CORS
```csharp
// Program.cs
builder.Services.AddCors(options =>
{
	options.AddPolicy("AllowMobileApp", builder =>
	{
		builder.WithOrigins("https://mobile.app.com")
			   .AllowAnyMethod()
			   .AllowAnyHeader();
	});
});

app.UseCors("AllowMobileApp");
```

---

### Exemple 6: Ajouter les Notifications Email

#### Étape 1: Installer le package
```bash
dotnet add package MailKit
```

#### Étape 2: Créer un service
```csharp
public interface IEmailService
{
	Task SendSalesReceiptAsync(string email, Vente vente);
	Task SendStockAlertAsync(string email, Medicament medicament);
}

public class EmailService : IEmailService
{
	private readonly IConfiguration _config;

	public async Task SendSalesReceiptAsync(string email, Vente vente)
	{
		using (var client = new SmtpClient())
		{
			await client.ConnectAsync("smtp.gmail.com", 587, SecureSocketOptions.StartTls);
			await client.AuthenticateAsync(_config["Email:Username"], _config["Email:Password"]);

			var message = new MimeMessage();
			message.From.Add(new MailboxAddress("PharmaMgt", "noreply@pharmatech.com"));
			message.To.Add(new MailboxAddress("", email));
			message.Subject = $"Reçu de vente {vente.NumeroVente}";

			var body = new TextPart("html")
			{
				Text = GenerateReceiptHtml(vente)
			};

			message.Body = body;
			await client.SendAsync(message);
			await client.DisconnectAsync(true);
		}
	}

	private string GenerateReceiptHtml(Vente vente)
	{
		// Générer le HTML du reçu
		return $"<h2>Reçu: {vente.NumeroVente}</h2>...";
	}
}
```

#### Étape 3: Enregistrer et utiliser
```csharp
// Program.cs
builder.Services.AddScoped<IEmailService, EmailService>();

// Dans le contrôleur
await _emailService.SendSalesReceiptAsync(userEmail, vente);
```

---

### Exemple 7: Ajouter du Caching

#### Étape 1: Configurer le cache
```csharp
// Program.cs
builder.Services.AddMemoryCache();
```

#### Étape 2: Utiliser dans un service
```csharp
public class CachedDashboardService : IDashboardService
{
	private readonly IDashboardService _inner;
	private readonly IMemoryCache _cache;

	public async Task<DashboardStatistics> GetStatisticsAsync()
	{
		const string cacheKey = "dashboard_stats";

		if (!_cache.TryGetValue(cacheKey, out DashboardStatistics stats))
		{
			stats = await _inner.GetStatisticsAsync();
			_cache.Set(cacheKey, stats, TimeSpan.FromMinutes(5)); // Cache 5 min
		}

		return stats;
	}
}
```

---

### Exemple 8: Ajouter un Log d'Audit

#### Étape 1: Créer un modèle
```csharp
public class AuditLog
{
	public int Id { get; set; }
	public DateTime Date { get; set; }
	public string UserId { get; set; }
	public string Action { get; set; }
	public string Entity { get; set; }
	public int EntityId { get; set; }
	public string OldValue { get; set; }
	public string NewValue { get; set; }
}
```

#### Étape 2: Intercepter les modifications
```csharp
// Surcharger SaveChangesAsync
public override async Task<int> SaveChangesAsync(CancellationToken ct = default)
{
	var auditEntries = new List<AuditLog>();

	foreach (var entry in ChangeTracker.Entries())
	{
		if (entry.State == EntityState.Modified)
		{
			var auditLog = new AuditLog
			{
				Date = DateTime.Now,
				Action = "UPDATE",
				Entity = entry.Entity.GetType().Name,
				EntityId = (int)entry.CurrentValues.GetValue("Id"),
				OldValue = JsonSerializer.Serialize(entry.OriginalValues.ToObject()),
				NewValue = JsonSerializer.Serialize(entry.CurrentValues.ToObject())
			};
			auditEntries.Add(auditLog);
		}
	}

	AuditLogs.AddRange(auditEntries);
	return await base.SaveChangesAsync(ct);
}
```

---

## Checklist de bonnes pratiques

- [ ] Créer une interface avant l'implémentation
- [ ] Enregistrer dans Program.cs avec Dependency Injection
- [ ] Écrire des tests unitaires
- [ ] Documenter le nouveau code
- [ ] Mettre à jour README.md
- [ ] Vérifier les performances
- [ ] Valider les données côté serveur
- [ ] Gérer les erreurs correctement
- [ ] Logger les actions importantes
- [ ] Mettre à jour la base de données si nécessaire

---

**Guide version**: 1.0  
**Dernière mise à jour**: Décembre 2026
