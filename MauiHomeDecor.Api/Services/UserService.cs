using MauiHomeDecor.Api.Data;
using MauiHomeDecor.Api.Data.Entities;
using MauiHomeDecor.Shared.Dtos;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace MauiHomeDecor.Api.Services
{
    public class UserService
    {
        private readonly DataContext _db;
        private IPasswordHasher<User> _passwordHasher;
        public UserService(DataContext db, IPasswordHasher<User> passwordHasher)
        {
            _db = db;
            _passwordHasher = passwordHasher;
        }

        public async Task<ApiResult> SaveAddressAsync(AddressDto dto, int userId)
        {
            UserAddress? userAddress = null;
            if (dto.Id == 0)
            {
                userAddress = new UserAddress
                {
                    Address = dto.Address,
                    Id = dto.Id,
                    Name = dto.Name,
                    IsDefault = dto.IsDefault,
                    UserId = userId
                };
                _db.UserAddresses.Add(userAddress);
            }
            else
            {
                userAddress = await _db.UserAddresses.FindAsync(dto.Id);
                if (userAddress is null)
                {
                    return ApiResult.Fail("Invalid Request");
                }

                userAddress.Address = dto.Address;
                userAddress.Name = dto.Name;
                userAddress.IsDefault = dto.IsDefault;

                _db.UserAddresses.Update(userAddress);
                await _db.SaveChangesAsync();
            }
            try
            {
                await _db.SaveChangesAsync();
                return ApiResult.Success();
            }
            catch (Exception ex)
            {
                return ApiResult.Fail(ex.Message);
            }
        }


        public async Task<AddressDto[]> GetAddressesAsync(int userId)
        {
            return await _db.UserAddresses.AsNoTracking()
                 .Where(a => a.UserId == userId)
                 .Select(a => new AddressDto
                 {
                     Id = a.Id,
                     Name = a.Name,
                     IsDefault = a.IsDefault,
                     Address = a.Address,

                 }).ToArrayAsync();
        }

        public async Task<ApiResult> ChangePasswordAsync(ChangePasswordDto dto, int userId)
        {
            try
            {
                var user = await _db.Users.FindAsync(userId);
                if (user is null)
                    return ApiResult.Fail("User does not exist...");

                var verificationResult = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, dto.CurrentPassword);
                if (verificationResult != PasswordVerificationResult.Success)
                    return ApiResult.Fail("Incorrect Password");

                user.PasswordHash = _passwordHasher.HashPassword(user, dto.NewPassword);
                _db.Users.Update(user);
                 await _db.SaveChangesAsync();
                return ApiResult.Success();
            }
            catch (Exception ex)
            {
                return ApiResult.Fail(ex.Message);
            }
        }

    }
}
