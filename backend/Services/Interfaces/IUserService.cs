namespace backend.Services.Interfaces;

using backend.Dtos;

// ユーザインターフェース
public interface IUserService
{
    /// <summary>
    /// ログイン処理
    /// </summary>
    /// <param name="loginDto">ログイン処理DTO</param>
    /// <returns>JWT</returns>
    public Task<string> LoginAsync(LoginDto loginDto);
}
