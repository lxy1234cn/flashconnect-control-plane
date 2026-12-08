using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using FlashConnect.Configers;

namespace FlashConnect.Controllers
{
    [ApiController]
    [Route("api/app")]
    public class AppController : ControllerBase
    {
        private readonly IOptionsMonitor<AppVersionConfig> _versionConfig;

        public AppController(IOptionsMonitor<AppVersionConfig> versionConfig)
        {
            _versionConfig = versionConfig;
        }

        [HttpGet("version")]
        public ApiResponse<object> GetVersion()
        {
            var config = _versionConfig.CurrentValue;
            return ApiResponse<object>.Ok(new
            {
                version = config.LatestVersion,
                downloadUrl = config.DownloadUrl,
                forceUpdate = config.ForceUpdate
            });
        }
    }
}
