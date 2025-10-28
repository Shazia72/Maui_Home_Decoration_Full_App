using MauiHomeDecor.Api.Data;
using MauiHomeDecor.Api.Data.Entities;
using MauiHomeDecor.Api.EndPoints;
using MauiHomeDecor.Api.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddDbContextPool<DataContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("HomeDecorationConnStr"));
});

builder.Services.AddTransient<UserService>();
builder.Services.AddTransient<AuthService>();
builder.Services.AddTransient<ProductService>();
builder.Services.AddTransient<OrderService>();
builder.Services.AddTransient<IPasswordHasher<User>, PasswordHasher<User>>();

builder.Services.AddAuthentication( options => 
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
    .AddJwtBearer( options =>
    {
        var issuer = builder.Configuration.GetValue<string>("Jwt:Issuer");
        var secretKey = builder.Configuration.GetValue<string>("Jwt:SecretKey");
        var securityKey = System.Text.Encoding.UTF8.GetBytes(secretKey);
        var symmetricKey = new SymmetricSecurityKey(securityKey);

        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidIssuer = issuer,
            ValidateIssuer = true,
            IssuerSigningKey = symmetricKey,
            ValidateIssuerSigningKey = true,
            ValidateAudience = false

        };
    });
builder.Services.AddAuthorization();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    //AutoMigrationDb(app.Services);
}

app.UseHttpsRedirection();

app.UseAuthentication()
    .UseAuthorization();

app.MapAuthEndPoints()
    .MapUserEndPoints()
    .MapOrderEndPoints()
    .MapProductEndPoints();

app.Run();

// this method will run if there are only pending migrations only for Develop not Prod
//static void AutoMigrationDb(IServiceProvider sp)
//{
//    using var scope = sp.CreateScope();
//    var context = scope.ServiceProvider.GetRequiredService<DataContext>();
//    if(context.Database.GetAppliedMigrations().Any())
//        context.Database.Migrate();
//}