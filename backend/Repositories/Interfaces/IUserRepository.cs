namespace backend.Repositories.Interfaces;

using backend.Entities;

/// <summary>
/// ユーザリポジトリインターフェース
/// </summary>
public interface IUserRepository
{
    /// <summary>
    /// メールアドレスでユーザ情報取得
    /// </summary>
    /// <param name="mailAddress">メールアドレス</param>
    /// <returns>ユーザ情報</returns>
    public Task<UserEntity?> FetchByMailAddressAsync(string mailAddress);
}
