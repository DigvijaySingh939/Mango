using Mango.ShoppingCartAPI.Data;
using Mango.ShoppingCartAPI.Models;
using Mango.ShoppingCartAPI.Models.Dto;
using Mango.Services.Shared.Extensions;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddDbContext<ApplicationDbContext>(option=>
{
    option.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});
builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddAutoMapper(o =>
{
    o.CreateMap<CouponDto, Coupon>().ReverseMap();
});

var jwtOptions = builder.Configuration.GetSection("ApiSettings:JwtOptions");

/* Create extension method (i.e. AddJwtAuthontication) in shared project  for below so that we can use in multiple projects*/
//var secret = jwtOptions.GetValue<string>("Secret");
//var issuer = jwtOptions.GetValue<string>("Issuer");
//var audience = jwtOptions.GetValue<string>("Audience");

//builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
//.AddJwtBearer(options =>
//{
//    options.TokenValidationParameters = new TokenValidationParameters
//    {
//        ValidateIssuer = true,
//        ValidateAudience = true,
//        ValidateLifetime = true,
//        ValidateIssuerSigningKey= true,

//        ValidIssuer = issuer,
//        ValidAudience= audience,
//        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret))

//    };
//});
/* Use extension method from shared project*/
builder.AddJwtAuthontication();



var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
