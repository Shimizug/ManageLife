namespace backend.Entities;

/// <summary>
/// ユーザエンティティ
/// </summary>
public class UserEntity
{
    /// <summary>
    /// ユーザID
    /// </summary>
    public int UserId { get; set; }

    /// <summary>
    /// メールアドレス
    /// </summary>
    public string MailAddress { get; set; } = string.Empty;

    /// <summary>
    /// パスワードハッシュ
    /// </summary>
    public string PasswordHash { get; set; } = string.Empty;

    /// <summary>
    /// 有効フラグ
    /// </summary>
    public bool IsActive { get; set; }

    /// <summary>
    /// サポートキャラクターID
    /// </summary>
    public int? SupportCharacterId { get; set; }

    /// <summary>
    /// アイコン（バイナリ）
    /// </summary>
    public byte[]? Icon { get; set; }

    /// <summary>
    /// 登録者ID
    /// </summary>
    public int EntryUserId { get; set; }

    /// <summary>
    /// 更新者ID
    /// </summary>
    public int UpdateUserId { get; set; }

    /// <summary>
    /// 登録日時
    /// </summary>
    public DateTimeOffset CreatedAt { get; set; }

    /// <summary>
    /// 更新日時
    /// </summary>
    public DateTimeOffset UpdatedAt { get; set; }
}