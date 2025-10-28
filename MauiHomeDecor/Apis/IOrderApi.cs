using MauiHomeDecor.Shared.Dtos;
using Refit;

namespace MauiHomeDecor.Apis
{
    [Headers("Authorization: Bearer ")]
    public interface IOrderApi
    {
        [Post("/api/order/place-order")]
        Task<ApiResult> PlaceOrderAsync(PlaceOrderDto dto);

        [Get("/api/order/users/{userId}")]
        Task<OrderDto[]> GetUserOrdersAsync(int userId, int startIndex, int pageSize);

        [Get("/api/order/users/{userId}/orders/{orderId}/items")]
        Task<ApiResult<OrderItemDto[]>> GetUserOrderItemsAsync(int orderId, int userId);
    }
}
