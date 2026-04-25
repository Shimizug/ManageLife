# frontend

Vuetify CLI によって生成されたプロジェクトです。

---

## ❗️ ドキュメント

* 公式ドキュメント: https://vuetifyjs.com/
* 導入ガイド: https://vuetifyjs.com/en/getting-started/installation/
* コミュニティ: https://community.vuetifyjs.com/
* Issueトラッカー: https://issues.vuetifyjs.com/

---

## 🧱 技術スタック

* フレームワーク: Vue 3 + Vite
* UIライブラリ: Vuetify
* 言語: TypeScript
* パッケージマネージャ: pnpm

---

## 🧭 エントリーポイント

* メインエントリ: `src/main.ts`
* ルートコンポーネント: `src/App.vue`
* グローバルスタイル: `src/styles/`
* プラグイン設定: `src/plugins/`

---

## 📁 ディレクトリ構成

* `src/main.ts` — アプリケーションのエントリーポイント
* `src/App.vue` — ルートコンポーネント
* `src/components/` — 再利用可能なVueコンポーネント
* `src/plugins/` — プラグイン登録・設定
* `src/styles/` — グローバルスタイル・テーマ設定
* `public/` — 静的ファイル

---

## ✨ 有効な機能

* Base構成（最小構成）

---

## 💿 インストール

```bash
pnpm install
```

---

## 🚀 開発サーバー起動

```bash
pnpm dev
```

ブラウザで以下にアクセス:

http://localhost:5173

---

## 🏗️ ビルド

```bash
pnpm build
```

---

## 🧪 利用可能なスクリプト

* `pnpm dev`
* `pnpm build`
* `pnpm preview`
* `pnpm build-only`
* `pnpm type-check`

---

# ================================

# 🔒 ここからプロジェクト独自ルール

# ================================

---

## 🔒 依存関係の管理ルール（重要）

### ✔ バージョンは必ず固定（^禁止）

例:

```json
"vue": "3.4.21"
```

❌ NG例:

```json
"vue": "^3.4.21"
```

---

### ✔ パッケージ追加方法

```bash
pnpm add パッケージ名@バージョン
```

例:

```bash
pnpm add axios@1.6.8
```

---

### ✔ lockファイル

```text
pnpm-lock.yaml
```

* 自動生成ファイル
* **削除禁止**
* **手動編集禁止**
* 必ずGitで管理する

---

## ⚙️ 環境設定ルール

### Nodeバージョン固定

ルートに `.nvmrc` を配置

例:

```text
20.11.1
```

---

### .npmrc設定

```text
save-prefix=''
```

👉 自動で `^` を付けない

---

## 🔄 環境再構築手順

依存関係がおかしくなった場合:

```bash
rm -rf node_modules pnpm-lock.yaml
pnpm install
```

---

## ⚠️ 注意事項

* `pnpm-lock.yaml` が正しい依存状態の基準
* `package.json` は宣言のみ
* チーム開発では必ず lock ファイルを共有すること

---

## 🧠 開発ルール

* VuetifyをベースにUIを構築する
* CSSフレームワークの追加は原則禁止（必要時のみ検討）
* 依存追加時はレビューを通すこと

---

## 💪 Vuetifyへの貢献

* GitHub: https://github.com/vuetifyjs
* スポンサー: https://github.com/sponsors/vuetifyjs
* Open Collective: https://opencollective.com/vuetify

---
