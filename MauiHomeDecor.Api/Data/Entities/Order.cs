using MauiHomeDecor.Api.Data.Enums;
using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;

namespace MauiHomeDecor.Api.Data.Entities
{
    public class Order
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public int UserId { get; set; }

        public virtual User User { get; set; }

        public DateTime OrderDate { get; set; }
        public decimal TotalAmount { get; set; }
        [MaxLength(200)]
        public string? Remarks { get; set; }
        [Required, MaxLength(15)]
        public string Status { get; set; } = nameof(OrderStatus.Placed);

        public int UserAddressId { get; set; }
        public string Address { get; set; }
        public string AddressName { get; set; }
        public int TotalItems { get; set; }
        public virtual ICollection<OrderItem> Items { get; set; } = [];
    }
}
