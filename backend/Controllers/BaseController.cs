namespace backend.Controllers;

using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;

/// <summary>
/// コントローラ基底クラス
/// </summary>
public abstract class BaseController : ControllerBase
{
    /// <summary>
    /// ログインユーザID取得
    /// </summary>
    protected int? GetUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);

        if (userIdClaim is null)
        {
            return null;
        }

        return int.Parse(userIdClaim.Value);
    }
}