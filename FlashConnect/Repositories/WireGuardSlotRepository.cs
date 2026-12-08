using Microsoft.EntityFrameworkCore;
using FlashConnect.Entities;
using FlashConnect.IRepositories;

namespace FlashConnect.Repositories
{
    /// <summary>
    /// WireGuard 预制槽位仓储
    /// </summary>
    public class WireGuardSlotRepository : RepositoryBase<WireGuardSlot>, IWireGuardSlotRepository
    {
        public WireGuardSlotRepository(Datacontext context) : base(context) { }

        public async Task<WireGuardSlot?> GetByUserAndServerAsync(string userId, string vpsServerId)
        {
            return await _context.WireGuardSlotTable
                .Where(e => !e.isDelete && e.AssignedUserId == userId && e.VpsServerId == vpsServerId)
                .FirstOrDefaultAsync();
        }

        /// <summary>找一个空闲槽位（非原子，仅用于查询）</summary>
        public async Task<WireGuardSlot?> FindFreeSlotAsync(string vpsServerId)
        {
            return await _context.WireGuardSlotTable
                .Where(e => !e.isDelete && e.VpsServerId == vpsServerId && e.AssignedUserId == null)
                .FirstOrDefaultAsync();
        }

        /// <summary>
        /// 原子分配：UPDATE + WHERE 条件确保不会并发放同一个槽位
        /// 先选一个候选，用 UPDATE 尝试锁定，未锁定则返回 null
        /// </summary>
        public async Task<WireGuardSlot?> TryAssignFreeSlotAsync(string vpsServerId, string userId)
        {
            var now = DateTime.UtcNow;

            // 先找候选
            var candidate = await FindFreeSlotAsync(vpsServerId);
            if (candidate == null) return null;

            // 原子更新：只有该槽位仍为空闲时才占用
            var sql = "UPDATE WireGuardSlotTable SET AssignedUserId = {0}, AssignedAt = {1}, LastHeartbeat = {1} WHERE id = {2} AND AssignedUserId IS NULL";
            var affected = await _context.Database.ExecuteSqlRawAsync(sql, userId, now, candidate.id);

            if (affected == 0) return null; // 被并发抢走了

            // 重新读取（最干净的状态）
            return await _context.WireGuardSlotTable.FindAsync(candidate.id);
        }

        public async Task<List<WireGuardSlot>> GetByServerIdAsync(string vpsServerId)
        {
            return await _context.WireGuardSlotTable
                .Where(e => !e.isDelete && e.VpsServerId == vpsServerId)
                .ToListAsync();
        }

        /// <summary>查所有心跳超时的槽位（包括分配了但没心跳的）</summary>
        public async Task<List<WireGuardSlot>> GetExpiredSlotsAsync(DateTime cutoff)
        {
            return await _context.WireGuardSlotTable
                .Where(e => !e.isDelete
                    && e.AssignedUserId != null
                    && e.LastHeartbeat != null
                    && e.LastHeartbeat < cutoff)
                .ToListAsync();
        }
    }
}
