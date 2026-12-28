# Documentation Technique - PharmaMgt

## 🏗️ Architecture

### Pattern MVC
```
Controllers/ → Services/ → Data/ ← Models/
	 ↓
   Views/
```

### Flux de données
1. **Request** → Controller
2. Controller appelle Service
3. Service accède à DbContext
4. DbContext interroge la base de données
5. Réponse retournée via View

## 📁 Structure des fichiers

```
BenmansourHassaniYahya_MVC/
├── Controllers/
│   ├── HomeController.cs                # Dashboard et accueil
│   ├── MedicamentsController.cs          # CRUD médicaments
│   ├── VentesController.cs               # Historique des ventes
│   ├── VentesPointOfSaleController.cs    # Point de vente (POS)
│   ├── StockDashboardController.cs       # Suivi des stocks
│   ├── LotsController.cs                 # Gestion des lots
│   ├── CategoriesController.cs           # Catégories
│   ├── FournisseursController.cs         # Fournisseurs
│   ├── ApprovisionnementsController.cs   # Approvisionnements
│   ├── MouvementsStockController.cs      # Suivi des mouvements
│   ├── ParametresSystemeController.cs    # Paramètres
│   └── UtilisateursController.cs         # Gestion utilisateurs
│
├── Models/
│   ├── Medicament.cs
│   ├── Categorie.cs
│   ├── Lot.cs
│   ├── Vente.cs
│   ├── DetailVente.cs
│   ├── MouvementStock.cs
│   ├── Fournisseur.cs
│   ├── Approvisionnement.cs
│   ├── Utilisateur.cs
│   └── ParametreSysteme.cs
│
├── Services/
│   ├── DashboardService.cs               # Statistiques du dashboard
│   └── DataSeederService.cs              # Initialisation des données
│
├── Data/
│   ├── ApplicationDbContext.cs           # DbContext EF Core
│   └── Migrations/
│       └── 20261220165818_InitialCreate.cs
│
├── ViewModels/
│   ├── CrudViewModels.cs                 # ViewModels CRUD
│   └── ...
│
├── Views/
│   ├── Home/
│   │   └── Dashboard.cshtml              # Page d'accueil
│   ├── Shared/
│   │   ├── _Layout.cshtml                # Layout principal
│   │   ├── _ViewStart.cshtml
│   │   ├── Crud/
│   │   │   ├── Index.cshtml              # Liste générique
│   │   │   ├── Form.cshtml               # Formulaire générique
│   │   │   ├── Details.cshtml            # Détails génériques
│   │   │   └── Delete.cshtml             # Suppression générique
│   │   └── Error.cshtml
│   ├── StockDashboard/
│   │   └── Index.cshtml                  # Suivi des stocks
│   ├── VentesPointOfSale/
│   │   └── NewSale.cshtml                # Point de vente
│   └── ...
│
├── wwwroot/
│   └── css/
│       └── site.css                      # Styles personnalisés
│
├── Program.cs                            # Configuration de l'application
├── appsettings.json                      # Configuration
└── BenmansourHassaniYahya_MVC.csproj     # Fichier projet
```

## 🔗 Modèle de données

### Relations principales
```
┌─────────────────┐
│   Utilisateur   │
└────────┬────────┘
		 │ 1:N
		 ├─── Vente
		 │       └─ 1:N ─ DetailVente
		 │                   └─ N:1 ─ Lot
		 └─── MouvementStock
				 └─ N:1 ─ Lot

┌─────────────────┐
│   Medicament    │
└────────┬────────┘
		 │ N:1 ─ Categorie
		 │
		 └─ 1:N ─ Lot
				   └─ 1:N ─ MouvementStock
				   └─ 1:N ─ DetailVente

┌─────────────────┐
│   Fournisseur   │
└────────┬────────┘
		 │ 1:N ─ Approvisionnement
				   └─ 1:N ─ Lot
```

## 🗄️ Schéma de base de données

### Table: Medicaments
```sql
CREATE TABLE Medicaments (
	Id INT PRIMARY KEY IDENTITY,
	Reference NVARCHAR(50) UNIQUE NOT NULL,
	Nom NVARCHAR(150) NOT NULL,
	Description NVARCHAR(1000),
	PrixVente DECIMAL(18,2) NOT NULL,
	SeuilAlerte INT NOT NULL,
	Actif BIT NOT NULL,
	CategorieId INT NOT NULL REFERENCES Categories(Id)
)
```

### Table: Lots
```sql
CREATE TABLE Lots (
	Id INT PRIMARY KEY IDENTITY,
	NumeroLot NVARCHAR(100) NOT NULL,
	DateReception DATETIME2 NOT NULL,
	DatePeremption DATETIME2 NOT NULL,
	QuantiteInitiale INT NOT NULL CHECK (QuantiteInitiale >= 0),
	QuantiteDisponible INT NOT NULL CHECK (QuantiteDisponible >= 0),
	MedicamentId INT NOT NULL REFERENCES Medicaments(Id),
	ApprovisionnementId INT REFERENCES Approvisionnements(Id)
)
```

### Table: Ventes
```sql
CREATE TABLE Ventes (
	Id INT PRIMARY KEY IDENTITY,
	NumeroVente NVARCHAR(50) UNIQUE NOT NULL,
	DateVente DATETIME2 NOT NULL,
	SousTotal DECIMAL(18,2) NOT NULL,
	Remise DECIMAL(18,2) NOT NULL CHECK (Remise >= 0),
	Total DECIMAL(18,2) NOT NULL,
	UtilisateurId INT NOT NULL REFERENCES Utilisateurs(Id)
)
```

### Table: DetailVente
```sql
CREATE TABLE DetailsVente (
	Id INT PRIMARY KEY IDENTITY,
	VenteId INT NOT NULL REFERENCES Ventes(Id),
	LotId INT NOT NULL REFERENCES Lots(Id),
	Quantite INT NOT NULL CHECK (Quantite > 0),
	PrixUnitaire DECIMAL(18,2) NOT NULL,
	SousTotal DECIMAL(18,2) NOT NULL,
	CONSTRAINT UQ_VenteLot UNIQUE (VenteId, LotId)
)
```

### Table: MouvementsStock
```sql
CREATE TABLE MouvementsStock (
	Id INT PRIMARY KEY IDENTITY,
	LotId INT NOT NULL REFERENCES Lots(Id),
	Type NVARCHAR(30) NOT NULL CHECK (Type IN ('ENTREE','VENTE','CORRECTION','RETOUR')),
	Quantite INT NOT NULL,
	Date DATETIME2 NOT NULL,
	Motif NVARCHAR(500),
	UtilisateurId INT NOT NULL REFERENCES Utilisateurs(Id),
	VenteId INT REFERENCES Ventes(Id)
)
```

## 🔧 Services métier

### DashboardService
**Responsabilités**:
- Calculer les statistiques du dashboard
- Récupérer les ventes du jour
- Identifier les produits en rupture
- Lister les produits bientôt expirés
- Générer les alertes de stock

**Méthodes principales**:
```csharp
public async Task<DashboardStatistics> GetStatisticsAsync()
```

### DataSeederService
**Responsabilités**:
- Initialiser la base de données avec des données de test
- Créer les utilisateurs, catégories, fournisseurs par défaut
- Remplir les médicaments et lots de test

**Appel**: Automatiquement au démarrage de l'application via Program.cs

## 📡 API Endpoints

### Ventes Point Of Sale
```
GET /VentesPointOfSale/NewSale           # Afficher le POS
GET /VentesPointOfSale/SearchMedicament  # Rechercher des médicaments
POST /VentesPointOfSale/ValidateSale     # Valider une vente
```

### Stock Dashboard
```
GET /StockDashboard/Index    # Tous les produits
GET /StockDashboard/Alertes  # Produits en alerte
GET /StockDashboard/Ruptures # Produits en rupture
```

### Home (Dashboard)
```
GET /Home/Dashboard  # Tableau de bord principal
GET /Home/Index      # Redirection vers Dashboard
```

## 🛠️ Configuration

### appsettings.json
```json
{
  "ConnectionStrings": {
	"DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=GestionPharmacieDb;Trusted_Connection=True;TrustServerCertificate=True"
  },
  "Logging": {
	"LogLevel": {
	  "Default": "Information",
	  "Microsoft.AspNetCore": "Warning"
	}
  }
}
```

### Program.cs - Configuration
```csharp
// Services
builder.Services.AddDbContext<ApplicationDbContext>(...)
builder.Services.AddScoped<IDashboardService, DashboardService>()
builder.Services.AddScoped<IDataSeederService, DataSeederService>()

// Routes par défaut
app.MapControllerRoute(
	name: "default",
	pattern: "{controller=Home}/{action=Dashboard}/{id?}")
```

## 📊 Vues réutilisables CRUD

### Index.cshtml
Affiche une liste de records avec:
- Tableau avec toutes les colonnes du modèle
- Boutons d'action (Voir, Modifier, Supprimer)
- Pagination (future)

### Form.cshtml
Formulaire générique pour:
- Création (IsEdit = false)
- Modification (IsEdit = true)
- Génération dynamique des champs selon le type

### Details.cshtml
Affiche les détails d'un record en lecture seule

### Delete.cshtml
Page de confirmation de suppression

## 🎨 Frontend

### CSS Framework
- **Bootstrap 5.3.0**: Layout responsif et composants
- **Font Awesome 6.5.1**: Icônes
- **Custom CSS**: `wwwroot/css/site.css`

### Variables CSS personnalisées
```css
--primary-color: #003d99      /* Bleu foncé */
--secondary-color: #0056b3    /* Bleu */
--accent-color: #17a2b8       /* Cyan */
--success-color: #28a745      /* Vert */
--warning-color: #ffc107      /* Jaune */
--danger-color: #dc3545       /* Rouge */
```

### Layout principal (_Layout.cshtml)
- Sidebar fixe avec navigation
- Top bar avec informations utilisateur
- Main content area
- Footer

## 🔄 Workflow de développement

### Ajouter une nouvelle page

1. **Créer le Model** (si nécessaire):
   ```csharp
   // Models/MonEntite.cs
   public class MonEntite
   {
	   public int Id { get; set; }
	   // propriétés...
   }
   ```

2. **Créer le Controller**:
   ```csharp
   // Controllers/MonEntiteController.cs
   public class MonEntiteController : Controller
   {
	   public IActionResult Index() { ... }
	   public IActionResult Create() { ... }
	   // etc
   }
   ```

3. **Créer les Views**:
   ```
   Views/MonEntite/
   ├── Index.cshtml
   ├── Create.cshtml
   ├── Edit.cshtml
   └── Delete.cshtml
   ```

4. **Ajouter le DbSet** (si nécessaire):
   ```csharp
   // Data/ApplicationDbContext.cs
   public DbSet<MonEntite> MonEntites => Set<MonEntite>();
   ```

5. **Créer la Migration**:
   ```bash
   dotnet ef migrations add AddMonEntite
   dotnet ef database update
   ```

## 🧪 Testing

### À implémenter:
- [ ] Tests unitaires pour les Services
- [ ] Tests d'intégration pour les Controllers
- [ ] Tests de conformité de la base de données
- [ ] Tests de l'UI avec Selenium

### Exemple de test unitaire:
```csharp
[TestClass]
public class DashboardServiceTests
{
	[TestMethod]
	public async Task GetStatistics_ReturnsCorrectData()
	{
		// Arrange
		var mockContext = new Mock<ApplicationDbContext>();
		var service = new DashboardService(mockContext.Object);

		// Act
		var result = await service.GetStatisticsAsync();

		// Assert
		Assert.IsNotNull(result);
	}
}
```

## 🚀 Déploiement

### Production (Azure App Service)
1. Publier le projet
2. Configurer les variables d'environnement
3. Exécuter les migrations
4. Configurer HTTPS
5. Mettre en place monitoring

### Configuration de production
```json
{
  "ConnectionStrings": {
	"DefaultConnection": "Server=server.database.windows.net;Database=PharmaMgt;User Id=admin;Password=***;"
  }
}
```

---

**Version**: 1.0.0  
**Dernière mise à jour**: Décembre 2026
