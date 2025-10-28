using System.ComponentModel.DataAnnotations;

namespace MauiHomeDecor.Shared.Dtos
{
    public class OrderItemSaveDto
    {
        [Required]
        public int ProductId { get; set; }
        [Required, Range(0, int.MaxValue)]
        public int Quantity { get; set; }
    }
}
