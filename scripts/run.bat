@echo off
setlocal
set "PROJECT_ROOT=%~dp0.."

echo ================================
echo    PharmaMgt - Docker
echo ================================

docker info >nul 2>&1
if errorlevel 1 (
    echo Docker Desktop n'est pas demarre.
    pause
    exit /b 1
)

cd /d "%PROJECT_ROOT%"
docker compose -f docker/docker-compose.yml up --build -d
if errorlevel 1 (
    echo [ERREUR] Impossible de demarrer Docker Compose
    pause
    exit /b 1
)

echo.
echo L'application sera disponible a: http://localhost:8080
echo Email: admin@pharmatech.com
echo Mot de passe: PharmaMgt!2026
pause
