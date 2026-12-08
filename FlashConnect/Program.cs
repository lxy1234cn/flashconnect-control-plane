using Microsoft.EntityFrameworkCore;
using FlashConnect;
using FlashConnect.Configers;
using FlashConnect.Extensions;
using FlashConnect.Interfaces;
using FlashConnect.IRepositories;
using FlashConnect.Repositories;
using FlashConnect.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

//2026-5-28 注册YiPayConfig,易支付
builder.Services.AddOptions<YiPayConfig>();
builder.Services.Configure<YiPayConfig>(builder.Configuration.GetSection("YiPayConfig"));

//2026-5-31 注册AppVersionConfig,版本更新
builder.Services.AddOptions<AppVersionConfig>();
builder.Services.Configure<AppVersionConfig>(builder.Configuration.GetSection("AppVersionConfig"));


//2026-5-28 注册限流中间件配置
builder.Services.AddOptions<RateLimitingMiddlewareConfig>();
builder.Services.Configure<RateLimitingMiddlewareConfig>(builder.Configuration.GetSection("RateLimitingMiddlewareConfig"));


builder.Services.AddDbContext<Datacontext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
    });
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

//使用扩展方法注册JWT认证
builder.Services.AddJwtAuthentication(builder.Configuration);

//配置Swagger支持JWT扩展 2026-5-28
builder.Services.AddSwaggerWithJwt();

//注册仓储 2026-5-29
builder.Services.AddScoped(typeof(IRepositoryBase<>), typeof(RepositoryBase<>));
builder.Services.AddScoped<IAccountRepository, AccountRepository>();
builder.Services.AddScoped<IPackageCategoryRepository, PackageCategoryRepository>();
builder.Services.AddScoped<ITopUpOrderRecordsRepository, TopUpOrderRecordsRepository>();
builder.Services.AddScoped<IAccountTopUpRepository, AccountTopUpRepository>();
builder.Services.AddScoped<IAccountMappingCaptchaRepository, AccountMappingCaptchaRepository>();
builder.Services.AddScoped<IVpsServerRepository, VpsServerRepository>();
builder.Services.AddScoped<IWireGuardSlotRepository, WireGuardSlotRepository>();

//注册服务 2026-5-28

//注册JWT服务 2026-5-28
builder.Services.AddScoped<IJwtService, JwtService>();
//注册限流中间件的后台任务，定时清理过期令牌桶 2026-5-28
builder.Services.AddHostedService<RateLimitCleanupService>();
builder.Services.AddHostedService<SlotCleanupService>();
builder.Services.AddScoped<IPasswordService, PasswordService>();//密码加密 2025-10-1
builder.Services.AddScoped<IIdGenService, IdGenService>();
builder.Services.AddScoped<IConfigService, ConfigService>();//系统配置 2026-5-17

//注册工厂实例IEmailStrategyFactory接口 2025-11-28
builder.Services.AddSingleton<IEmailStrategyFactory, EmailStrategyFactory>();//策略模式，用于邮件模板选择 2025-10-4

//邮件发送服务要在IEmailStrategyFactory之后 2025-10-4
builder.Services.AddScoped<IMailSendService, MailSendService>();

//注册业务服务 2026-5-30
builder.Services.AddScoped<IAccountService, AccountService>();
builder.Services.AddScoped<IPackageService, PackageService>();
builder.Services.AddScoped<ITopUpService, TopUpService>();
builder.Services.AddScoped<IDashboardService, DashboardService>();
builder.Services.AddScoped<ICaptchaService, CaptchaService>();
builder.Services.AddScoped<IWireGuardSlotService, WireGuardSlotService>();
builder.Services.AddScoped<IVpsServerService, VpsServerService>();

//注册跨域扩展
builder.Services.AddAllowAllCors();

var app = builder.Build();

// Configure the HTTP request pipeline.
//if (app.Environment.IsDevelopment())
//{
    app.UseSwagger();
    app.UseSwaggerUI();
//}

app.UseHttpsRedirection();

app.UseCors("AllowAll");

app.UseAuthorization();

app.MapControllers();

app.Run();
