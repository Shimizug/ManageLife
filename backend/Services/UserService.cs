namespace backend.Services;

using backend.Application.Interfaces;
using backend.Dtos;
using backend.Entities;
using backend.Repositories.Interfaces;
using backend.Services.Interfaces;
using Microsoft.AspNetCore.Identity;

/// <summary>
/// ユーザサービスクラス
/// </summary>
public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher<UserEntity> _passwordHasher;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;
    private readonly ILogger<UserService> _logger;

    /// <summary>
    /// コンストラクタ
    /// </summary>
    /// <param name="userRepository">ユーザリポジトリ</param>
    /// <param name="passwordHasher">パスワードハッシュ化</param>
    /// <param name=">">トークン生成器</param>
    /// <param name="logger">ロガー</param>
    public UserService(IUserRepository userRepository, IPasswordHasher<UserEntity> passwordHasher, IJwtTokenGenerator jwtTokenGenerator, ILogger<UserService> logger)
    {
        this._userRepository = userRepository;
        this._passwordHasher = passwordHasher;
        this._jwtTokenGenerator = jwtTokenGenerator;
        this._logger = logger;
    }

    /// <summary>
    /// ログイン処理
    /// </summary>
    /// <param name="loginDto">ログイン処理DTO</param>
    /// <returns>JWT</returns>
    public async Task<string> LoginAsync(LoginDto loginDto)
    {
        var userEntity = await this._userRepository.FetchByMailAddressAsync(loginDto.MailAddress);
        if (userEntity is null)
        {
            this._logger.LogWarning($"メールアドレスに紐づくユーザは存在しません。mailAddress{loginDto.MailAddress}");
            return null;
        }

        var result = this._passwordHasher.VerifyHashedPassword(
            userEntity,
            userEntity.PasswordHash,
            loginDto.Password
            );
        
        if (result == PasswordVerificationResult.Failed)
        {
            this._logger.LogWarning("ログイン失敗：パスワード不一致 mailAddress={MailAddress}", loginDto.MailAddress);
            return null;
        }

        return this._jwtTokenGenerator.GenerateToken(userEntity);
    }
}
