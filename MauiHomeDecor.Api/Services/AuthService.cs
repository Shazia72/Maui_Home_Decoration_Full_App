using MauiHomeDecor.Api.Data;
using MauiHomeDecor.Api.Data.Entities;
using MauiHomeDecor.Shared.Dtos;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace MauiHomeDecor.Api.Services
{
    public class AuthService
    {
        private readonly DataContext _db;
        private IPasswordHasher<User> _passwordHasher;
        private IConfiguration _configuration;
        public AuthService(DataContext db, IPasswordHasher<User> passwordHasher, IConfiguration configuration)
        {
            _db = db;
            _passwordHasher = passwordHasher;
            _configuration = configuration;
        }

        public async Task<ApiResult> RegisterAsync(UserDto dto)
        {
            if (await _db.Users.AnyAsync(u=> u.Email== dto.Email))
            {
                return ApiResult.Fail("User is already exists...");
            }
            var user = new User
            {
                Email = dto.Email,
                Name = dto.Name,
                Mobile = dto.Mobile,
            };
            user.PasswordHash = _passwordHasher.HashPassword(user,dto.PasswordHash);

            try
            {
                _db.Users.Add(user);
                await _db.SaveChangesAsync();
                return ApiResult.Success();
            }
            catch (Exception ex)
            {
                return ApiResult.Fail(ex.Message);
            }
        }

        public async Task<ApiResult<LoggedInUser>> LoginAsync(LoginDto dto)
        {
            var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == dto.UserName);
            if (user == null)
            {
                return ApiResult<LoggedInUser>.Fail("User does not exist...");
            }

            var verify = _passwordHasher.VerifyHashedPassword(user,user.PasswordHash, dto.PasswordHash);

            if( verify != PasswordVerificationResult.Success)
            {
                return ApiResult<LoggedInUser>.Fail("Incorrect Password...");
            }
            /// Generate JWT Token
            var jwt = GenerateToken(user);
            var loggedInUser = new LoggedInUser(user.Id, user.Name, user.Email, jwt);

            return ApiResult<LoggedInUser>.Success(loggedInUser);
        }

        private string GenerateToken(User user)
        {
            Claim[] claims = [
                new (ClaimTypes.NameIdentifier, user.Id.ToString()),
                new (ClaimTypes.Name, user.Name),
                new (ClaimTypes.Email, user.Email)
                ];

            var secretKey = _configuration.GetValue<string>("Jwt:SecretKey");
            var securityKey= System.Text.Encoding.UTF8.GetBytes(secretKey);
            var symmetricKey = new SymmetricSecurityKey(securityKey);

            var signingCredentials = new SigningCredentials(symmetricKey,SecurityAlgorithms.HmacSha256);

            var expiresInMinutes = _configuration.GetValue<int>("Jwt:ExpireInMinutes");

            var JwtSecurityToken = new JwtSecurityToken(
                issuer: _configuration.GetValue<string>("Jwt:Issuer"),
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(expiresInMinutes),
                signingCredentials: signingCredentials
                );
            return new JwtSecurityTokenHandler().WriteToken(JwtSecurityToken);
        }
    }
}
