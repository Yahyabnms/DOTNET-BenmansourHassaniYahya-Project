#!/bin/bash
# Arrêt SQL Server Docker - PharmaMgt (Linux/macOS)

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
PROJECT_ROOT="$(cd "$SCRIPT_DIR/.." && pwd)"

docker stop pharmamgt-sqlserver >/dev/null 2>&1
echo "SQL Server Docker arrête."