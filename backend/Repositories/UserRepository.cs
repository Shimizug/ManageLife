namespace backend.Repositories;

using backend.Entities;
using backend.Repositories.Interfaces;
using Dapper;
using System.Data;

public class UserRepository : IUserRepository
{
    private readonly IDbConnection _connection;
    private readonly ILogger<IUserRepository> _logger;

    /// <summary>
    /// コンストラクタ
    /// </summary>
    /// <param name="connection">コネクション</param>
    public UserRepository(IDbConnection connection, ILogger<IUserRepository> logger)
    {
        this._connection = connection;
        this._logger = logger;
    }

    /// <summary>
    /// メールアドレスでユーザ情報取得
    /// </summary>
    /// <param name="mailAddress">メールアドレス</param>
    /// <returns>ユーザ情報</returns>
    public async Task<UserEntity?> FetchByMailAddressAsync(string mailAddress)
    {
        var sqlBuilder = new SqlBuilder();

        var template = sqlBuilder.AddTemplate("SELECT /**select**/ FROM m_user /**where**/ LIMIT 1;");

        sqlBuilder
            .Select("user_id AS UserId")
            .Select("mail_address AS MailAddress")
            .Select("password_hash AS PasswordHash")
            .Select("is_active AS IsActive")
            .Select("support_character_id AS SupportCharacterId")
            .Select("icon AS Icon")
            .Select("entry_user_id AS EntryUserId")
            .Select("update_user_id AS UpdateUserId")
            .Select("created_at AS CreatedAt")
            .Select("updated_at AS UpdatedAt");

        sqlBuilder
            .Where("mail_address = @MailAddress")
            .Where("is_active = TRUE");

        this._logger.LogInformation($"UserRepository.FetchByMailAddressAsync(mailAddress:{mailAddress}");
        this._logger.LogInformation($"sql:{template.RawSql}");

        return await _connection.QueryFirstOrDefaultAsync<UserEntity>(template.RawSql, new { MailAddress = mailAddress });
    }
}
