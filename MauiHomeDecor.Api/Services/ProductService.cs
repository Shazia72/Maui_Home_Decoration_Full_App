using MauiHomeDecor.Api.Data;
using MauiHomeDecor.Shared.Dtos;
using Microsoft.EntityFrameworkCore;

namespace MauiHomeDecor.Api.Services
{
    public class ProductService
    {
        private readonly DataContext _db;
        public ProductService(DataContext db)
        {
            _db = db;
        }

        public async Task<ProductDto[]> GetProductsAsync()
        {
           return await _db.Products.AsNoTracking().Select(p => new ProductDto
            {
                Id = p.Id,
                Name = p.Name,
                ImageUrl = p.ImageUrl,
                Price = p.Price,
                Unit = p.Unit
            }).ToArrayAsync();
        }
    }
}
