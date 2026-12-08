namespace FlashConnect.Interfaces
{
    /// <summary>
    /// 系统配置服务接口，2026-5-18
    /// </summary>
    public interface IConfigService
    {
        /// <summary>获取 App 配置</summary>
        Task<object?> GetConfigAsync(int? tradeVersion);
    }
}
