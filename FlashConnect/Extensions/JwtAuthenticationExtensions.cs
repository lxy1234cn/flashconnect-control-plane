using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace FlashConnect.Extensions
{
    public static class JwtAuthenticationExtensions
    {
        public static IServiceCollection AddJwtAuthentication(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            var jwtConfig = configuration.GetSection("Jwt");
            var key = Encoding.UTF8.GetBytes(jwtConfig["Key"]!);


            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.RequireHttpsMetadata = false;//是否使用https，默认false，不使用，如果是使用https，设置为true
                options.SaveToken = true;//是否将 token 保存到当前上下文中，默认 false，不保存，如果是 true，可以通过 HttpContext.GetTokenAsync("access_token") 获取 token
                
                options.MapInboundClaims = false;//使用自定义时取消注释  默认为 true，将 claims 映射到用户标识，不推荐，会导致一些 claim 无法访问，如 ClaimTypes.NameIdentifier

                options.TokenValidationParameters = new TokenValidationParameters//token验证参数
                {
                    ValidateIssuer = true,//是否验证Issuer
                    ValidateAudience = true,//是否验证Audience
                    ValidateLifetime = true,//是否验证过期时间
                    ValidateIssuerSigningKey = true,//是否验证SecurityKey

                    ValidIssuer = jwtConfig["Issuer"],//发行人
                    ValidAudience = jwtConfig["Audience"],//订阅人
                    IssuerSigningKey = new SymmetricSecurityKey(key),//SecurityKey

                    ClockSkew = TimeSpan.Zero,//默认5分钟，设置为0表示不允许过期的token被接受
                    
                    //NameClaimType = "name",
                    RoleClaimType = "role"//使用自定义时取消注释
                };
                // 让 SignalR 能从 query 读取 token
                options.Events = new JwtBearerEvents
                {
                    OnMessageReceived = context =>
                    {
                        var accessToken = context.Request.Query["access_token"];

                        var path = context.HttpContext.Request.Path;

                        if (!string.IsNullOrEmpty(accessToken)
                            && path.StartsWithSegments("/chatHub"))
                        {
                            context.Token = accessToken;
                        }

                        return Task.CompletedTask;
                    }
                };
            });

            services.AddAuthorization();

            return services;
        }
    }
}