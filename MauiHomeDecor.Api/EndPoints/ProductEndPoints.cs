using MauiHomeDecor.Api.Services;
using MauiHomeDecor.Shared.Dtos;

namespace MauiHomeDecor.Api.EndPoints
{
    public static class ProductEndPoints
    {
        public static IEndpointRouteBuilder MapProductEndPoints(this IEndpointRouteBuilder app)
        {
            app.MapGet("/api/products", async (ProductService service)
                => Results.Ok(await service.GetProductsAsync())
                ).Produces<ProductDto[]>()
                .WithName("Products");
            return app;
        }
    }
}
