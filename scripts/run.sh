#!/bin/bash
# Lancement Docker - PharmaMgt (Linux/macOS)

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
PROJECT_ROOT="$(cd "$SCRIPT_DIR/.." && pwd)"

echo "================================"
echo "   PharmaMgt - Docker"
echo "================================"

docker info >/dev/null 2>&1 || {
    echo "Docker Desktop n'est pas démarré."
    exit 1
}

cd "$PROJECT_ROOT" || exit 1
docker compose -f docker/docker-compose.yml up --build -d

echo ""
echo "L'application sera disponible à: http://localhost:8080"
echo "Email: admin@pharmatech.com"
echo "Mot de passe: PharmaMgt!2026"
