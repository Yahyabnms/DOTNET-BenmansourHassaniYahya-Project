# Système de Gestion de Pharmacie - PharmaMgt

## 📋 Vue d'ensemble

**PharmaMgt** est une application web de gestion de pharmacie complète, développée avec **ASP.NET Core MVC** et **SQL Server**. Elle offre une interface professionnelle et intuitive pour gérer les ventes, les stocks, les médicaments et les approvisionnements.

## ✨ Caractéristiques principales

### 1. 📊 Tableau de bord
- **Statistiques en temps réel**:
  - Nombre de médicaments en stock
  - Ventes du jour
  - Produits en rupture de stock
  - Produits bientôt expirés (30 jours)
- **Alertes visuelles** pour les stocks critiques
- **Ventes récentes** avec détails utilisateur
- **Actions rapides** pour accéder aux tâches courantes

### 2. 💊 Gestion des médicaments
- Ajouter/Modifier/Supprimer des médicaments
- Gestion des catégories
- Mise en place de seuils d'alerte
- Prix de vente configurable
- Interface CRUD intuitive avec recherche en temps réel

### 3. 🛒 Gestion des ventes
- **Point de vente (POS)** avec:
  - Recherche rapide de médicaments
  - Panier dynamique
  - Calcul automatique du total
  - Gestion des remises
  - Validation instantanée des stocks
- Historique complet des ventes
- Détails par vente
- Export possible des reçus

### 4. 📦 Suivi des stocks
- **Dashboard des stocks** avec:
  - Vue d'ensemble de tous les produits
  - Statut en couleur (Bon/Alerte/Critique/Rupture)
  - Barres de progression visuelles
  - Alertes filtrées par urgence
- **Gestion des lots**:
  - Numéro de lot
  - Dates de réception et de péremption
  - Quantités disponibles
  - Suivi FIFO
- **Mouvements de stock**:
  - Entrées (approvisionnements)
  - Sorties (ventes)
  - Corrections
  - Retours

### 5. 📋 Gestion des approvisionnements
- Création de bons de commande
- Suivi des fournisseurs
- Historique des approvisionnements
- Réception de marchandises

## 🎨 Design et UX

### Interface
- **Thème professionnel**: Bleu foncé (#003d99) et blanc
- **Menu latéral fixe** pour une navigation fluide
- **Responsive design** pour PC, tablette et mobile
- **Bootstrap 5** pour une compatibilité maximale
- **Font Awesome** pour les icônes
- **Tables modernes** avec sortie et recherche en temps réel

### Notifications
- Alertes de stock avec codes urgence
- Badges de statut colorés
- Messages de validation
- Notifications d'erreur claires

## 🛠️ Technologies utilisées

| Composant | Technologie |
|-----------|------------|
| **Framework** | ASP.NET Core 10.0 |
| **Langage** | C# |
| **Base de données** | SQL Server |
| **ORM** | Entity Framework Core 10.0 |
| **Frontend** | HTML5, CSS3, Bootstrap 5 |
| **JavaScript** | Vanilla JS, jQuery (optionnel) |
| **Icônes** | Font Awesome 6.5.1 |

## 🚀 Installation et Configuration

### Prérequis
- .NET 10.0 SDK ou supérieur
- SQL Server 2019 ou supérieur
- Visual Studio 2026 (recommandé)

### Étapes d'installation

1. **Cloner le repository**
```bash
git clone <repository-url>
cd DOTNET-BenmansourHassaniYahya-Project
cd BenmansourHassaniYahya_MVC
```

2. **Restaurer les dépendances**
```bash
dotnet restore
```

3. **Mettre à jour la base de données**
```bash
dotnet ef database update
```

4. **Lancer l'application**
```bash
dotnet run
```

L'application sera accessible à `https://localhost:5001`

## 📁 Structure du projet

```
BenmansourHassaniYahya_MVC/
├── Controllers/              # Contrôleurs MVC
│   ├── HomeController.cs               # Dashboard
│   ├── MedicamentsController.cs         # Gestion médicaments
│   ├── VentesController.cs              # Historique ventes
│   ├── VentesPointOfSaleController.cs   # Point de vente
│   ├── StockDashboardController.cs      # Suivi stocks
│   └── ...
├── Models/                   # Modèles de données
│   ├── Medicament.cs
│   ├── Vente.cs
│   ├── DetailVente.cs
│   ├── Lot.cs
│   ├── MouvementStock.cs
│   └── ...
├── Views/                    # Vues Razor
│   ├── Home/
│   │   └── Dashboard.cshtml
│   ├── Shared/
│   │   ├── _Layout.cshtml       # Layout principal
│   │   └── Crud/                # Vues CRUD réutilisables
│   └── ...
├── Services/                 # Services métier
│   ├── DashboardService.cs      # Statistiques dashboard
│   └── DataSeederService.cs     # Initialisation données
├── Data/
│   ├── ApplicationDbContext.cs   # DbContext
│   └── Migrations/              # Migrations EF Core
└── wwwroot/
	└── css/
		└── site.css             # Styles personnalisés
```

## 🔄 Flux principal

### Workflow d'une vente
1. **Accès** au point de vente via "Nouvelle vente"
2. **Recherche** rapide d'un médicament
3. **Sélection** et ajout au panier
4. **Ajustement** des quantités et remises
5. **Validation** et enregistrement
6. **Mise à jour** automatique du stock

### Workflow de stock
1. **Réception** via approvisionnement
2. **Création** de lot avec détails de péremption
3. **Suivi** des mouvements (ENTREE, VENTE, CORRECTION, RETOUR)
4. **Alertes** quand le stock passe sous le seuil
5. **Mise à jour** du statut (BON, ALERTE, CRITIQUE, RUPTURE)

## 📊 Modèle de données

### Relations principales
- **Medicament** ← → **Categorie** (1:N)
- **Medicament** ← → **Lot** (1:N)
- **Lot** ← → **MouvementStock** (1:N)
- **Vente** ← → **DetailVente** (1:N)
- **DetailVente** ← → **Lot** (N:1)
- **Vente** ← → **Utilisateur** (N:1)
- **Fournisseur** ← → **Approvisionnement** (1:N)
- **Approvisionnement** ← → **Lot** (1:N)

## 🎯 Fonctionnalités futures

- [ ] Authentification et gestion des rôles
- [ ] Rapports PDF/Excel
- [ ] Graphiques d'analyse (Chart.js)
- [ ] Code-barres/QR code
- [ ] API REST pour mobile
- [ ] Notifications par email
- [ ] Clôture de caisse
- [ ] Gestion de trésorerie

## 🔐 Sécurité

Recommandations de sécurité:
- Implémenter l'authentification (Identity ou OAuth)
- Hasher les mots de passe (bcrypt/PBKDF2)
- Valider toutes les entrées utilisateur
- Utiliser les migrations EF Core pour la gestion des schémas
- Configurer HTTPS en production
- Implémenter les autorisations par rôle

## 📝 Données de test

La base de données est initialisée avec:
- **1 utilisateur** admin
- **5 catégories** de médicaments
- **2 fournisseurs**
- **4 médicaments** de test avec stocks

## 🤝 Contribution

Pour toute amélioration, veuillez:
1. Créer une branche feature
2. Commiter vos modifications
3. Pousser vers la branche
4. Créer une Pull Request

## 📄 Licence

Ce projet est sous licence MIT. Voir le fichier LICENSE pour plus de détails.

## 👨‍💻 Auteur

Développé par Benmansour Hassani Yahya

---

**Version**: 1.0.0  
**Date**: Décembre 2026  
**Status**: Production-ready
