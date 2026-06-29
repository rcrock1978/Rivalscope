#!/bin/bash
set -e

echo "=== Rivalscope Database Migration ==="

cd "$(dirname "$0")/.."

echo "Creating initial migration..."
dotnet ef migrations add InitialCreate \
    --project src/Rivalscope.Infrastructure \
    --startup-project src/Rivalscope.WebApi \
    --output-dir Persistence/Migrations

echo "Applying migrations..."
dotnet ef database update \
    --project src/Rivalscope.Infrastructure \
    --startup-project src/Rivalscope.WebApi

echo "Migration complete."
