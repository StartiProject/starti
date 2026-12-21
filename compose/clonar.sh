#!/usr/bin/env bash
# Clona os repositórios do sistema ao lado deste, como o docker-compose.yml espera.
# Uso: ./compose/clonar.sh   (a partir da raiz do starti)
set -euo pipefail
cd "$(dirname "$0")/../.."
for repo in starti-api starti-app starti-web starti-cms-api; do
  if [ -d "$repo/.git" ]; then
    echo "$repo já existe, atualizando"
    git -C "$repo" pull --ff-only
  else
    git clone "https://github.com/StartiProject/$repo.git"
  fi
done
