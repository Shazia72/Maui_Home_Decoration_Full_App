using MauiHomeDecor.Data;
using MauiHomeDecor.Shared.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MauiHomeDecor.Services
{
    public class CartService
    {
        public List<CartModel> Items = new ();

        public int Count {  get; private set; }
        public string CountDisplay => Count < 100 ? $"{Count}" : "99+";

        public event Action? CartCountChanged;

        public decimal TotalAmount => Items.Sum(i => i.Amount);
        public void IncreaseQuantityAsync(ProductDto product)
        {
            var cartItem = Items.FirstOrDefault(p => p.ProductId == product.Id);
            if (cartItem is  null) 
            { 
                cartItem = CartModel.FromDto(product);
                Items.Add(cartItem);
            }
            else{
                cartItem.Quantity = product.Quantity;
            }
            NotifyCountChanged();
        }
        public void DecreaseQuantityAsync(ProductDto product)
        {
            var cartItem = Items.FirstOrDefault(p => p.ProductId == product.Id);
            if (cartItem is null)
            {
                return;
            }
            else
            {
                cartItem.Quantity = product.Quantity;
                if (cartItem.Quantity == 0) 
                { 
                    Items.Remove(cartItem);
                }
            }
            NotifyCountChanged();
        }
        public void IncreaseCartItemQuantity(CartModel cartItem)
        {
            cartItem.Quantity++;
            NotifyCountChanged();
        }
        public void DecreaseCartItemQuantity(CartModel cartItem)
        {
            cartItem.Quantity--;
            if (cartItem.Quantity == 0)
            {
                Items.Remove(cartItem);
            }
            NotifyCountChanged();
        }
        private void NotifyCountChanged()
        {
            Count = Items.Sum(i => i.Quantity);
            CartCountChanged?.Invoke();
        }
        
        public async Task RemoveItem(CartModel cartItem)
        {
            Items.Remove(cartItem);
            NotifyCountChanged();
            await MauiInterop.ShowToastAsync("Item Removed");
        }

        public async Task ClearCartAsync()
        {

            if (Items.Count == 0) return;
            if( await MauiInterop.ConfirmAsync("Do you want to clear the cart?", "Confirm?"))
            {
                Items.Clear();
                NotifyCountChanged();
                await MauiInterop.ShowToastAsync("Cart Cleared");
            }

        } 
    
    }
}
