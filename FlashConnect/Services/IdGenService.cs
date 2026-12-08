using FlashConnect.Interfaces;
namespace FlashConnect.Services
{
    /// <summary>
    /// ID生成服务（GUID/时间ID），2026-5-19
    /// </summary>
    public class IdGenService: IIdGenService
    {
        public async Task<string> NewGuid() => System.Guid.NewGuid().ToString();
        public async Task<string> NewGuid(int length) => System.Guid.NewGuid().ToString().Substring(0, length);
        public async Task<string> NewTimeId_17lenth()
        {
            // yyyyMMddHHmmssfff → 年月日时分秒毫秒（17位）
            var timePart = DateTime.Now.ToString("yyyyMMddHHmmssfff");

            return timePart;
        }
    }
}
