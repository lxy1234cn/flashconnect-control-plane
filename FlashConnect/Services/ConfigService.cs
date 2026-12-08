using FlashConnect.Configers;
using FlashConnect.Entities;
using FlashConnect.Interfaces;
using FlashConnect.IRepositories;
using Microsoft.Extensions.Options;

namespace FlashConnect.Services
{
    /// <summary>
    /// 系统配置服务实现，2026-5-19
    /// </summary>
    public class ConfigService : IConfigService
    {

        public ConfigService()
        {

        }

        public async Task<object?> GetConfigAsync(int? tradeVersion)
        {
            return null;
        }
    }
}
