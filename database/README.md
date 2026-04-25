# database セットアップガイド（ManageLife）

---

## 📌 概要

本プロジェクトでは PostgreSQL を Docker で起動し、
DDL / DML を自動実行してデータベースを構築します。

---

## 🧱 構成

```text
database/
├── ddl/        # テーブル・制約定義
├── dml/        # 初期データ
└── init/       # 自動実行スクリプト
```

---

## ⚙️ 使用技術

* PostgreSQL（Docker）
* Docker Compose
* psql（SQL実行）

---

## 🔧 環境変数（.env）

プロジェクトルートに `.env` を配置します。

```env
POSTGRES_DB=managelife
POSTGRES_USER=postgres
POSTGRES_PASSWORD=postgres
POSTGRES_PORT=5432
```

---

## 🐳 Docker設定

`docker-compose.yml`

```yaml
services:
  db:
    image: postgres:16
    container_name: managelife-db
    ports:
      - "${POSTGRES_PORT}:5432"
    environment:
      POSTGRES_DB: ${POSTGRES_DB}
      POSTGRES_USER: ${POSTGRES_USER}
      POSTGRES_PASSWORD: ${POSTGRES_PASSWORD}
    volumes:
      - postgres_data:/var/lib/postgresql/data
      - ./database/ddl:/db/ddl:ro
      - ./database/dml:/db/dml:ro
      - ./database/init:/docker-entrypoint-initdb.d:ro

volumes:
  postgres_data:
```

---

## 🚀 初回起動（DB作成）

```bash
docker compose up -d
```

👉 初回起動時のみ以下が自動実行されます

1. DDL 実行（テーブル作成）
2. DML 実行（初期データ投入）

---

## 🔁 再作成（重要）

DDL変更後は DB を再作成する必要があります。

```bash
docker compose down -v
docker compose up -d
```

---

## ⚙️ 自動実行スクリプト

`database/init/001_init.sh`

```sh
#!/bin/sh
set -eu

echo "[init] start"

export PGPASSWORD="${POSTGRES_PASSWORD}"

run_sql_dir() {
  dir=$1
  label=$2

  echo "[init] run $label"

  find "$dir" -name '*.sql' | sort | while read file
  do
    echo "[init] executing $file"
    psql \
      -v ON_ERROR_STOP=1 \
      -U "$POSTGRES_USER" \
      -d "$POSTGRES_DB" \
      -f "$file"
  done
}

run_sql_dir "/db/ddl" "DDL"
run_sql_dir "/db/dml" "DML"

echo "[init] complete"
```

---

## 🔒 実行順ルール（重要）

SQLはファイル名順に実行されます。

```text
001_create_table.sql
002_create_index.sql
003_create_fk.sql
```

👉 **必ず番号を付けること**

---

## 📦 DDL / DML の役割

| 種類  | 内容             |
| --- | -------------- |
| DDL | テーブル・制約・インデックス |
| DML | 初期データ          |

---

## ⚠️ 注意事項

* `/docker-entrypoint-initdb.d` は **初回のみ実行**
* 途中でエラーが出ると処理は停止
* `ON_ERROR_STOP=1` により失敗時は即終了
* 既存DBには自動適用されない

---

## 🧠 運用ルール

* DDLは**上書き禁止**
* 変更は新しい番号で追加
* DMLは冪等性を意識（再実行可能）
* FKはDDLの後半で作成

---

## 🔄 トラブル対応

### DBが壊れた場合

```bash
docker compose down -v
docker compose up -d
```

---

### SQLエラー確認

```bash
docker logs managelife-db
```

---

## 👍 ベストプラクティス

* テーブル名は `snake_case`
* PKは `xxx_id`
* 日時は `created_at`, `updated_at`
* 論理削除は `deleted_at`

---

## 🚀 次のステップ

* C# から DB 接続
* ログイン機能実装
* Migration 管理（将来）

---
