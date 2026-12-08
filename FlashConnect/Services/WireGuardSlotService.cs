using Microsoft.EntityFrameworkCore;
using FlashConnect.Entities;
using FlashConnect.Interfaces;
using FlashConnect.IRepositories;
using FlashConnect.Models;

namespace FlashConnect.Services
{
    /// <summary>
    /// WireGuard 预制槽位服务
    /// 槽位在 VPS 初始化时一次性生成，用户连接时分配空闲的，
    /// 心跳超时 40 秒自动释放。
    /// </summary>
    public class WireGuardSlotService : IWireGuardSlotService
    {
        private readonly IAccountTopUpRepository _topUpRepo;
        private readonly IVpsServerRepository _vpsServerRepo;
        private readonly IWireGuardSlotRepository _slotRepo;
        private readonly IIdGenService _idGenService;
        private readonly ILogger<WireGuardSlotService> _logger;

        // 心跳超时阈值：40 秒无心跳即释放
        private static readonly TimeSpan HeartbeatTimeout = TimeSpan.FromSeconds(40);

        public WireGuardSlotService(
            IAccountTopUpRepository topUpRepo,
            IVpsServerRepository vpsServerRepo,
            IWireGuardSlotRepository slotRepo,
            IIdGenService idGenService,
            ILogger<WireGuardSlotService> logger)
        {
            _topUpRepo = topUpRepo;
            _vpsServerRepo = vpsServerRepo;
            _slotRepo = slotRepo;
            _idGenService = idGenService;
            _logger = logger;
        }

        /// <summary>
        /// 获取节点配置。vpsServerId 指定则在指定 VPS 上分配/续期，null 则在所有 VPS 上操作。
        /// </summary>
        public async Task<List<NodeConfigDto>> GetUserConfigsAsync(string userId, string? vpsServerId = null)
        {
            var result = new List<NodeConfigDto>();

            // 1. 查用户的套餐
            var topUp = await _topUpRepo.GetByIdAsync(userId);
            if (topUp == null || string.IsNullOrEmpty(topUp.PackageId))
                return result;

            // 2. 查套餐关联的 VPS
            var servers = await _vpsServerRepo.GetByPackageIdAsync(topUp.PackageId);

            // 如果指定了 VPS，只处理那一台
            if (!string.IsNullOrEmpty(vpsServerId))
                servers = servers.Where(s => s.id == vpsServerId).ToList();

            foreach (var server in servers)
            {
                if (!server.IsOnline) continue;

                // 3. 查用户在该 VPS 上有没有已分配的槽位
                var slot = await _slotRepo.GetByUserAndServerAsync(userId, server.id!);

                if (slot == null)
                {
                    // 原子分配：最多重试 3 次，避免并发抢同一个槽位
                    for (int retry = 0; retry < 3; retry++)
                    {
                        slot = await _slotRepo.TryAssignFreeSlotAsync(server.id!, userId);
                        if (slot != null) break;
                        await Task.Delay(50); // 等并发线程提交
                    }

                    if (slot == null)
                    {
                        _logger.LogWarning("{host} 槽位已满，跳过", server.Host);
                        continue;
                    }

                    _logger.LogInformation("分配槽位 {ip} → 用户 {uid}", slot.ClientIP, userId);
                }
                else
                {
                    // 已有槽位，续期心跳
                    slot.LastHeartbeat = DateTime.UtcNow;
                    await _slotRepo.UpdateByIdAsync(slot.id!, slot);
                    await _slotRepo.SaveChangesAsync();
                }

                result.Add(MergeToDto(server, slot));
            }

            return result;
        }

        public async Task<bool> HeartbeatAsync(string slotId)
        {
            var slot = await _slotRepo.GetByIdAsync(slotId);
            if (slot == null || slot.AssignedUserId == null)
                return false;

            slot.LastHeartbeat = DateTime.UtcNow;
            await _slotRepo.UpdateByIdAsync(slotId, slot);
            await _slotRepo.SaveChangesAsync();
            return true;
        }

        /// <summary>
        /// 手动释放指定槽位（用户断开连接/切换节点时调用）
        /// </summary>
        public async Task<bool> ReleaseSlotAsync(string slotId, string userId)
        {
            var slot = await _slotRepo.GetByIdAsync(slotId);
            if (slot == null || slot.AssignedUserId != userId)
                return false;

            var oldUser = slot.AssignedUserId;
            slot.AssignedUserId = null;
            slot.AssignedAt = null;
            slot.LastHeartbeat = null;
            await _slotRepo.UpdateByIdAsync(slot.id!, slot);
            await _slotRepo.SaveChangesAsync();

            _logger.LogInformation("手动释放槽位 {ip}，原用户 {uid}", slot.ClientIP, oldUser);
            return true;
        }

        /// <summary>
        /// 释放所有心跳超时的槽位（后台定时任务调用）
        /// </summary>
        public async Task<int> ReleaseExpiredSlotsAsync()
        {
            var cutoff = DateTime.UtcNow.Add(-HeartbeatTimeout);
            var expired = await _slotRepo.GetExpiredSlotsAsync(cutoff);

            foreach (var slot in expired)
            {
                var oldUser = slot.AssignedUserId; // 先保存，下面要清空
                slot.AssignedUserId = null;
                slot.AssignedAt = null;
                // LastHeartbeat 保留用于排查
                await _slotRepo.UpdateByIdAsync(slot.id!, slot);
                _logger.LogInformation("心跳超时释放槽位 {ip}，原用户 {uid}", slot.ClientIP, oldUser);
            }

            if (expired.Count > 0)
                await _slotRepo.SaveChangesAsync();

            return expired.Count;
        }

        /// <summary>
        /// 初始化 VPS 的 253 个槽位
        /// 生成密钥对，写入 DB，返回 wg0.conf 内容供管理员复制到 VPS
        /// </summary>
        public async Task<string> InitializeVpsSlotsAsync(string vpsServerId)
        {
            var server = await _vpsServerRepo.GetByIdAsync(vpsServerId);
            if (server == null)
                throw new InvalidOperationException("VPS 服务器不存在");

            // 解析子网，如 10.0.0.0/24
            var subnet = server.Subnet ?? "10.0.0.0/24";
            var ipBase = subnet[..subnet.LastIndexOf('.')] + ".";
            var maxIp = 254;

            // 检查是否已初始化
            var existing = await _slotRepo.GetByServerIdAsync(vpsServerId);
            if (existing.Count > 0)
                throw new InvalidOperationException("该 VPS 已初始化，不要重复执行");

            // 生成 253 个槽位（.2 ~ .254）
            var wgConfigPeers = new List<string>();
            for (int i = 2; i <= maxIp; i++)
            {
                var (priv, pub) = GenerateKeyPair();
                var ip = $"{ipBase}{i}";

                var slot = new WireGuardSlot
                {
                    id = await _idGenService.NewTimeId_17lenth() + i.ToString("D3"),
                    VpsServerId = vpsServerId,
                    PrivateKey = priv,
                    PublicKey = pub,
                    ClientIP = ip,
                    isDelete = false
                };

                await _slotRepo.AddAsync(slot);

                wgConfigPeers.Add($"[Peer]\nPublicKey = {pub}\nAllowedIPs = {ip}/32");
            }

            await _slotRepo.SaveChangesAsync();

            // 生成 wg0.conf
            var wgConfig = $"[Interface]\n" +
                $"PrivateKey = {server.ServerPrivateKey ?? "<填入 VPS 私钥>"}\n" +
                $"Address = {ipBase}1/24\n" +
                $"ListenPort = {server.Port ?? "51820"}\n\n" +
                string.Join("\n\n", wgConfigPeers);

            _logger.LogInformation("VPS {name} 初始化完成，生成 253 个槽位", server.ServerName);
            return wgConfig;
        }

        /// <summary>调用 wg genkey | wg pubkey 生成密钥对</summary>
        private static (string priv, string pub) GenerateKeyPair()
        {
            var privProcess = new System.Diagnostics.Process
            {
                StartInfo = new System.Diagnostics.ProcessStartInfo
                {
                    FileName = "wg",
                    Arguments = "genkey",
                    RedirectStandardOutput = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                }
            };
            privProcess.Start();
            var priv = privProcess.StandardOutput.ReadToEnd().Trim();
            privProcess.WaitForExit();
            if (string.IsNullOrEmpty(priv))
                throw new InvalidOperationException("wg genkey 失败，请确认 WireGuard 工具已安装");

            var pubProcess = new System.Diagnostics.Process
            {
                StartInfo = new System.Diagnostics.ProcessStartInfo
                {
                    FileName = "wg",
                    Arguments = "pubkey",
                    RedirectStandardInput = true,
                    RedirectStandardOutput = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                }
            };
            pubProcess.Start();
            pubProcess.StandardInput.Write(priv);
            pubProcess.StandardInput.Close();
            var pub = pubProcess.StandardOutput.ReadToEnd().Trim();
            pubProcess.WaitForExit();

            return (priv, pub);
        }

        private static NodeConfigDto MergeToDto(VpsServer server, WireGuardSlot slot)
        {
            return new NodeConfigDto
            {
                Id = slot.id ?? "",
                NodeName = server.ServerName,
                Protocol = "wireguard",
                PrivateKey = slot.PrivateKey,
                PublicKey = server.ServerPublicKey,
                Endpoint = server.Endpoint,
                Port = server.Port,
                Address = $"{slot.ClientIP}/32",
                Dns = server.DNS,
                AllowedIPs = server.AllowedIPs,
                VpsAddress = server.Country
            };
        }
    }
}
