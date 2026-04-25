namespace backend.Controllers;

using AutoMapper;
using backend.Dtos;
using backend.Requests;
using backend.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class LoginController : BaseController
{
    private readonly IUserService _userService;
    private readonly IMapper _mapper;
    private readonly ILogger<LoginController> _logger;

    /// <summary>
    /// コンストラクタ
    /// </summary>
    /// <param name="userService">ユーザサービス</param>
    /// <param name="mapper"マッパー</param>
    /// <param name="logger">ロガー</param>
    public LoginController(
        IUserService userService,
        IMapper mapper,
        ILogger<LoginController> logger)
    {
        this._userService = userService;
        this._mapper = mapper;
        this._logger = logger;
    }

    /// <summary>
    /// ログイン処理
    /// </summary>
    /// <param name="loginRequest">リクエスト</param>
    /// <returns>処理結果</returns>
    [AllowAnonymous]
    [HttpPost]
    public async Task<IActionResult> LogIn([FromBody] LoginRequests loginRequest)
    {
        try
        {
            var loginDto =  _mapper.Map<LoginDto>(loginRequest);
            var token = await this._userService.LoginAsync(loginDto);
            if (token is null)
            {
                return this.Unauthorized("メールアドレスまたはパスワードが正しくありません。");
            }
            return this.Ok(new { token });
        }
        catch (Exception ex)
        {
            this._logger.LogError(ex, "ログイン処理でエラーが発生しました。");
            return this.BadRequest();
        }
    }
}