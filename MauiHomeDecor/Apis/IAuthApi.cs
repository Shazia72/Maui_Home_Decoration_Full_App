using MauiHomeDecor.Shared.Dtos;
using Refit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MauiHomeDecor.Apis
{
    public interface IAuthApi
    {
        [Post("/api/auth/register")]
        Task<ApiResult> RegisterAsync(UserDto dto);

        [Post("/api/auth/login")]
        Task<ApiResult<LoggedInUser>> LoginAsync(LoginDto dto);
    }
}
