namespace backend.Requests;

/// <summary>
/// ログイン処理のリクエスト
/// </summary>
public class LoginRequest
{
    public string MailAddress { get; set; }
    public string Password { get; set; }
}
