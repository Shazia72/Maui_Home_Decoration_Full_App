namespace MauiHomeDecor.Shared.Dtos
{
    public record PlaceOrderDto(int UserAddressId,string Address, string AddressName, OrderItemSaveDto[] items);
}
