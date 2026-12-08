using Microsoft.OpenApi.Models;
namespace FlashConnect.Extensions
{
    /// <summary>
    /// 允许所有来源的cores配置拓展方法2025-10-20
    /// </summary>
    public static class AllowAllCoreExtensions
    {
        public static IServiceCollection AddAllowAllCors(this IServiceCollection services) 
        {
            services.AddCors(options =>
            {
                options.AddPolicy("AllowAll", builder =>
                {

                        builder.WithOrigins(//允许指定来源,待添加SSL，2026-3-7
                            "https://<WEB_DOMAIN>",
                            "https://<API_DOMAIN>")//注意url末尾不能有斜杠，否则会导致跨域请求失败2026-3-8
                        .AllowAnyMethod()
                        .AllowAnyHeader()
                        .AllowCredentials();

                });
            });
            return services;
        }
    }

    //当使用 AllowCredentials()（允许携带身份凭证）时不能使用 AllowAnyOrigin() 或 WithOrigins("*")
    // 必须显式指定具体的源，或使用 SetIsOriginAllowed(_ => true) 动态绕过

}
