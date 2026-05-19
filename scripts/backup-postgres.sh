#!/usr/bin/env sh
set -eu

mkdir -p backups
docker compose exec -T sultana-staff-db pg_dump \
  -U "${POSTGRES_USER:-sultana}" \
  -d "${POSTGRES_DB:-sultana_staff_planner}" \
  > "backups/sultana_staff_$(date +%Y%m%d_%H%M%S).sql"
