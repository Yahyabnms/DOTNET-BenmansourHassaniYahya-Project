# Guide de Démarrage - PharmaMgt

## 🚀 Lancement rapide

### 1. Démarrer l'application

```bash
cd BenmansourHassaniYahya_MVC
dotnet run
```

L'application sera disponible à: `https://localhost:5001`

### 2. Se connecter
- **Utilisateur par défaut**: `admin@pharmatech.com`
- **Mot de passe**: `password123`
- **Rôle**: Admin

> ⚠️ **Important**: Ces identifiants par défaut sont à créer dans un vrai système d'authentification

## 📊 Structure de navigation

### Accueil - Tableau de bord
La page d'accueil affiche:
- **4 cartes statistiques**: Médicaments, Ventes, Alertes, Expirations
- **Alertes de stock**: Les 5 premiers produits en alerte
- **Produits expirés**: Les 5 premiers lots proches de l'expiration
- **Ventes récentes**: Historique des 10 dernières ventes
- **Actions rapides**: Liens vers les tâches courantes

### Menu latéral
Accès rapide à:
- 📊 Tableau de bord
- 💊 Médicaments
- 🛒 Nouvelle vente (Point of Sale)
- 📜 Historique ventes
- 📦 Suivi des stocks
- 📋 Lots
- 📁 Catégories
- 🏭 Fournisseurs
- 🚚 Approvisionnements
- ⚙️ Paramètres

## 💻 Pages principales

### 1. Nouvelle Vente (POS)
**Accès**: Menu → Nouvelle vente

**Fonctionnalités**:
- Recherche rapide de médicaments par nom ou référence
- Panier dynamique avec modification de quantités
- Calcul automatique du total
- Gestion des remises
- Validation instantanée du stock

**Workflow**:
1. Chercher un médicament dans la barre de recherche
2. Cliquer sur le médicament pour l'ajouter au panier
3. Ajuster les quantités si nécessaire
4. Ajouter une remise (optionnel)
5. Valider la vente

### 2. Suivi des stocks
**Accès**: Menu → Suivi des stocks

**Affiche**:
- Statut de chaque produit (BON / ALERTE / CRITIQUE / RUPTURE)
- Barres de progression visuelles
- Quantités disponibles et seuils
- Actions pour voir les lots ou les mouvements

**Filtres**:
- **Tous**: Tous les produits
- **Alertes**: Produits en alerte ou critiques
- **Ruptures**: Produits en rupture de stock

### 3. Gestion des médicaments
**Accès**: Menu → Médicaments

**Opérations CRUD**:
- ➕ **Ajouter**: Bouton "Ajouter" en haut à droite
- 👁️ **Voir**: Icône oeil pour afficher les détails
- ✏️ **Modifier**: Icône crayon pour éditer
- 🗑️ **Supprimer**: Icône corbeille avec confirmation

**Champs**:
- Référence (unique)
- Nom
- Description
- Catégorie
- Prix de vente
- Seuil d'alerte
- Statut (Actif/Inactif)

### 4. Lots
**Accès**: Menu → Lots

**Gestion des lots de médicaments**:
- Numéro de lot
- Dates de réception et de péremption
- Quantités (initiale et disponible)
- Association aux médicaments

### 5. Approvisionnements
**Accès**: Menu → Approvisionnements

**Suivi des commandes**:
- Création de bons de commande
- Fournisseur associé
- Date et référence document
- Réception de marchandises

## 🔄 Données de test

La base de données est initialisée avec:

### Utilisateurs
- Admin: `admin@pharmatech.com`

### Catégories
1. Analgésiques
2. Antibiotiques
3. Antihistaminiques
4. Vitamines
5. Antiseptiques

### Médicaments
1. **Aspirine 500mg** - Réf: ASPIR001 - 150DA - Alerte à 50 unités
2. **Amoxicilline 500mg** - Réf: AMOX002 - 350DA - Alerte à 30 unités
3. **Cétirizine 10mg** - Réf: HIST003 - 200DA - Alerte à 25 unités
4. **Vitamine C 1000mg** - Réf: VITC004 - 400DA - Alerte à 40 unités

### Fournisseurs
1. PharmaCorp International
2. MediSupply Ltd

### Lots et Stock
Chaque médicament a au minimum 1 lot avec stock

## 🎨 Interface utilisateur

### Thème et couleurs
- **Couleur primaire**: Bleu (#003d99)
- **Couleur d'accent**: Cyan (#17a2b8)
- **Status BON**: Vert
- **Status ALERTE**: Orange/Jaune
- **Status CRITIQUE**: Rouge
- **Status RUPTURE**: Noir

### Composants réutilisables
- **Cartes statistiques**: Chiffres clés avec icônes
- **Tableaux modernes**: Lignes colorées, recherche intégrée
- **Formulaires**: Validation côté client et serveur
- **Alertes**: Codes urgence visuels
- **Badges**: Statuts formatés

## 🔐 Fonctionnalités de sécurité

### À implémenter en production:
- [ ] Authentification (Identity ou OAuth)
- [ ] Hachage des mots de passe (bcrypt)
- [ ] Validation côté serveur complète
- [ ] Autorisations par rôle (Admin, Vendeur, Stock)
- [ ] Audit trail des modifications
- [ ] HTTPS obligatoire

## 🐛 Dépannage

### L'application ne démarre pas
```bash
# Nettoyer le cache et reconstruire
dotnet clean
dotnet build
dotnet run
```

### Erreur de base de données
```bash
# Recréer la base de données
dotnet ef database drop --force
dotnet ef database update
```

### Port occupé
L'application par défaut écoute sur le port 5001. Vérifier qu'il est disponible ou configurer un autre port dans `launchSettings.json`.

## 📱 Responsive design

L'application est optimisée pour:
- 💻 Ordinateurs de bureau (1920px et plus)
- 📱 Tablettes (768px - 1024px)
- 📱 Mobiles (< 768px)

Le menu latéral s'adapte automatiquement pour les petits écrans.

## 📚 Documentation supplémentaire

- **Code source**: Voir les commentaires dans les fichiers `.cs`
- **Modèles**: `Models/`
- **Services**: `Services/`
- **Vues**: `Views/`
- **Configuration**: `appsettings.json`

## 🎯 Prochaines étapes

1. Configurer l'authentification réelle
2. Ajouter les rapports PDF/Excel
3. Implémenter les graphiques d'analyse
4. Ajouter la gestion des codes-barres
5. Développer l'API REST pour mobile
6. Mettre en place les notifications par email

---

**Version**: 1.0.0  
**Dernière mise à jour**: Décembre 2026
