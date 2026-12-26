# Pharma Manager

Application web de gestion de pharmacie construite avec ASP.NET Core MVC, Entity Framework Core et SQL Server. Elle regroupe le catalogue des médicaments, le point de vente, le suivi des stocks, les fournisseurs, les utilisateurs, les rapports et les paramètres de la pharmacie.

## Fonctionnalités

### Tableau de bord
- Indicateurs des médicaments, ventes du jour et alertes de stock.
- Ventes récentes et accès rapide aux principales sections.

### Médicaments et catégories
- Gestion du catalogue de médicaments et des catégories.
- Références/code-barres, prix, fournisseurs associés, seuils d'alerte et lots.
- Consultation des détails et des quantités disponibles.

### Ventes et factures
- Point de vente avec recherche de médicaments, panier, quantités, remises et modes de paiement configurés.
- Vérification du stock et prélèvement des lots selon leur date de péremption.
- Historique, détail des ventes et facture imprimable.

### Stocks et approvisionnements
- État du stock, seuils configurables, ruptures et alertes de péremption.
- Entrées et sorties avec historique des mouvements.
- Lots avec dates, quantités et prix d'achat unitaire.
- Réceptions pouvant être liées à un fournisseur et à une référence de document.

### Fournisseurs
- Création, consultation, modification et suppression des fournisseurs.
- Médicaments associés et historique des approvisionnements enregistrés.

### Recherche et notifications
- Recherche globale avec suggestions de médicaments, codes, catégories, fournisseurs, ventes et utilisateurs, selon les permissions du compte.
- Notifications persistées par utilisateur pour stock faible, rupture et péremption proche.
- Badge de notifications non lues, lecture individuelle ou globale et actualisation périodique sans rechargement.

### Rapports
- Vue générale, ventes, stocks, bénéfices et approvisionnements par fournisseur.
- Filtres de dates et regroupements par jour, semaine, mois ou année.
- Graphiques, tableaux avec recherche/pagination, export Excel et impression.
- L'impression du navigateur permet également d'enregistrer un rapport en PDF.
- Les coûts s'appuient sur le prix d'achat conservé par lot. Pour les lots antérieurs à ce suivi, les rapports estiment le coût avec le prix d'achat actuel du médicament.

### Paramètres et comptes
- Paramètres de la pharmacie, des stocks, des ventes, de l'apparence et de la sécurité.
- Gestion des comptes, rôles, activation/désactivation et historique des connexions.
- Fonctions de sauvegarde/restauration SQL Server réservées à l'administration.

## Rôles et autorisations

L'application utilise une authentification par cookie et des politiques d'autorisation ASP.NET Core. Les mots de passe sont hachés avec `IPasswordHasher<Utilisateur>`.

| Rôle | Accès principal |
| --- | --- |
| Admin | Accès complet, gestion des comptes et paramètres, rapports |
| Pharmacien | Catalogue et catégories, ventes, gestion des stocks et fournisseurs, rapports |
| Employe | Tableau de bord, consultation des médicaments et stocks, ventes |

Les restrictions sont appliquées côté serveur; masquer un lien dans l'interface ne remplace pas l'autorisation des actions.

## Technologies

- .NET 10 / ASP.NET Core MVC
- C# avec nullable reference types
- Entity Framework Core 10 et SQL Server
- Bootstrap 5, JavaScript et Font Awesome
- Chart.js pour les graphiques des rapports

## Prérequis

- .NET 10 SDK
- SQL Server 2019 ou plus récent (ou une instance SQL Server compatible)
- `dotnet-ef` 10 si l'outil de commandes EF Core n'est pas déjà installé :

```powershell
dotnet tool install --global dotnet-ef --version 10.0.0
```

## Installation et lancement

Depuis la racine du dépôt :

```powershell
cd .\BenmansourHassaniYahya_MVC
dotnet restore
```

Configurez la chaîne de connexion `ConnectionStrings:DefaultConnection` et, pour créer le premier compte administrateur, `BootstrapAdmin:Email` et `BootstrapAdmin:Password`. Ne placez pas de mot de passe ou de chaîne de connexion réelle dans un fichier versionné. Par exemple, définissez-les dans l'environnement du terminal PowerShell :

```powershell
$env:ConnectionStrings__DefaultConnection = "Server=(localdb)\MSSQLLocalDB;Database=PharmaManager;Trusted_Connection=True;TrustServerCertificate=True"
$env:BootstrapAdmin__Email = "admin@example.com"
$env:BootstrapAdmin__Password = "<mot-de-passe-fort-de-12-caracteres-ou-plus>"
```

Adaptez la chaîne de connexion à votre instance SQL Server. Le mot de passe initial doit comporter au moins 12 caractères. Si les deux paramètres `BootstrapAdmin` sont absents, aucun compte initial n'est créé automatiquement.

Créez/mettez à jour le schéma, puis lancez l'application :

```powershell
dotnet ef database update
dotnet run
```

L'adresse de lancement dépend du profil configuré ou de l'URL affichée par `dotnet run`.

## Données de démonstration

En environnement `Development`, les seeders peuvent ajouter des données de catalogue, fournisseurs, lots et ventes destinées aux essais. Ils sont idempotents. Ils ne s'exécutent pas en production. Les statistiques des rapports lisent les données SQL Server de l'application; elles n'injectent pas de valeurs de démonstration dans les résultats.

## Structure du projet

```text
BenmansourHassaniYahya_MVC/
├── Controllers/       # Actions MVC et autorisations
├── Data/              # DbContext et seeders
├── Formatting/        # Formatage des montants
├── Migrations/        # Migrations Entity Framework Core
├── Models/            # Entités métier
├── Security/          # Rôles et politiques d'accès
├── ViewModels/        # Modèles dédiés aux vues
├── Views/             # Vues Razor
└── wwwroot/           # CSS et JavaScript
```

## Notes

- Les migrations font évoluer le schéma SQL Server; sauvegardez la base avant toute opération de déploiement.
- Les rapports « Imprimer / PDF » utilisent la fonction d'impression du navigateur; ils ne produisent pas un fichier PDF côté serveur.
- Les alertes de péremption utilisent le délai configuré dans les paramètres de stock (30 jours par défaut).
