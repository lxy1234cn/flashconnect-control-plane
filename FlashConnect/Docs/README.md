# FlashConnect — 安全网络接入平台后端

基于 **ASP.NET Core 8** 的 Web API，为 .NET MAUI Android 客户端提供认证、订阅支付、节点分配与配置分发能力；数据面由多台 Linux VPS 承载 WireGuard 隧道。

## 项目简介

平台采用**控制面 / 数据面分离**的架构：

- **控制面**：本服务，负责用户认证、套餐与订单、节点资源分配、配置分发、连接状态维护，以及管理后台接口。
- **数据面**：多台 VPS 运行 WireGuard，负责加密通信与流量转发，配置在部署时一次性写入，之后不再修改。
- **客户端**：.NET MAUI Android App，负责登录、节点选择、隧道建立与连接状态管理。

每台 VPS 在初始化时预生成 **253 个槽位**（客户端密钥对 + 独占 IP），与 `wg0.conf` 中的 `[Peer]` 一一对应。用户连接时从数据库分配空闲槽位，通过心跳保活；心跳超时后槽位自动回收，供其他用户使用。

## 功能

| 模块 | 说明 |
|------|------|
| 用户认证 | 注册、登录、找回密码，JWT Bearer（默认 30 天） |
| 套餐 | 周 / 月 / 季 / 年套餐，套餐与 VPS 多对多关联 |
| 支付 | 易支付（YiPay）：创建订单、跳转支付页、异步回调验签、重复通知拦截、订阅有效期结算 |
| 节点分配 | 可用节点列表、原子分配槽位、心跳续期、手动释放 |
| 管理后台 | VPS / 套餐 / 用户 / 订单管理 + 仪表盘统计 |
| 邮件通知 | 策略模式，5 类模板（注册、登录、找回密码、订单创建、订单支付） |
| 接口限流 | 基于 IP 的令牌桶限流中间件，配置热更新 |
| 版本检测 | 客户端版本校验，支持强制更新 |

## 架构

```mermaid
flowchart LR
    App[.NET MAUI Android 客户端]
    Admin[管理后台<br/>静态页面]
    API[控制面 API<br/>ASP.NET Core 8]
    DB[(SQL Server)]
    VPS[数据面 VPS<br/>WireGuard wg0]

    App -->|HTTPS + JWT| API
    Admin -->|HTTPS + JWT| API
    API --> DB
    API -->|初始化槽位 / 分配 / 心跳| VPS
    App -->|WireGuard UDP| VPS
```

## 核心机制：预制槽位 + 心跳

```
每台 VPS 初始化：
  wg genkey × 253 → 生成客户端密钥对
  → 写入 WireGuardSlotTable（.2 ~ .254）
  → 返回完整 wg0.conf，管理员复制到 VPS
  → wg0.conf 之后永不修改

用户连接：
  GET /api/nodes?vpsServerId=xxx
    ├ 已有槽位 → 续期 LastHeartbeat
    ├ 无槽位 → UPDATE ... WHERE AssignedUserId IS NULL
    │           （影响行数判定 + 重试 3 次，防并发重复分配）
    └ 该 VPS 槽位已满 → 跳过

连接保活：
  客户端每 15 秒 POST /api/nodes/heartbeat
  后台每 10 秒扫描，超过 40 秒无心跳 → 释放槽位
```

## 技术栈

| 技术 | 用途 |
|------|------|
| .NET 8 / C# | 运行时与语言 |
| ASP.NET Core 8 | Web 框架 |
| Entity Framework Core 8 | ORM |
| SQL Server | 数据库 |
| JWT Bearer | 认证授权 |
| Swashbuckle | Swagger / OpenAPI |
| System.Threading.RateLimiting | 令牌桶限流 |
| WireGuard (`wg`) | 初始化槽位时生成密钥对（仅 API 服务器本地执行） |

## 目录结构

```
FlashConnect/
├── Configers/                  # 强类型配置 + Entity Fluent API
├── Controllers/                # API 控制器（用户端 + 管理后台）
├── Entities/                   # 实体：Account / PackageCategory / VpsServer / WireGuardSlot 等
├── Extensions/                 # JWT、Swagger、CORS 扩展
├── Interfaces/                 # 服务接口
├── IRepositories/              # 仓储接口
├── Middlewares/                # 限流、请求耗时中间件
├── Migrations/                 # EF Core 迁移
├── Models/                     # DTO
├── Repositories/               # 仓储实现（含槽位原子分配）
├── Services/                   # 业务服务、后台清理任务
├── Docs/                       # 项目文档（本目录）
├── init.sql                    # 全新建库脚本
├── Datacontext.cs              # EF Core DbContext
├── Program.cs                  # 入口与 DI 注册
└── appsettings.json            # 配置
```

## 接口概览

所有接口返回统一结构 `ApiResponse<T>`。除标注外均需要 JWT。

### 用户端

| 方法 | 路径 | 说明 |
|------|------|------|
| POST | `/api/auth/register` | 注册 |
| POST | `/api/auth/login` | 登录，返回 JWT |
| POST | `/api/auth/forgot-password` | 发送找回密码验证码 |
| POST | `/api/auth/reset-password` | 重置密码 |
| GET | `/api/user/profile` | 个人信息 |
| POST | `/api/user/bind-email` | 绑定邮箱 |
| GET | `/api/user/subscription` | 订阅信息 |
| GET | `/api/packages` | 套餐列表（公开） |
| GET | `/api/packages/{id}` | 套餐详情（公开） |
| GET | `/api/nodes/available` | 可用节点列表（不占槽位） |
| GET | `/api/nodes?vpsServerId=` | 分配 / 续期槽位并返回配置 |
| POST | `/api/nodes/heartbeat` | 心跳保活 |
| POST | `/api/nodes/release` | 手动释放槽位 |
| GET | `/api/app/version` | 版本检测（公开） |
| POST | `/api/pay/create` | 创建支付订单 |
| GET | `/api/pay/page/{orderId}` | 支付跳转页 |
| GET | `/api/pay/notify` | 支付异步回调 |

### 管理后台

| 方法 | 路径 | 说明 |
|------|------|------|
| CRUD | `/api/admin/vps-servers` | VPS 管理 |
| POST | `/api/admin/vps-servers/{id}/init-slots` | 初始化 253 个槽位，返回 wg0.conf |
| CRUD | `/api/admin/packages` | 套餐管理 |
| GET/POST | `/api/admin/users` | 用户列表 / 封禁 / 解封 |
| GET/POST | `/api/admin/orders` | 订单列表 / 标记已支付 |
| GET | `/api/admin/dashboard` | 仪表盘统计 |

## 本地运行

1. 安装 .NET 8 SDK 与 SQL Server；
2. 用 `init.sql` 创建数据库结构，按需执行 `Docs/sql/seed-admin.sql` 创建初始管理员；
3. 修改 `appsettings.json` 中的连接字符串等配置（参考 [deployment.md](deployment.md)）；
4. 启动：

```bash
dotnet restore
dotnet run
```

5. 打开 `https://localhost:7002/swagger` 查看接口文档。

> `init-slots` 接口依赖服务器本地的 `wg` 命令；本地开发不初始化槽位时可以没有 WireGuard。

## 文档

| 文件 | 内容 |
|------|------|
| `README.md` | 本文件 — 项目介绍与接口概览 |
| `deployment.md` | 部署指南：数据库、配置、发布、VPS 节点 |
| `deploy/admin.html` | 管理后台静态页面 |
| `deploy/payment-success.html` | 支付成功页 |
| `sql/seed-admin.sql` | 初始管理员账号 |
