using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using FlashConnect.Interfaces;
using FlashConnect.Models;

namespace FlashConnect.Controllers
{
    [ApiController]
    [Route("api/nodes")]
    [Authorize]
    public class NodeController : ControllerBase
    {
        private readonly IWireGuardSlotService _slotService;
        private readonly IVpsServerService _vpsService;

        public NodeController(IWireGuardSlotService slotService, IVpsServerService vpsService)
        {
            _slotService = slotService;
            _vpsService = vpsService;
        }

        /// <summary>获取可用 VPS 列表（不涉及槽位分配，App 启动时调用）</summary>
        [HttpGet("available")]
        public async Task<ApiResponse<List<VpsNodeInfo>>> GetAvailable()
        {
            var userId = User.FindFirst("userId")?.Value;
            if (userId == null)
                return ApiResponse<List<VpsNodeInfo>>.Fail("未登录", 401);

            var list = await _vpsService.GetAvailableForUserAsync(userId);
            return ApiResponse<List<VpsNodeInfo>>.Ok(list);
        }

        /// <summary>获取节点配置（分配槽位或续期）。指定 vpsServerId 则分配指定服务器</summary>
        [HttpGet]
        public async Task<ApiResponse<List<NodeConfigDto>>> GetList([FromQuery] string? vpsServerId = null)
        {
            var userId = User.FindFirst("userId")?.Value;
            if (userId == null)
                return ApiResponse<List<NodeConfigDto>>.Fail("未登录", 401);

            var nodes = await _slotService.GetUserConfigsAsync(userId, vpsServerId);
            return ApiResponse<List<NodeConfigDto>>.Ok(nodes);
        }

        /// <summary>手动释放槽位（用户断开连接或切换节点时调用）</summary>
        [HttpPost("release")]
        public async Task<ApiResponse<string>> Release([FromBody] ReleaseSlotRequest request)
        {
            var userId = User.FindFirst("userId")?.Value;
            if (userId == null)
                return ApiResponse<string>.Fail("未登录", 401);

            var ok = await _slotService.ReleaseSlotAsync(request.SlotId, userId);
            if (!ok)
                return ApiResponse<string>.Fail("槽位不存在或不属于当前用户");
            return ApiResponse<string>.Ok("ok");
        }

        /// <summary>心跳（客户端每 15 秒调用一次，超时 40 秒释放）</summary>
        [HttpPost("heartbeat")]
        public async Task<ApiResponse<string>> Heartbeat([FromBody] HeartbeatRequest request)
        {
            var ok = await _slotService.HeartbeatAsync(request.SlotId);
            if (!ok)
                return ApiResponse<string>.Fail("槽位不存在或已释放");
            return ApiResponse<string>.Ok("ok");
        }
    }

    public class HeartbeatRequest
    {
        public string SlotId { get; set; } = "";
    }

    public class ReleaseSlotRequest
    {
        public string SlotId { get; set; } = "";
    }
}
