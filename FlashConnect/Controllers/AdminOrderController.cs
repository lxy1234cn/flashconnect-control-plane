using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using FlashConnect.Entities;
using FlashConnect.Interfaces;

namespace FlashConnect.Controllers
{
    [ApiController]
    [Route("api/admin/orders")]
    [Authorize(Roles = "admin")]
    public class AdminOrderController : ControllerBase
    {
        private readonly ITopUpService _topUpService;

        public AdminOrderController(ITopUpService topUpService)
        {
            _topUpService = topUpService;
        }

        [HttpGet]
        public async Task<ApiResponse<List<TopUpOrderRecords>>> GetList()
        {
            var orders = await _topUpService.GetAllOrdersAsync();
            return ApiResponse<List<TopUpOrderRecords>>.Ok(orders);
        }

        [HttpGet("{id}")]
        public async Task<ApiResponse<TopUpOrderRecords>> GetDetail(string id)
        {
            var order = await _topUpService.GetOrderDetailAsync(id);
            if (order == null)
                return ApiResponse<TopUpOrderRecords>.Fail("订单不存在", 404);
            return ApiResponse<TopUpOrderRecords>.Ok(order);
        }

        [HttpPost("{id}/mark-paid")]
        public async Task<ApiResponse<string>> MarkAsPaid(string id)
        {
            var err = await _topUpService.MarkAsPaidAsync(id);
            if (err != null)
                return ApiResponse<string>.Fail(err, 400);
            return ApiResponse<string>.Ok("订单已标记为已支付");
        }
    }
}
