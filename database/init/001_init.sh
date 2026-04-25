#!/bin/sh
set -eu

echo "[init] start"

export PGPASSWORD="${POSTGRES_PASSWORD}"

run_sql_dir() {
  target_dir="$1"
  label="$2"

  if [ ! -d "$target_dir" ]; then
    echo "[init] skip ${label}: directory not found: $target_dir"
    return
  fi

  echo "[init] run ${label}: $target_dir"

  find "$target_dir" -maxdepth 1 -type f -name '*.sql' | sort | while read -r file
  do
    echo "[init] executing $file"
    psql \
      -v ON_ERROR_STOP=1 \
      -U "${POSTGRES_USER}" \
      -d "${POSTGRES_DB}" \
      -f "$file"
  done
}

run_sql_dir "/db/ddl" "DDL"
run_sql_dir "/db/dml" "DML"

echo "[init] complete"