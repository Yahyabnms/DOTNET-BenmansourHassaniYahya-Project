# 🤝 CONTRIBUTING - Guide de Contribution

Merci de contribuer à **PharmaMgt**! Ce guide explique comment contribuer au projet de manière efficace.

---

## 📋 Avant de commencer

Veuillez lire:
1. [README.md](../README.md) - Vue d'ensemble
2. [DOCUMENTATION_TECHNIQUE.md](DOCUMENTATION_TECHNIQUE.md) - Architecture
3. [GUIDE_EXTENSION.md](GUIDE_EXTENSION.md) - Patterns de code

---

## 🚀 Comment contribuer

### 1. Configuration initiale

```bash
# Cloner le repository
git clone https://github.com/Yahyabnms/DOTNET-BenmansourHassaniYahya-Project.git
cd DOTNET-BenmansourHassaniYahya-Project

# Créer une branche feature
git checkout -b feature/votre-feature

# Lancer l'application
./run.sh (Linux/Mac) ou run.bat (Windows)
```

### 2. Types de contributions

#### 🐛 Rapporter un bug

Créer une issue GitHub avec:

```
Titre: [BUG] Brève description

Description:
1. Pas à pas pour reproduire
2. Comportement attendu
3. Comportement réel
4. Screenshots si pertinent
5. Configuration (Windows/Linux, navigateur, etc)
```

**Exemple:**
```
Titre: [BUG] Dashboard ne se charge pas

Pas à pas:
1. Lancer l'application
2. Naviguer vers Home/Dashboard
3. Attendre 5 secondes

Comportement attendu: Dashboard charge correctement

Comportement réel: Page blanche, console error 404

Configuration: Windows 11, Chrome 120
```

#### ✨ Proposer une feature

Créer une issue GitHub avec:

```
Titre: [FEATURE] Brève description

Motivation:
- Pourquoi cette feature est nécessaire?
- Quel problème résout-elle?

Solution proposée:
- Comment implémenter cette feature?
- Modèles/diagrammes si complexe

Alternatives considérées:
- Y a-t-il d'autres approches?
```

#### 📚 Améliorer la documentation

Les documentation PRs sont toujours bienvenues!

```bash
# Modifier un fichier .md
git commit -m "docs: clarifier section X dans README.md"
```

### 3. Workflow de développement

```
1. Créer une branche feature
   git checkout -b feature/ma-feature

2. Développer et tester
   - Écrire le code
   - Tester localement
   - Vérifier la console

3. Commiter avec messages clairs
   git commit -m "feat: ajouter recherche avancée"

4. Push vers votre fork
   git push origin feature/ma-feature

5. Créer une Pull Request

6. Révision et merge
```

---

## 💻 Standards de code

### C# (Backend)

**Naming conventions:**
```csharp
// Classes: PascalCase
public class MedicationService { }

// Methods: PascalCase
public async Task<List<Medication>> GetMedicationsAsync() { }

// Variables: camelCase
var medicationList = new List<Medication>();
private string _internalField;

// Constants: UPPER_SNAKE_CASE
private const string DEFAULT_CATEGORY = "General";
```

**Structure d'une classe:**
```csharp
public class MedicationService
{
	// Champs privés
	private readonly IRepository<Medication> _repository;

	// Propriétés publiques
	public string Name { get; set; }

	// Constructeur
	public MedicationService(IRepository<Medication> repository)
	{
		_repository = repository;
	}

	// Méthodes publiques
	public async Task<Medication> GetAsync(int id)
	{
		// ...
	}

	// Méthodes privées
	private bool ValidateMedication(Medication med)
	{
		// ...
	}
}
```

**Comment commenter:**
```csharp
// ✅ BON: Commentaire qui explique le POURQUOI
// Vérifier l'expiration avant d'ajouter au panier
// car les médicaments périmés ne peuvent pas être vendus
if (medication.IsExpired)
{
	throw new InvalidOperationException("Medication expired");
}

// ❌ MAUVAIS: Commentaire qui décrit le code (redondant)
// Vérifier si IsExpired est true
if (medication.IsExpired)
{
	throw new InvalidOperationException("Medication expired");
}
```

### HTML/Razor

**Structure:**
```html
<!-- Classes: kebab-case -->
<div class="medication-card">
	<!-- IDs: kebab-case -->
	<div id="cart-container">
		<!-- Attributs: lowercase -->
		<input type="text" class="form-control" />
	</div>
</div>
```

**Bootstrap:**
```html
<!-- Utiliser classes Bootstrap existantes -->
<div class="row">
	<div class="col-md-6">
		<div class="card">
			<div class="card-body">
				<!-- Contenu -->
			</div>
		</div>
	</div>
</div>
```

### CSS

**Variables:**
```css
:root {
	--primary-color: #003d99;
	--accent-color: #0066cc;
	--danger-color: #dc3545;
}

.btn-custom {
	background-color: var(--primary-color);
}
```

**Organisation:**
```css
/* 1. Variables et imports */
@import 'variables.css';

/* 2. Reset et base */
* { }
body { }

/* 3. Layouts */
.container { }
.sidebar { }

/* 4. Components */
.card { }
.btn { }

/* 5. Utilities */
.mt-20 { }
.mb-10 { }

/* 6. Responsive */
@media (max-width: 768px) { }
```

---

## 🧪 Tests

### Avant de commiter

1. **Compiler sans erreurs:**
```bash
dotnet build
```

2. **Lancer l'application:**
```bash
./run.sh (Linux/Mac) ou run.bat (Windows)
```

3. **Tester votre feature:**
   - Utiliser l'interface
   - Ouvrir la console (F12)
   - Vérifier qu'il n'y a pas d'erreurs

4. **Tester les cas limites:**
   - Données vides
   - Données invalides
   - Haute charge

### Exemple de test manuel

```bash
# Test du Dashboard
1. Naviguer vers Home/Dashboard
2. Vérifier que les 4 cartes de stats apparaissent
3. Vérifier que les nombres sont corrects
4. Vérifier que les alertes de stock s'affichent

# Test du POS
1. Naviguer vers Ventes/NewSale
2. Chercher un médicament
3. L'ajouter au panier
4. Vérifier le total
5. Simuler une vente

# Test du Stock
1. Naviguer vers Stocks/Index
2. Filtrer par statut
3. Vérifier l'affichage des badges
```

---

## 📝 Commits

### Format de commit

Utiliser les [Conventional Commits](https://www.conventionalcommits.org/):

```bash
feat: ajouter recherche avancée de médicaments
fix: corriger le calcul du total du panier
docs: clarifier la section installation
style: reformater le fichier CSS
refactor: extraire logique commune dans service
perf: optimiser la requête de base de données
test: ajouter tests unitaires pour MedicationService
chore: mettre à jour les dépendances
```

### Exemples de bons commits

```bash
# ✅ Bon
git commit -m "feat: implémenter gestion des alertes de stock

- Ajouter StockAlertService
- Créer StockAlert model
- Ajouter tests unitaires
- Mettre à jour la documentation"

# ✅ Bon
git commit -m "fix: corriger bug de duplication dans le panier

Fixes #123

Quand un utilisateur clique deux fois sur un médicament,
il était ajouté au panier deux fois au lieu de
simplement incrémenter la quantité."

# ❌ Mauvais
git commit -m "Update files"
git commit -m "asdfghjkl"
```

---

## 🔄 Pull Request

### Avant de créer une PR

- [ ] Mon code compile sans erreurs
- [ ] J'ai testé ma feature manuellement
- [ ] J'ai mis à jour la documentation
- [ ] J'ai mis à jour le CHANGELOG.md
- [ ] J'ai suivi les standards de code
- [ ] Pas de console errors/warnings

### Modèle de PR

```markdown
## Description
Brève description de ce que cette PR change.

## Type de changement
- [ ] Bug fix
- [ ] Nouvelle feature
- [ ] Amélioration
- [ ] Documentation

## Lié à
Fixes #123

## Changements
- Point 1
- Point 2
- Point 3

## Testing
1. Pas à pas pour tester
2. Résultat attendu
3. Résultat réel

## Screenshots/Videos
Si pertinent, ajouter des preuves

## Checklist
- [ ] Code compilé sans erreurs
- [ ] Testé manuellement
- [ ] Documentation mise à jour
- [ ] CHANGELOG.md mis à jour
```

---

## 📚 Documentation

Toute PR avec des changements de features DOIT inclure:

1. **Mise à jour du CHANGELOG.md**
   - Sous la section `## [Unreleased]`
   - Format: `- ✅ Brève description`

2. **Mise à jour de la documentation pertinente**
   - README.md si changement architectural
   - DOCUMENTATION_TECHNIQUE.md si changement technique
   - GUIDE_EXTENSION.md si pattern réutilisable

3. **Commentaires de code clairs**
   - Expliquer le POURQUOI, pas le COMMENT

---

## 🔍 Révision de code

### Points de révision

Le code sera évalué sur:

- ✅ **Correctness**: Le code fait ce qu'il promet
- ✅ **Performance**: Pas de N+1 queries, pas de boucles imbriquées inefficaces
- ✅ **Lisibilité**: Code facile à comprendre
- ✅ **Maintainabilité**: Code réutilisable et testable
- ✅ **Tests**: Code couvert par des tests
- ✅ **Documentation**: Bien documenté
- ✅ **Standards**: Respecte les conventions du projet

---

## 🎓 Architecture et design

### Patterns utilisés

Consulter [DOCUMENTATION_TECHNIQUE.md](DOCUMENTATION_TECHNIQUE.md) pour les patterns:

- **MVC Pattern**: Models, Views, Controllers séparés
- **Service Layer**: Business logic isolée dans des services
- **Dependency Injection**: Via constructors
- **Repository Pattern**: Accès aux données centralisé

### Exemple d'implémentation

```csharp
// 1. Model
public class Medication
{
	public int Id { get; set; }
	public string Name { get; set; }
	// ...
}

// 2. Service
public class MedicationService
{
	private readonly IRepository<Medication> _repository;

	public MedicationService(IRepository<Medication> repository)
	{
		_repository = repository;
	}

	public async Task<Medication> GetAsync(int id)
	{
		return await _repository.GetAsync(id);
	}
}

// 3. Controller
public class MedicationController : Controller
{
	private readonly MedicationService _service;

	public MedicationController(MedicationService service)
	{
		_service = service;
	}

	public async Task<IActionResult> Details(int id)
	{
		var medication = await _service.GetAsync(id);
		return View(medication);
	}
}

// 4. View
@model Medication
<h1>@Model.Name</h1>
```

---

## 🚨 Anti-patterns à éviter

```csharp
// ❌ NE PAS FAIRE: Logique de métier dans le Controller
public IActionResult Create(Medication med)
{
	var total = med.Price * med.Quantity;
	_dbContext.Medications.Add(med);
	_dbContext.SaveChanges();
	return Ok();
}

// ✅ FAIRE: Isoler la logique dans le Service
public IActionResult Create(Medication med)
{
	_service.Create(med);
	return Ok();
}

// ❌ NE PAS FAIRE: Dépendances en dur
public class MedicationService
{
	public MedicationService()
	{
		_dbContext = new AppDbContext(); // ❌ Pas testable!
	}
}

// ✅ FAIRE: Injection de dépendances
public class MedicationService
{
	private readonly IRepository<Medication> _repository;

	public MedicationService(IRepository<Medication> repository)
	{
		_repository = repository;
	}
}

// ❌ NE PAS FAIRE: Queries N+1
var medications = _dbContext.Medications.ToList();
foreach (var med in medications)
{
	var category = _dbContext.Categories
		.FirstOrDefault(c => c.Id == med.CategoryId); // ❌ N queries!
}

// ✅ FAIRE: Eager loading
var medications = _dbContext.Medications
	.Include(m => m.Category)
	.ToList();
```

---

## 📦 Dépendances

Avant d'ajouter une nouvelle dépendance:

1. Consulter l'équipe
2. Vérifier qu'elle n'existe pas déjà
3. Vérifier la compatibilité .NET
4. Mettre à jour la documentation

**Ajout d'une dépendance:**
```bash
dotnet add package NomDuPackage --version X.Y.Z
```

---

## 🌍 Localisation

Tous les textes utilisateurs DOIVENT être localisables:

```csharp
// ❌ MAUVAIS: Texte en dur
<h1>Ajouter un médicament</h1>

// ✅ BON: Ressource localisée
<h1>@Localizer["AddMedication"]</h1>
```

---

## ♿ Accessibilité

Toutes les vues DOIVENT respecter les normes WCAG:

```html
<!-- ❌ MAUVAIS -->
<button onclick="doSomething()">Click</button>

<!-- ✅ BON -->
<button aria-label="Ajouter un médicament" 
		@onclick="@(() => DoSomething())">
	<i class="fa fa-plus"></i> Ajouter
</button>
```

---

## 📱 Responsive Design

Toute nouvelle UI DOIT être responsive:

```css
/* Desktop first */
.card {
	width: 100%;
	display: grid;
	grid-template-columns: repeat(4, 1fr);
}

/* Tablette */
@media (max-width: 1024px) {
	.card {
		grid-template-columns: repeat(2, 1fr);
	}
}

/* Mobile */
@media (max-width: 768px) {
	.card {
		grid-template-columns: 1fr;
	}
}
```

---

## 🔐 Sécurité

**Checklist de sécurité pour toute PR:**

- [ ] Pas de secrets/passwords en dur
- [ ] Validation de tous les inputs
- [ ] Protection contre les injections SQL (EF Core)
- [ ] Protection contre XSS (Razor templates)
- [ ] Authentification/Autorisation correctes
- [ ] Pas d'accès public à des données sensibles

---

## 🆘 Besoin d'aide?

1. Consulter la [documentation](INDEX_DOCUMENTATION.md)
2. Vérifier les [issues existantes](https://github.com/Yahyabnms/DOTNET-BenmansourHassaniYahya-Project/issues)
3. Poser une question dans une issue
4. Contacter l'équipe

---

## 📋 Checklist avant de soumettre

- [ ] `dotnet build` réussit
- [ ] Application se lance sans erreurs
- [ ] Testé manuellement
- [ ] Code compilé sans warnings
- [ ] CHANGELOG.md mis à jour
- [ ] Documentation mise à jour
- [ ] Standards de code respectés
- [ ] Commits bien formatés
- [ ] PR bien décrite
- [ ] Pas de fichiers secrets ajoutés

---

## 🎉 Merci!

Votre contribution aide à améliorer PharmaMgt pour tout le monde! 🙏

---

**Dernière mise à jour:** Décembre 2026  
**Responsable:** Benmansour Hassani Yahya

Pour toute question: créer une issue sur GitHub
