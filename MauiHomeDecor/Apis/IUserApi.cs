using MauiHomeDecor.Shared.Dtos;
using Refit;

namespace MauiHomeDecor.Apis
{
    [Headers("Authorization: Bearer ")]
    public interface IUserApi
    {
        [Post("/api/user/addresses")]
        Task<ApiResult> SaveAddressAsync(AddressDto dto);

        [Post("/api/user/addresses")]
        Task<AddressDto[]> GetAddressesAsync(int userId);

        [Post("/api/user/change-password")]
        Task<ApiResult> ChangePasswordAsync(ChangePasswordDto dto);
    }
}
