using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mango.Services.Shared.Extensions
{
    public static class AuthonticationExtensions
    {

        public static WebApplicationBuilder AddJwtAuthontication(
            this WebApplicationBuilder builder, 
            string  secretConfig = "ApiSettings:jwtOptions:Secret", 
            string issuerConfig = "ApiSettings:jwtOptions:Issuer", 
            string audienceConfig = "ApiSettings:jwtOptions:Audience")
        {
            var secret = builder.Configuration.GetValue<string>(secretConfig);
            var issuer = builder.Configuration.GetValue<string>(issuerConfig);
            var audience = builder.Configuration.GetValue<string>(audienceConfig);

            builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,

                    ValidIssuer = issuer,
                    ValidAudience = audience,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret))

                };
            });

            return builder;
        }

    }
}
