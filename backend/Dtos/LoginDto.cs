namespace backend.Dtos;

/// <summary>
/// ログイン処理のDTO
/// </summary>
public class LoginDto
{
    /// <summary>
    /// メールアドレス
    /// </summary>
    public string MailAddress { get; set; }

    /// <summary>
    /// パスワード
    /// </summary>
    public string Password { get; set; }
}

