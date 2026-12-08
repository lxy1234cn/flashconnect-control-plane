using FlashConnect.Interfaces;

namespace FlashConnect.Services
{
    /// <summary>
    /// 槽位心跳超时清理后台服务
    /// 每 10 秒扫描一次，释放心跳超时 40 秒的槽位
    /// </summary>
    public class SlotCleanupService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<SlotCleanupService> _logger;

        public SlotCleanupService(IServiceScopeFactory scopeFactory, ILogger<SlotCleanupService> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("槽位清理服务已启动");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using var scope = _scopeFactory.CreateScope();
                    var slotService = scope.ServiceProvider.GetRequiredService<IWireGuardSlotService>();
                    var released = await slotService.ReleaseExpiredSlotsAsync();
                    if (released > 0)
                    {
                        _logger.LogInformation("释放了 {count} 个超时槽位", released);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "槽位清理异常");
                }

                await Task.Delay(TimeSpan.FromSeconds(10), stoppingToken);
            }
        }
    }
}
