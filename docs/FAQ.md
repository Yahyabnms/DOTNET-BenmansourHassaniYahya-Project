# ❓ FAQ - Foire aux Questions - PharmaMgt

## 🚀 Démarrage

### Q: Comment lancer l'application?
**R:** Plusieurs façons:
```bash
# Façon 1: Avec le script
./run.sh (Linux/Mac)
run.bat (Windows)

# Façon 2: Manuelle
cd BenmansourHassaniYahya_MVC
dotnet run
```

### Q: Quelle est l'adresse par défaut?
**R:** `https://localhost:5001`

### Q: Quels identifiants utiliser?
**R:** 
- Email: `admin@pharmatech.com`
- Mot de passe: `password123`

### Q: Que faire si l'app ne démarre pas?
**R:** 
1. Vérifier que .NET 10.0 est installé: `dotnet --version`
2. Nettoyer le cache: `dotnet clean`
3. Restaurer les dépendances: `dotnet restore`
4. Vérifier la base de données: `dotnet ef database update`

---

## 🗄️ Base de données

### Q: Comment recréer la base de données?
**R:**
```bash
dotnet ef database drop --force
dotnet ef database update
```

### Q: Où est la base de données?
**R:** Par défaut dans LocalDB SQL Server:
```
(localdb)\MSSQLLocalDB
Database: GestionPharmacieDb
```

### Q: Comment changer la connection string?
**R:** Modifier `appsettings.json`:
```json
{
  "ConnectionStrings": {
	"DefaultConnection": "YOUR_CONNECTION_STRING"
  }
}
```

### Q: Les données de test où sont-elles?
**R:** Chargées automatiquement au démarrage par `DataSeederService`

### Q: Comment ajouter plus de données de test?
**R:** Modifier `DataSeederService.cs` et relancer l'app

---

## 💻 Développement

### Q: Comment ajouter une nouvelle page?
**R:** Voir le guide [GUIDE_EXTENSION.md](GUIDE_EXTENSION.md)

### Q: Comment ajouter un nouveau contrôleur?
**R:**
1. Créer `Controllers/MonControleur.cs`
2. Créer `Views/MonControleur/`
3. Ajouter les routes dans `Program.cs`
4. Ajouter le menu dans `_Layout.cshtml`

### Q: Comment modifier les styles?
**R:** Éditer `wwwroot/css/site.css`

### Q: Comment déboguer?
**R:**
1. Visual Studio: F5 pour Debug
2. VS Code: Installer C# extension
3. Console: `dotnet run --configuration Debug`

### Q: Comment générer une migration?
**R:**
```bash
dotnet ef migrations add NomMigration
dotnet ef database update
```

---

## 🎨 Interface

### Q: Comment changer les couleurs?
**R:** Modifier les variables CSS dans `site.css`:
```css
:root {
	--primary-color: #003d99;
	--secondary-color: #0056b3;
	/* etc */
}
```

### Q: Comment personnaliser le logo?
**R:** Modifier `_Layout.cshtml`:
```html
<a class="navbar-brand" href="/">
	<i class="fas fa-pills me-2"></i>
	<strong>Votre Logo</strong>
</a>
```

### Q: Comment changer le texte du menu?
**R:** Modifier `_Layout.cshtml` section `<ul class="navbar-nav">`

### Q: Pourquoi le site ne s'affiche pas correctement sur mobile?
**R:** Vérifier que Bootstrap et CSS sont chargés:
```html
<!-- Dans _Layout.cshtml -->
<link href="~/css/site.css" rel="stylesheet" />
```

---

## 🛒 Ventes

### Q: Comment créer une vente?
**R:** 
1. Menu → Nouvelle vente
2. Rechercher un médicament
3. Ajouter au panier
4. Valider

### Q: Comment modifier une vente?
**R:** Les ventes ne peuvent pas être modifiées (design intentionnel)
Créer un mouvement de correction si erreur

### Q: Comment annuler une vente?
**R:** Créer un mouvement de retour du stock

### Q: Pourquoi le stock ne décrémente pas?
**R:** Vérifier que la vente a été validée correctement
Consulter les logs pour erreurs

---

## 📦 Stocks

### Q: Comment ajouter du stock?
**R:** Via Approvisionnements:
1. Menu → Approvisionnements
2. Ajouter
3. Créer des lots associés

### Q: Pourquoi une alerte s'affiche?
**R:** Stock ≤ seuil d'alerte du médicament

### Q: Comment modifier le seuil d'alerte?
**R:** 
1. Menu → Médicaments
2. Modifier le médicament
3. Changer "Seuil d'alerte"

### Q: Comment voir l'historique des mouvements?
**R:** Menu → Stocks → Cliquer sur l'icône "sync"

---

## 🔐 Sécurité

### Q: Le site n'a pas d'authentification réelle, c'est normal?
**R:** Oui, à la version 1.0.0. À implémenter en v1.1

### Q: Où stocker les mots de passe?
**R:** Utiliser ASP.NET Identity avec bcrypt (voir guide)

### Q: Comment sécuriser les données?
**R:** 
- [ ] HTTPS en production
- [ ] Validation côté serveur
- [ ] Authentification
- [ ] Autorisations par rôle
- [ ] SQL paramétrisée (EF Core le fait)

### Q: Peut-on supprimer une vente?
**R:** Non (par design), créer un mouvement de retour à la place

---

## 📊 Rapports

### Q: Comment générer des rapports?
**R:** Fonctionnalité v1.1, voir [GUIDE_EXTENSION.md](GUIDE_EXTENSION.md)

### Q: Comment exporter les données?
**R:** 
- Tables: Copier-coller depuis Excel
- API: Utiliser REST API (future)

### Q: Comment imprimer une vente?
**R:** Bouton impression du navigateur (Ctrl+P)

---

## 📱 Mobile

### Q: L'application fonctionne sur mobile?
**R:** Oui, responsive design. Meilleure expérience sur tablette

### Q: Quelle est la résolution minimum?
**R:** 320px (iPhone SE)

### Q: Comment installer sur mobile?
**R:** Pas d'app mobile v1.0. Web responsive uniquement.
API mobile prévue v1.1

---

## 🐛 Bugs et Erreurs

### Q: "Database does not exist"
**R:**
```bash
dotnet ef database update
```

### Q: "Service not found in dependency injection"
**R:** Vérifier que le service est enregistré dans `Program.cs`

### Q: Les styles ne chargent pas
**R:** 
```bash
dotnet run
# Puis rafraîchir le navigateur (Ctrl+Shift+R)
```

### Q: La mise en page est cassée
**R:** Vérifier que `_Layout.cshtml` est correctement lié

### Q: Les images ne s'affichent pas
**R:** Vérifier le chemin dans `wwwroot/`

### Q: Les ventes n'apparaissent pas au dashboard
**R:** Vérifier que la vente est enregistrée en BD
Consulter les logs de la console

---

## 📚 Documentation

### Q: Où trouver la documentation complète?
**R:** 
- README.md - Vue d'ensemble
- GUIDE_UTILISATION.md - Guide utilisateur
- DOCUMENTATION_TECHNIQUE.md - Docs tech
- GUIDE_EXTENSION.md - Comment étendre
- VUE_ENSEMBLE.md - Architecture globale

### Q: Comment contribuer au projet?
**R:** 
1. Fork le repository
2. Créer une branche feature
3. Commit les changements
4. Soumettre une Pull Request

### Q: Où signaler un bug?
**R:** Créer une issue GitHub avec:
- Description du bug
- Étapes pour reproduire
- Résultat attendu
- Version de .NET

---

## 🚀 Déploiement

### Q: Comment déployer en production?
**R:** Voir [CHECKLIST_DEPLOIEMENT.md](CHECKLIST_DEPLOIEMENT.md)

### Q: Quel serveur recommander?
**R:** 
- Windows Server + IIS + SQL Server
- Azure App Service + Azure SQL
- Linux + Docker + PostgreSQL

### Q: Combien ça coûte?
**R:** 
- Développement: Gratuit (open source)
- Infrastructure: Dépend du fournisseur cloud
- Licence .NET: Gratuit (MIT)

### Q: Comment sauvegarder les données?
**R:** 
- Backups SQL Server quotidiens
- Cloud storage (Azure, AWS)
- Réplication active-passive

---

## 💬 Besoin d'aide?

### Ressources
- [Site ASP.NET Core](https://dotnet.microsoft.com/apps/aspnet)
- [Entity Framework Core](https://docs.microsoft.com/ef/)
- [Bootstrap Documentation](https://getbootstrap.com/)
- [Font Awesome Icons](https://fontawesome.com/)

### Support
Pour questions/problèmes:
1. Consulter cette FAQ
2. Lire la documentation (liens ci-dessus)
3. Consulter les logs (`dotnet run`)
4. Créer une issue GitHub

---

### Q: Puis-je utiliser ce code en production?
**R:** Oui! Avec quelques points à vérifier:
- [ ] Authentification configurée
- [ ] HTTPS activé
- [ ] Database backupée
- [ ] Logs en place
- [ ] Support en place

---

**FAQ version**: 1.0  
**Dernière mise à jour**: Décembre 2026  
**Questions manquantes?** Créer une issue GitHub!
