@echo off
REM Script de lancement - PharmaMgt (Windows)
REM Utilisation: run.bat

cls
set "PROJECT_ROOT=%~dp0.."

echo ================================
echo    PharmaMgt - Lancement
echo ================================
echo.

REM Verifier .NET
echo * Verification de .NET...
dotnet --version >nul 2>&1
if errorlevel 1 (
	echo [ERREUR] .NET n'est pas installe
	pause
	exit /b 1
)

REM Changer de repertoire
cd /d "%PROJECT_ROOT%\BenmansourHassaniYahya_MVC"
if errorlevel 1 (
	echo [ERREUR] Repertoire non trouve
	pause
	exit /b 1
)

REM Restaurer les dependances
echo.
echo * Restauration des dependances...
dotnet restore
if errorlevel 1 (
	echo [ERREUR] Erreur lors de la restauration
	pause
	exit /b 1
)

REM Nettoyer les builds precedentes
echo.
echo * Nettoyage...
dotnet clean

REM Construire
echo.
echo * Compilation...
dotnet build
if errorlevel 1 (
	echo [ERREUR] Erreur de compilation
	pause
	exit /b 1
)

REM Lancer l'application
echo.
echo [OK] Lancement de l'application...
echo.
echo     L'application sera disponible a: https://localhost:5001
echo.
echo     Utilisateur par defaut:
echo     Email: admin@pharmatech.com
echo     Mot de passe: password123
echo.
echo     Appuyez sur Ctrl+C pour arreter
echo.

dotnet run
pause
