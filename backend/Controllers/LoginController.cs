namespace backend.Controllers;

using backend.Requests;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class LoginController : ControllerBase
{
    private readonly IUserService userService;
    private readonly ILogger<LoginController> logger;

    /// <summary>
    /// コンストラクタ
    /// </summary>
    /// <param name="userService">ユーザサービス</param>
    /// <param name="logger">ロガー</param>
    public LoginController(
        IUserService userService,
        ILogger<LoginController> logger)
    {
        this.userService = userService;
        this.logger = logger;
    }

    /// <summary>
    /// ログイン処理
    /// </summary>
    /// <param name="loginRequest">リクエスト</param>
    /// <returns>処理結果</returns>
    [AllowAnonymous]
    [HttpPost]
    public async Task<IActionResult> LogIn([FromBody] LoginRequest loginRequest)
    {
        try
        {
            await this.userService.Login(loginRequest);
            return this.Ok();
        }
        catch (Exception ex)
        {
            this.logger.LogError(ex, "ログイン処理でエラーが発生しました。");
            return this.BadRequest();
        }
    }
}