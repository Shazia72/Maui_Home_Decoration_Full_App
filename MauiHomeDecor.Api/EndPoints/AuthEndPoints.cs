using MauiHomeDecor.Api.Services;
using MauiHomeDecor.Shared.Dtos;

namespace MauiHomeDecor.Api.EndPoints
{
    public static class AuthEndPoints
    {
        public static IEndpointRouteBuilder MapAuthEndPoints(this IEndpointRouteBuilder app)
        {
            var authGroup = app.MapGroup("/api/auth").WithTags("Auth");

            authGroup.MapPost("/register", async (UserDto dto, AuthService service) =>
            {
                return Results.Ok(await service.RegisterAsync(dto));
            })
                .Produces<ApiResult>()
                .WithTags("Register");

            authGroup.MapPost("/login", async (LoginDto dto, AuthService service) =>
            {
                return Results.Ok(await service.LoginAsync(dto));
                //if (!result.IsSuccess)
                //{
                //    Results.NotFound(result.Error);
                //    //return;
                //}
                //else
                //{
                //    Results.Ok(result.data);
                //}
            })
                .Produces<ApiResult<LoggedInUser>>()
                .WithTags("Login");

            return app;
        }
    }
}
