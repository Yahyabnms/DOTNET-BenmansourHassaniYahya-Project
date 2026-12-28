#!/bin/bash
# Lancement SQL Server + application ASP.NET Core (Linux/macOS)

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
PROJECT_ROOT="$(cd "$SCRIPT_DIR/.." && pwd)"

if [ "$1" = "stop" ]; then
    cd "$PROJECT_ROOT" || exit 1
    docker stop pharmamgt-sqlserver >/dev/null 2>&1
    echo "SQL Server Docker arrête."
    exit $?
fi

echo "================================"
echo "   PharmaMgt - Docker"
echo "================================"

docker info >/dev/null 2>&1 || {
    echo "Docker Desktop n'est pas démarré."
    exit 1
}

cd "$PROJECT_ROOT" || exit 1
if [ -n "$(docker ps -aq -f name='^/pharmamgt-sqlserver$')" ]; then
    docker start pharmamgt-sqlserver >/dev/null
else
    docker run -d \
        --name pharmamgt-sqlserver \
        --platform linux/amd64 \
        -e ACCEPT_EULA=Y \
        -e MSSQL_SA_PASSWORD='PharmaMgt!2026' \
        -e MSSQL_PID=Developer \
        -p 1433:1433 \
        -v pharmamgt_sql:/var/opt/mssql \
        mcr.microsoft.com/mssql/server:2022-latest
fi

echo ""
echo "Connexion SQL Server: localhost:1433"
echo "Démarrage de l'application..."

export ASPNETCORE_ENVIRONMENT=Development
export ConnectionStrings__DefaultConnection="Server=localhost,1433;Database=GestionPharmacieDb;User Id=sa;Password=PharmaMgt!2026;TrustServerCertificate=True"
export BootstrapAdmin__Email="admin@pharmatech.com"
export BootstrapAdmin__Password="PharmaMgt!2026"

cd "$PROJECT_ROOT/BenmansourHassaniYahya_MVC" || exit 1
dotnet run --launch-profile http
echo "Email: admin@pharmatech.com"
echo "Mot de passe: PharmaMgt!2026"
