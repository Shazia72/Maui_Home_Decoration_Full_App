using MauiHomeDecor.Api.Data;
using MauiHomeDecor.Api.Data.Entities;
using MauiHomeDecor.Shared.Dtos;
using Microsoft.EntityFrameworkCore;

namespace MauiHomeDecor.Api.Services
{
    public class OrderService
    {
        private readonly DataContext _db;
        public OrderService(DataContext db)
        {
            _db = db;
        }

        public async Task<ApiResult> PlaceOrderAsync(PlaceOrderDto dto, int userId)
        {
            if(dto.items == null)
                return ApiResult.Fail("Order must contain item...");

            var productIds = dto.items.Select(x => x.ProductId).ToList(); //Change HashSet into ToList()
            var products = await _db.Products
                .Where(p => productIds.Contains(p.Id))
                .ToDictionaryAsync(p=> p.Id);
            if (products.Count == dto.items.Length) 
            {
                return ApiResult.Fail("Some Products are not available...");
            }

            var orderItems = dto.items
                .Select(i => new OrderItem
            {
                ProductId = i.ProductId,
                Quantity = i.Quantity,
                ProductImageUrl= products[i.ProductId].ImageUrl,
                ProductName = products[i.ProductId].Name,
                ProductPrice= products[i.ProductId].Price,
                Unit= products[i.ProductId].Unit,
            }).ToArray();

            var order = new Order
            {
                OrderDate = DateTime.UtcNow,
                UserId = userId,
                Address = dto.Address,
                AddressName = dto.AddressName,
                TotalItems = dto.items.Length,
                TotalAmount = orderItems.Sum(oi => oi.Quantity * oi.ProductPrice),
                Items = orderItems
            };
            try
            {
                _db.Orders.Add(order);
                await _db.SaveChangesAsync();
                return ApiResult.Success();
            }
            catch (Exception ex) 
            { 
                return ApiResult.Fail(ex.Message);
            }
        }
        public async Task<OrderDto[]> GetUserOrdersAsync(int userId, int startIndex, int pageSize) =>  
            await _db.Orders
                .AsNoTracking()
                .Where(a => a.UserId == userId)
                .OrderByDescending(b => b.Id)
                .Skip(startIndex).Take(pageSize)
                .Select(a=> new OrderDto
                {
                    Id = a.Id,
                    Address = a.Address,
                    AddressName = a.AddressName,
                    OrderDate=a.OrderDate,
                    Remarks = a.Remarks,
                    Status = a.Status,
                    TotalAmount = a.TotalAmount,
                    TotalItems = a.TotalItems,
                })
                .ToArrayAsync();

        public async Task<ApiResult<OrderItemDto[]>> GetUserOrderItemsAsync(int orderId, int userId)
        {
            var order = await _db.Orders.AsNoTracking()
                .Include(o=> o.Items)
                .FirstOrDefaultAsync(o=> o.Id == orderId);
            if(order == null)
                return ApiResult<OrderItemDto[]>.Fail("Order is not found");
            if(order.UserId!= userId)
                return ApiResult<OrderItemDto[]>.Fail("Order is not found");

            var items = order.Items
                .Select(oi => new OrderItemDto
                {
                    Id = oi.Id,
                    ProductId = oi.ProductId,
                    ProductImageUrl = oi.ProductImageUrl,
                    ProductPrice = oi.ProductPrice,
                    ProductName = oi.ProductName,
                    Quantity = oi.Quantity,
                    Unit = oi.Unit,
                }).ToArray();

            return ApiResult<OrderItemDto[]>.Success(items);
        }
    }
}
