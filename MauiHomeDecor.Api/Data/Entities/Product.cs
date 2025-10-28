using Microsoft.Identity.Client;
using System.ComponentModel.DataAnnotations;

namespace MauiHomeDecor.Api.Data.Entities
{
    public class Product
    {
        public int Id { get; set; }
        [Required, MaxLength(50)]
        public string Name { get; set; }
        [Required, MaxLength(200)]
        public string ImageUrl { get; set; }
        public decimal Price { get; set; }
        public string Unit { get; set; }

        public static Product[] SeedProductData()
        {
            const string ImageUrlPrefix = "https://github.com/Shazia72/HomeDecorMauiAppImages/tree/main/";

            Product[] products = [
               new () { Id = 1, Name = "Avocado", ImageUrl = $"{ImageUrlPrefix}Kitchen/img1", Unit = "each", Price = 1.99m },
            new () { Id = 2, Name = "Beet", ImageUrl = $"{ImageUrlPrefix}Kitchen/img2", Unit = "each", Price = 0.99m },
            new () { Id = 3, Name = "Bell Pepper", ImageUrl = $"{ImageUrlPrefix}Kitchen/img3", Unit = "each", Price = 1.50m },
            new () { Id = 4, Name = "Broccoli", ImageUrl = $"{ImageUrlPrefix}Kitchen/img3", Unit = "each", Price = 2.00m },
            new () { Id = 5, Name = "Cabbage", ImageUrl = $"{ImageUrlPrefix}Kitchen/img4", Unit = "each", Price = 1.20m },
            new () { Id = 6, Name = "Capsicum", ImageUrl = $"{ImageUrlPrefix}Kitchen/img5", Unit = "each", Price = 1.80m },
            new () { Id = 7, Name = "Carrot", ImageUrl = $"{ImageUrlPrefix}Kitchen/img6", Unit = "each", Price = 0.80m },
            new () { Id = 8, Name = "Cauliflower", ImageUrl = $"{ImageUrlPrefix}Kitchen/img7", Unit = "each", Price = 2.50m },
            new () { Id = 9, Name = "Coriander", ImageUrl = $"{ImageUrlPrefix}Kitchen/img8", Unit = "each", Price = 0.70m },
            new () { Id = 10, Name = "Corn", ImageUrl = $"{ImageUrlPrefix}Bedroom/img1", Unit = "each", Price = 1.00m },
            new () { Id = 11, Name = "Cucumber", ImageUrl = $"{ImageUrlPrefix}Bedroom/img2", Unit = "each", Price = 0.90m },
            new () { Id = 12, Name = "Eggplant", ImageUrl = $"{ImageUrlPrefix}Bedroom/img3", Unit = "each", Price = 1.75m },
            new () { Id = 13, Name = "Farmer", ImageUrl = $"{ImageUrlPrefix}Bedroom/img4", Unit = "each", Price = 5.00m },
            new () { Id = 14, Name = "Ginger", ImageUrl = $"{ImageUrlPrefix}Bedroom/img5", Unit = "each", Price = 2.20m },
            new () { Id = 15, Name = "Green Beans", ImageUrl = $"{ImageUrlPrefix}Bedroom/img6", Unit = "each", Price = 1.60m },
            new () { Id = 16, Name = "Ladyfinger", ImageUrl = $"{ImageUrlPrefix}Bathroom/img1", Unit = "each", Price = 1.10m },
            new () { Id = 17, Name = "Lettuce", ImageUrl = $"{ImageUrlPrefix}Bathroom/img2", Unit = "each", Price = 1.30m },
            new () { Id = 18, Name = "Mushroom", ImageUrl = $"{ImageUrlPrefix}Bathroom/img3", Unit = "each", Price = 2.80m },
            new () { Id = 19, Name = "Onion", ImageUrl = $"{ImageUrlPrefix}Bathroom/img4", Unit = "each", Price = 0.60m },
            new () { Id = 20, Name = "Pea", ImageUrl = $"{ImageUrlPrefix}Bathroom/img5", Unit = "each", Price = 1.40m },
            new () { Id = 21, Name = "Potato", ImageUrl = $"{ImageUrlPrefix}Bathroom/img6", Unit = "each", Price = 0.50m },
            new () { Id = 22, Name = "Pumpkin", ImageUrl = $"{ImageUrlPrefix}Bathroom/img7", Unit = "each", Price = 3.00m },
            new () { Id = 23, Name = "Radish", ImageUrl = $"{ImageUrlPrefix}Bathroom/img8", Unit = "each", Price = 0.85m }
                ];

            return products; 
        }
    }
}
