using MauiHomeDecor.Api.Services;
using MauiHomeDecor.Shared.Dtos;
using MauiHomeDecor.Shared.Extensions;
using System.Security.Claims;

namespace MauiHomeDecor.Api.EndPoints
{
    public static class UserEndPoints
    {
        public static IEndpointRouteBuilder MapUserEndPoints(this IEndpointRouteBuilder app)
        {
            var userGroup = app.MapGroup("/api/user")
                .RequireAuthorization()
                .WithTags("Users");

            userGroup.MapPost("/addresses", async (AddressDto dto, UserService service, ClaimsPrincipal claim) =>
            {
                return Results.Ok(await service.SaveAddressAsync(dto, claim.GetUserId()));
            }
                ).Produces<ApiResult>()
                .WithName("Save-Address");

            userGroup.MapGet("/addresses", async (UserService service, ClaimsPrincipal claim) =>
            {
                return Results.Ok(await service.GetAddressesAsync(claim.GetUserId()));
            }
                ).Produces<AddressDto[]>()
                .WithName("Get-Addresses");

            userGroup.MapPost("/change-password", async (ChangePasswordDto dto, UserService service, ClaimsPrincipal claim) =>
            {
                return Results.Ok(await service.ChangePasswordAsync(dto, claim.GetUserId()));
            }
                ).Produces<ApiResult>()
                .WithName("Change-Password");
            return app;
        }
    }
}
