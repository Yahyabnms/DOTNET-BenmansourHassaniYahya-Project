# ⚡ QUICKSTART - Démarrage en 2 minutes

Lancer PharmaMgt en moins de 2 minutes! 🚀

---

## 🚀 Lancement rapide

### Windows

```bash
cd BenmansourHassaniYahya_MVC
run.bat
```

Ouvrir: https://localhost:5001

### Linux / Mac

```bash
cd BenmansourHassaniYahya_MVC
chmod +x run.sh
./run.sh
```

Ouvrir: https://localhost:5001

---

## 🔐 Connexion

L'application démarre avec un utilisateur de test:

**Email:** admin@pharmatech.com  
**Mot de passe:** password123

⚠️ **IMPORTANT:** À remplacer avant la production!

---

## 📊 Pages principales

| Page | URL | Description |
|------|-----|-------------|
| **Dashboard** | / | Statistiques et alertes |
| **Point de vente** | /Ventes/NewSale | Faire une vente |
| **Stocks** | /Stocks/Index | Gérer les stocks |
| **Médicaments** | /Medicaments/Index | Gérer l'inventaire |

---

## 🎯 Premiers pas

### 1️⃣ Consulter le Dashboard
- Voir les 4 KPI principaux
- Vérifier les alertes de stock
- Consulter les produits expirés

### 2️⃣ Faire une vente
- Aller dans "Point de vente"
- Chercher un médicament
- L'ajouter au panier
- Valider la vente

### 3️⃣ Vérifier les stocks
- Aller dans "Gestion des stocks"
- Filtrer par statut
- Consulter les produits critiques

---

## 🔧 Configuration

### Base de données

La BD se crée automatiquement au démarrage.

Localisation: `AppData\Local\Microsoft\mssql.localdb`

### Ports

- **HTTP:** http://localhost:5000
- **HTTPS:** https://localhost:5001

---

## 🆘 Problèmes courants

### "Database connection failed"
```bash
# Réinitialiser les migrations
dotnet ef database drop
dotnet ef database update
dotnet run
```

### "Port 5001 already in use"
```bash
# Changer le port dans Program.cs
var builder = WebApplication.CreateBuilder(args);
// ...
app.Urls.Add("https://localhost:5002"); // Nouveau port
```

### "Asset not found (CSS/JS)"
```bash
# Nettoyer et rebuild
dotnet clean
dotnet build
dotnet run
```

---

## 📚 Documentation complète

| Document | Sujet |
|----------|-------|
| [README.md](../README.md) | Vue d'ensemble |
| [GUIDE_UTILISATION.md](GUIDE_UTILISATION.md) | Mode d'emploi |
| [DOCUMENTATION_TECHNIQUE.md](DOCUMENTATION_TECHNIQUE.md) | Architecture |
| [FAQ.md](FAQ.md) | Questions fréquentes |

---

## 🎓 Tutoriel rapide (5 min)

### Étape 1: Faire une vente

```
1. Cliquer sur "Point de vente"
2. Chercher "Paracetamol"
3. Cliquer sur le médicament
4. Changer la quantité si nécessaire
5. Cliquer "Ajouter au panier"
6. Vérifier le total
7. Cliquer "Valider la vente"
```

### Étape 2: Consulter les stocks

```
1. Cliquer sur "Gestion des stocks"
2. Filtrer par "Alertes"
3. Vérifier les produits à réapprovisionner
4. Cliquer sur un produit pour plus de détails
```

### Étape 3: Consulter le dashboard

```
1. Cliquer sur "Tableau de bord"
2. Voir les 4 statistiques principales
3. Consulter les produits expirés
4. Consulter les ventes du jour
```

---

## 🔑 Commandes utiles

```bash
# Lancer l'application
dotnet run

# Build release
dotnet build --configuration Release

# Nettoyer et rebuild
dotnet clean
dotnet build

# Mettre à jour la BD
dotnet ef database update

# Voir les migrations
dotnet ef migrations list

# Créer une nouvelle migration
dotnet ef migrations add MigrationName

# Réinitialiser la BD
dotnet ef database drop
dotnet ef database update
```

---

## ✨ Fonctionnalités principales

- ✅ Dashboard avec KPI
- ✅ Point de vente avec panier
- ✅ Gestion des stocks
- ✅ Alertes visuelles
- ✅ Responsive design
- ✅ Thème professionnel

---

## 🚀 Prochaines étapes

Après le lancement:

1. **Explorer l'interface** (5 min)
   - Naviguer dans toutes les pages
   - Essayer les filtres
   - Faire une vente test

2. **Lire la doc** (20 min)
   - [GUIDE_UTILISATION.md](GUIDE_UTILISATION.md)
   - [FAQ.md](FAQ.md)

3. **Pour développer** (1h)
   - [DOCUMENTATION_TECHNIQUE.md](DOCUMENTATION_TECHNIQUE.md)
   - [GUIDE_EXTENSION.md](GUIDE_EXTENSION.md)

4. **Pour déployer** (2h)
   - [CHECKLIST_DEPLOIEMENT.md](CHECKLIST_DEPLOIEMENT.md)

---

## 💡 Tips & Tricks

### Reload rapide en dev
```bash
# Terminal 1 (Watch mode)
dotnet watch run

# Terminal 2 (Rebuild on change)
dotnet watch build
```

### Database en ligne de commande
```bash
# SQL Server Management Studio
# Server: (localdb)\MSSQLLocalDB
# Database: GestionPharmacieDb
```

### Browser DevTools
```bash
F12 = Ouvrir DevTools
Ctrl+Shift+I = Ouvrir Inspector
```

---

## 🎯 Checklist démarrage

- [ ] Cloner le project
- [ ] Ouvrir terminal
- [ ] Lancer run.bat (Windows) ou run.sh (Linux/Mac)
- [ ] Ouvrir https://localhost:5001
- [ ] Connexion avec admin@pharmatech.com
- [ ] Voir le dashboard
- [ ] Faire une vente test
- [ ] Consulter les stocks
- [ ] Vérifier les alertes

✅ **Prêt à l'emploi!**

---

## 📞 Besoin d'aide?

```
1. Consulter FAQ.md
2. Vérifier GUIDE_UTILISATION.md
3. Lire DOCUMENTATION_TECHNIQUE.md
4. Créer une issue GitHub
```

---

## 🎉 Bon développement!

**Version:** 1.0.0  
**Statut:** ✅ Production-ready  
**Dernière maj:** 21 Décembre 2026

```
╔════════════════════════════════════════╗
║                                        ║
║   🚀 PharmaMgt Lancé avec succès! 🚀   ║
║                                        ║
║   Accès: https://localhost:5001        ║
║   User: admin@pharmatech.com           ║
║   Pass: password123                    ║
║                                        ║
║   Consulter INDEX_DOCUMENTATION.md     ║
║   pour l'accès à toute la doc.         ║
║                                        ║
╚════════════════════════════════════════╝
```
