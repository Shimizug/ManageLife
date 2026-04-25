namespace backend.Application.Interfaces;

using backend.Dtos;
using backend.Entities;

/// <summary>
/// JWTトークン生成インターフェース
/// </summary>
public interface IJwtTokenGenerator
{
    /// <summary>
    /// トークン取得
    /// </summary>
    /// <param name="userEntity">ユーザエンティティ</param>
    /// <returns>トークン</returns>
    public string GenerateToken(UserEntity userEntity);
}
