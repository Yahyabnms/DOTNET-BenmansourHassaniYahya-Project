@echo off
setlocal
set "PROJECT_ROOT=%~dp0.."

echo ================================
echo    PharmaMgt - SQL Server + ASP.NET
echo ================================

docker info >nul 2>&1
if errorlevel 1 (
    echo Docker Desktop n'est pas demarre.
    pause
    exit /b 1
)

cd /d "%PROJECT_ROOT%"
set "SQL_CONTAINER="
for /f "delims=" %%i in ('docker ps -aq --filter "name=^/pharmamgt-sqlserver$"') do set "SQL_CONTAINER=%%i"
if not defined SQL_CONTAINER (
    docker run -d --name pharmamgt-sqlserver --platform linux/amd64 -e ACCEPT_EULA=Y -e MSSQL_SA_PASSWORD=PharmaMgt!2026 -e MSSQL_PID=Developer -p 1433:1433 -v pharmamgt_sql:/var/opt/mssql mcr.microsoft.com/mssql/server:2022-latest
) else (
    docker start pharmamgt-sqlserver >nul
)

echo.
set "ASPNETCORE_ENVIRONMENT=Development"
set "ConnectionStrings__DefaultConnection=Server=localhost,1433;Database=GestionPharmacieDb;User Id=sa;Password=PharmaMgt!2026;TrustServerCertificate=True"
set "BootstrapAdmin__Email=admin@pharmatech.com"
set "BootstrapAdmin__Password=PharmaMgt!2026"

cd /d "%PROJECT_ROOT%\BenmansourHassaniYahya_MVC"
dotnet run --launch-profile http
echo Email: admin@pharmatech.com
echo Mot de passe: PharmaMgt!2026
