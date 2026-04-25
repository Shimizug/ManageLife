namespace backend.Requests;

/// <summary>
/// ログイン処理のリクエスト
/// </summary>
public class LoginRequests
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
