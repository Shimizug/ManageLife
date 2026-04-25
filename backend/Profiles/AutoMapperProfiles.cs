namespace backend.Profiles;

using AutoMapper;
using backend.Dtos;
using backend.Requests;

/// <summary>
/// AutoMapperの設定クラス
/// </summary>
public class AutoMapperProfiles : Profile
{   
    /// <summary>
    /// コンストラクタ
    /// </summary>
    public AutoMapperProfiles()
    {
        CreateMap<LoginRequests, LoginDto>();
    }
}
