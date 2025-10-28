using MauiHomeDecor.Api.Services;
using MauiHomeDecor.Shared.Dtos;
using MauiHomeDecor.Shared.Extensions;
using System.Security.Claims;

namespace MauiHomeDecor.Api.EndPoints
{
    public static class OrderEndPoints
    {
        public static IEndpointRouteBuilder MapOrderEndPoints(this IEndpointRouteBuilder app)
        {
            var orderGroup = app.MapGroup("/api/orders")
                .RequireAuthorization()
                .WithTags("Orders");

            orderGroup.MapPost("/place-order", async (PlaceOrderDto dto, OrderService service, ClaimsPrincipal claim) =>
            {
                return Results.Ok(await service.PlaceOrderAsync(dto, claim.GetUserId()));
            })
                .Produces<ApiResult>()
                .WithName("Place-Order");

            orderGroup.MapGet("/users/{userId:int}", async (int userId, int startIndex, int pageSize, OrderService service, ClaimsPrincipal claim) =>
            {
                if (userId != claim.GetUserId())
                    return Results.Unauthorized();
                return Results.Ok(await service.GetUserOrdersAsync(claim.GetUserId(), startIndex, pageSize));
            })
                .Produces<OrderDto[]>()
                .WithName("Get-User-Orders");

            orderGroup.MapGet("/users/{userId:int}/orders/{orderId:int}/items", async (int userId, int orderId, OrderService service, ClaimsPrincipal claim) =>
            {
                if (userId != claim.GetUserId())
                    return Results.Unauthorized();
                return Results.Ok(await service.GetUserOrderItemsAsync(claim.GetUserId(), orderId));
            })
                .Produces<OrderItemDto[]>()
               .WithName("Get-User-Orders-Items");

            return app;
        }
    }
}
