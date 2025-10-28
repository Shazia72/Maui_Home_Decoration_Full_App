using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MauiHomeDecor.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class Init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ImageUrl = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Unit = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Mobile = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Orders",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    OrderDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TotalAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Remarks = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Status = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    UserAddressId = table.Column<int>(type: "int", nullable: false),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AddressName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TotalItems = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Orders_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserAddresses",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    Address = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsDefault = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserAddresses", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserAddresses_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OrderItems",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderId = table.Column<int>(type: "int", nullable: false),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    ProductName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ProductPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    Unit = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ProductImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OrderItems_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OrderItems_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "ImageUrl", "Name", "Price", "Unit" },
                values: new object[,]
                {
                    { 1, "https://github.com/Shazia72/HomeDecorMauiAppImages/tree/main/Kitchen/img1.png", "Avocado", 1.99m, "each" },
                    { 2, "https://github.com/Shazia72/HomeDecorMauiAppImages/tree/main/Kitchen/img2", "Beet", 0.99m, "each" },
                    { 3, "https://github.com/Shazia72/HomeDecorMauiAppImages/tree/main/Kitchen/img3", "Bell Pepper", 1.50m, "each" },
                    { 4, "https://github.com/Shazia72/HomeDecorMauiAppImages/tree/main/Kitchen/img3", "Broccoli", 2.00m, "each" },
                    { 5, "https://github.com/Shazia72/HomeDecorMauiAppImages/tree/main/Kitchen/img4", "Cabbage", 1.20m, "each" },
                    { 6, "https://github.com/Shazia72/HomeDecorMauiAppImages/tree/main/Kitchen/img5", "Capsicum", 1.80m, "each" },
                    { 7, "https://github.com/Shazia72/HomeDecorMauiAppImages/tree/main/Kitchen/img6", "Carrot", 0.80m, "each" },
                    { 8, "https://github.com/Shazia72/HomeDecorMauiAppImages/tree/main/Kitchen/img7", "Cauliflower", 2.50m, "each" },
                    { 9, "https://github.com/Shazia72/HomeDecorMauiAppImages/tree/main/Kitchen/img8", "Coriander", 0.70m, "each" },
                    { 10, "https://github.com/Shazia72/HomeDecorMauiAppImages/tree/main/Bedroom/img1", "Corn", 1.00m, "each" },
                    { 11, "https://github.com/Shazia72/HomeDecorMauiAppImages/tree/main/Bedroom/img2", "Cucumber", 0.90m, "each" },
                    { 12, "https://github.com/Shazia72/HomeDecorMauiAppImages/tree/main/Bedroom/img3", "Eggplant", 1.75m, "each" },
                    { 13, "https://github.com/Shazia72/HomeDecorMauiAppImages/tree/main/Bedroom/img4", "Farmer", 5.00m, "each" },
                    { 14, "https://github.com/Shazia72/HomeDecorMauiAppImages/tree/main/Bedroom/img5", "Ginger", 2.20m, "each" },
                    { 15, "https://github.com/Shazia72/HomeDecorMauiAppImages/tree/main/Bedroom/img6", "Green Beans", 1.60m, "each" },
                    { 16, "https://github.com/Shazia72/HomeDecorMauiAppImages/tree/main/Bathroom/img1", "Ladyfinger", 1.10m, "each" },
                    { 17, "https://github.com/Shazia72/HomeDecorMauiAppImages/tree/main/Bathroom/img2", "Lettuce", 1.30m, "each" },
                    { 18, "https://github.com/Shazia72/HomeDecorMauiAppImages/tree/main/Bathroom/img3", "Mushroom", 2.80m, "each" },
                    { 19, "https://github.com/Shazia72/HomeDecorMauiAppImages/tree/main/Bathroom/img4", "Onion", 0.60m, "each" },
                    { 20, "https://github.com/Shazia72/HomeDecorMauiAppImages/tree/main/Bathroom/img5", "Pea", 1.40m, "each" },
                    { 21, "https://github.com/Shazia72/HomeDecorMauiAppImages/tree/main/Bathroom/img6", "Potato", 0.50m, "each" },
                    { 22, "https://github.com/Shazia72/HomeDecorMauiAppImages/tree/main/Bathroom/img7", "Pumpkin", 3.00m, "each" },
                    { 23, "https://github.com/Shazia72/HomeDecorMauiAppImages/tree/main/Bathroom/img8", "Radish", 0.85m, "each" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_OrderItems_OrderId",
                table: "OrderItems",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderItems_ProductId",
                table: "OrderItems",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_UserId",
                table: "Orders",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_UserAddresses_UserId",
                table: "UserAddresses",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OrderItems");

            migrationBuilder.DropTable(
                name: "UserAddresses");

            migrationBuilder.DropTable(
                name: "Orders");

            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
