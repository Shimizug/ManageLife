CREATE SCHEMA IF NOT EXISTS life;
SET search_path = life;

DROP TABLE IF EXISTS m_user CASCADE;
CREATE TABLE IF NOT EXISTS m_user (
    user_id SERIAL PRIMARY KEY,
    mail_address VARCHAR(255) NOT NULL,
    password_hash VARCHAR(255) NOT NULL,
    entry_user_id INTEGER  NOT NULL DEFAULT 0,
    update_user_id INTEGER NOT NULL DEFAULT 0,
    created_at TIMESTAMP WITH TIME ZONE NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP WITH TIME ZONE NOT NULL DEFAULT CURRENT_TIMESTAMP,
    is_active BOOLEAN NOT NULL DEFAULT TRUE,
    support_character_id INTEGER,
    icon BYTEA,
    CONSTRAINT uq_m_user_mail_address UNIQUE (mail_address)
);
COMMENT ON TABLE m_user IS 'ユーザマスタ';
COMMENT ON COLUMN m_user.user_id IS 'ユーザID';
COMMENT ON COLUMN m_user.mail_address IS 'メールアドレス';
COMMENT ON COLUMN m_user.password_hash IS 'パスワードハッシュ';
COMMENT ON COLUMN m_user.entry_user_id IS '登録者ID';
COMMENT ON COLUMN m_user.update_user_id IS '更新者ID';
COMMENT ON COLUMN m_user.created_at IS '登録日時';
COMMENT ON COLUMN m_user.updated_at IS '更新日時';
COMMENT ON COLUMN m_user.is_active IS '有効フラグ';
COMMENT ON COLUMN m_user.support_character_id IS 'サポートキャラクターID';
COMMENT ON COLUMN m_user.icon IS 'アイコン画像バイナリ';

DROP TABLE IF EXISTS m_character CASCADE;
CREATE TABLE IF NOT EXISTS m_character (
    character_id SERIAL PRIMARY KEY,
    last_name VARCHAR(100) NOT NULL,
    first_name VARCHAR(100) NOT NULL,
    image_key VARCHAR(20),
    country_code VARCHAR(2),
    age INTEGER,
    sex VARCHAR(1) NOT NULL DEFAULT '0',
    job VARCHAR(100),
    appearance JSONB,
    hobbies JSONB,
    personality JSONB,
    birthday DATE,
    family_structure TEXT,
    first_person VARCHAR(50),
    player_call_name VARCHAR(100),
    entry_user_id INTEGER NOT NULL DEFAULT 0,
    update_user_id INTEGER NOT NULL DEFAULT 0,
    created_at TIMESTAMP WITH TIME ZONE NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP WITH TIME ZONE NOT NULL DEFAULT CURRENT_TIMESTAMP,
    is_active BOOLEAN NOT NULL DEFAULT TRUE,
    CONSTRAINT chk_m_character_sex CHECK (sex IN ('0','1','2'))
);
COMMENT ON TABLE m_character IS 'キャラクタマスタ';
COMMENT ON COLUMN m_character.character_id IS 'キャラクタID';
COMMENT ON COLUMN m_character.last_name IS '姓';
COMMENT ON COLUMN m_character.first_name IS '名';
COMMENT ON COLUMN m_character.image_key IS '画像キー';
COMMENT ON COLUMN m_character.country_code IS '国コード';
COMMENT ON COLUMN m_character.age IS '年齢';
COMMENT ON COLUMN m_character.sex IS '性別 0:不明、1:男、2:女';
COMMENT ON COLUMN m_character.job IS '職業';
COMMENT ON COLUMN m_character.appearance IS '外見情報(JSON)。画像生成用プロンプトを含む。例: {"prompt":"anime style, long silver hair, blue eyes, white dress","hair_style":"ロング","hair_color":"銀","eye_color":"青","skin_tone":"色白","height_cm":160,"body_type":"細身","fashion":"白いワンピース","accessories":["リボン","ネックレス"],"expression":"やさしい笑顔"}';
COMMENT ON COLUMN m_character.hobbies IS '趣味(JSON)';
COMMENT ON COLUMN m_character.personality IS '性格(JSON)';
COMMENT ON COLUMN m_character.birthday IS '誕生日';
COMMENT ON COLUMN m_character.family_structure IS '家族構成';
COMMENT ON COLUMN m_character.first_person IS '一人称';
COMMENT ON COLUMN m_character.player_call_name IS 'プレイヤーの呼び方';
COMMENT ON COLUMN m_character.entry_user_id IS '登録者ID';
COMMENT ON COLUMN m_character.update_user_id IS '更新者ID';
COMMENT ON COLUMN m_character.created_at IS '登録日時';
COMMENT ON COLUMN m_character.updated_at IS '更新日時';
COMMENT ON COLUMN m_character.is_active IS '有効フラグ';