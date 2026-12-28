#!/bin/bash
# Script de lancement - PharmaMgt
# Utilisation: ./run.sh (Linux/Mac) ou run.bat (Windows)

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
PROJECT_ROOT="$(cd "$SCRIPT_DIR/.." && pwd)"

echo "================================"
echo "   PharmaMgt - Lancement"
echo "================================"
echo ""

# Vérifier .NET
echo "✓ Vérification de .NET..."
dotnet --version || { echo "❌ .NET n'est pas installé"; exit 1; }

# Changer de répertoire
cd "$PROJECT_ROOT/BenmansourHassaniYahya_MVC" || { echo "❌ Répertoire non trouvé"; exit 1; }

# Restaurer les dépendances
echo ""
echo "✓ Restauration des dépendances..."
dotnet restore

# Nettoyer les builds précédentes
echo ""
echo "✓ Nettoyage..."
dotnet clean

# Construire
echo ""
echo "✓ Compilation..."
dotnet build || { echo "❌ Erreur de compilation"; exit 1; }

# Lancer l'application
echo ""
echo "✅ Lancement de l'application..."
echo "   L'application sera disponible à: https://localhost:5001"
echo ""
echo "   Utilisateur par défaut:"
echo "   Email: admin@pharmatech.com"
echo "   Mot de passe: password123"
echo ""
echo "   Appuyez sur Ctrl+C pour arrêter"
echo ""

dotnet run
