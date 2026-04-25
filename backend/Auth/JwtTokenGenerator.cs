namespace backend.Infrastructure.Auth;
using backend.Application.Interfaces;
using backend.Entities;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

/// <summary>
/// JWTトークン生成クラス
/// </summary>
public class JwtTokenGenerator : IJwtTokenGenerator
{
    /// <summary>
    /// 設定
    /// </summary>
    private readonly IConfiguration _configuration;

    /// <summary>
    /// コンストラクタ
    /// </summary>
    /// <param name="configuration">設定</param>
    public JwtTokenGenerator(IConfiguration configuration)
    {
        this._configuration = configuration;
    }

    /// <summary>
    /// トークン取得
    /// </summary>
    /// <param name="userEntity">ユーザエンティティ</param>
    /// <returns>トークン</returns>
    public string GenerateToken(UserEntity userEntity)
    {
        var keyString = _configuration["Jwt:Key"]
            ?? throw new Exception("JWT Keyが設定されていません");

        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(keyString)
        );

        var credentials = new SigningCredentials(
            key,
            SecurityAlgorithms.HmacSha256
        );

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, userEntity.UserId.ToString()),
            new Claim(ClaimTypes.Email, userEntity.MailAddress)
        };

        var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"],
            audience: _configuration["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddHours(1),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}