# 部署指南

本文覆盖四部分：数据库、服务端配置与发布、管理前端、VPS 节点。所有示例中的地址、密钥、密码均用占位符表示，实际部署时替换为自己的值。

---

## 1. 环境要求

| 组件 | 要求 |
|------|------|
| 控制面服务器 | Windows Server + IIS（或 Linux + Kestrel + 反向代理） |
| 运行时 | .NET 8 SDK（构建）/ ASP.NET Core 8 Hosting Bundle（IIS 部署） |
| 数据库 | SQL Server 2016+ |
| WireGuard 工具 | 控制面服务器需安装 `wireguard-tools`（`init-slots` 调用 `wg genkey` / `wg pubkey`） |
| 数据面节点 | Linux VPS，安装 `wireguard` |
| 客户端 | .NET MAUI Android App |

---

## 2. 数据库

### 2.1 创建数据库

在 SQL Server 中新建空数据库，例如 `FlashConnectDb`。

### 2.2 执行建表脚本

对新建的数据库执行项目根目录的 `init.sql`。该脚本会创建全部业务表、索引、外键，以及 `__EFMigrationsHistory` 记录：

| 表 | 说明 |
|----|------|
| `AccountTable` | 用户账户 |
| `AccountMappingCaptchaTable` | 找回密码验证码 |
| `AccountTopUpTable` | 用户订阅汇总（套餐、到期时间） |
| `TopUpOrderRecordsTable` | 订单流水 |
| `PackageCategoryTable` | 套餐 |
| `VpsServerTable` | VPS 服务器 |
| `VpsServerPackageCategoryTable` | 套餐 ↔ VPS 多对多中间表 |
| `WireGuardSlotTable` | 预制槽位 |

> `init.sql` 适用于**全新数据库**。已有数据的库升级请使用 EF Core 迁移对应版本的脚本，不要直接重跑。

### 2.3 创建初始管理员

执行 `Docs/sql/seed-admin.sql`，插入一个 `role = admin` 的账户。

- 脚本中的密码哈希为初始值，**首次登录后请立即修改密码**；
- 脚本注释里的库名是历史值，执行时以实际数据库为准。

---

## 3. 服务端配置

编辑 `appsettings.json`：

| 配置节 | 说明 |
|--------|------|
| `ConnectionStrings.DefaultConnection` | SQL Server 连接字符串 |
| `ProjectState.AppEnvironment` | 运行环境标识 |
| `Jwt` | `Key` / `Issuer` / `Audience` / `ExpireMinutes`（默认 43200 分钟 = 30 天） |
| `YiPayConfig` | 易支付商户号、密钥、提交地址、回调地址、返回地址、公私钥 |
| `MailSendServiceConfig` | SMTP 主机、端口、发件邮箱、授权码、管理员邮箱 |
| `CaptchaConfig` | 验证码有效期（分钟） |
| `AppVersionConfig` | 客户端最新版本、下载地址、是否强制更新 |
| `RateLimitingMiddlewareConfig` | 令牌桶容量、补充速率、清理阈值 |

> `YiPayConfig.ReturnUrl` 必须和实际部署的 `payment-success.html` 地址一致；`NotifyUrl` 必须指向后端 `/api/pay/notify`。两者的区别见第 5 节。

示例（值均为占位符）：

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=<DB_HOST>;Database=<DB_NAME>;User Id=<DB_USER>;Password=<DB_PASSWORD>;TrustServerCertificate=true;"
  },
  "Jwt": {
    "Key": "<JWT_SIGNING_KEY>",
    "Issuer": "<ISSUER>",
    "Audience": "<AUDIENCE>",
    "ExpireMinutes": 43200
  },
  "YiPayConfig": {
    "Pid": "<MERCHANT_ID>",
    "Key": "<MERCHANT_KEY>",
    "SubmitUrl": "<PAY_SUBMIT_URL>",
    "NotifyUrl": "https://<API_DOMAIN>/api/pay/notify",
    "ReturnUrl": "https://<WEB_DOMAIN>/payment-success.html"
  },
  "AppVersionConfig": {
    "LatestVersion": "<VERSION>",
    "DownloadUrl": "<DOWNLOAD_URL>",
    "ForceUpdate": true
  }
}
```

> 生产环境的密钥、授权码不要提交到代码仓库；建议用环境变量或服务器本地配置文件覆盖。

---

## 4. 发布后端

### 4.1 发布

```bash
dotnet publish FlashConnect.csproj -c Release -o publish
```

### 4.2 IIS 部署

1. 服务器安装 **ASP.NET Core 8 Hosting Bundle**；
2. IIS 新建应用程序池（.NET CLR 版本选「无托管代码」）；
3. 新建网站，物理路径指向 `publish` 目录；
4. 绑定 HTTPS 并配置证书；
5. 程序使用 `UseHttpsRedirection`，HTTP 请求会被重定向到 HTTPS。

部署完成后可直接访问 `https://<API_DOMAIN>/swagger` 检查服务是否启动。

### 4.3 目录权限

`init-slots` 会在服务器本地执行 `wg` 命令，运行账户需要有执行权限；若使用 IIS，请确认应用程序池标识能调用 `wireguard-tools`。

---

## 5. 管理前端与支付成功页

这两个页面都是纯静态文件，可以放在 IIS 静态站点、Nginx 或任意静态托管上。它们的访问地址必须和 `appsettings.json` 里的配置对应上。

### 5.1 管理后台 admin.html

1. 上传 `Docs/deploy/admin.html`；
2. 修改页面中的后端地址（文件内约第 177 行）：

```js
const API = 'https://<API_DOMAIN>';
```

3. 部署到任意路径，例如 `https://<WEB_DOMAIN>/admin.html`。

### 5.2 支付成功页 payment-success.html

作用：用户在支付网关完成支付后，浏览器会被重定向回这个页面，显示「支付成功」和订单号。

部署要求：

1. 上传 `Docs/deploy/payment-success.html` 到静态站点，使它可以通过 `https://<WEB_DOMAIN>/payment-success.html` 访问；
2. 在 `appsettings.json` 中把 `YiPayConfig.ReturnUrl` 配成同一个地址：

```json
"ReturnUrl": "https://<WEB_DOMAIN>/payment-success.html"
```

**两处必须一致**：`ReturnUrl` 指向哪里，文件就要部署在哪里；路径、文件名、大小写都要对得上。改了文件名或目录，配置也要同步改。

3. 页面会从 URL 的 `out_trade_no` 参数读取订单号并显示；如果支付网关没有回传该参数，页面显示 `---`，不影响支付结果本身。

### 5.3 ReturnUrl 和 NotifyUrl 的区别

| 配置 / 页面 | 谁访问 | 作用 |
|-------------|--------|------|
| `ReturnUrl` → `payment-success.html` | 用户浏览器 | 支付完成后跳转回来，给用户看结果 |
| `NotifyUrl` → `/api/pay/notify` | 支付网关服务器 | 异步通知后端，真正把订单标记为已支付 |
| `admin.html` 的 `const API` | 管理员浏览器 | 管理后台调用后端接口 |

两个 URL 都必须是公网可访问的 HTTPS 地址。`NotifyUrl` 必须指向后端路由，不能指向静态页面；`ReturnUrl` 必须指向实际部署的静态页面。

### 5.4 代码里的 CORS 白名单

管理后台与后端可能不同域。后端允许的来源写死在 `Extensions/AllowAllCoreExtensions.cs`：

```csharp
builder.WithOrigins(//允许指定来源
    "https://<WEB_DOMAIN>",
    "https://<API_DOMAIN>")
```

部署到实际域名后，必须把这两个值替换成真实地址并重新发布；URL 末尾不能带斜杠，否则跨域请求会失败。

### 5.5 部署产物与配置对应关系

| 部署产物 / 位置 | 对应配置 | 要求 |
|-----------------|----------|------|
| `admin.html` | 页面内 `const API` | 指向 API 域名 |
| `payment-success.html` | `YiPayConfig.ReturnUrl` | 两处地址完全一致 |
| 后端 `/api/pay/notify` | `YiPayConfig.NotifyUrl` | 公网可达，指向后端路由 |
| 后端 | `Extensions/AllowAllCoreExtensions.cs` | CORS 白名单包含前端与 API 域名 |
| 客户端下载页（可选） | `AppVersionConfig.DownloadUrl` | 指向实际下载地址 |

---

## 6. 新增 VPS 节点

### 6.1 准备服务器

```bash
apt update && apt install wireguard
```

生成服务器密钥对：

```bash
wg genkey | tee /etc/wireguard/server_private.key | wg pubkey > /etc/wireguard/server_public.key
```

记下私钥与公钥，下一步填入管理后台。

### 6.2 在管理后台添加 VPS

填写：名称、地区、主机地址、SSH 信息、接口名（默认 `wg0`）、**服务器公钥**、**服务器私钥**、对外 Endpoint、端口、客户端子网（如 `10.0.0.0/24`）、DNS、AllowedIPs，并选择关联套餐。

### 6.3 初始化槽位

在 VPS 列表点击「初始化槽位」，接口会：

1. 本机执行 `wg genkey` 生成 253 对客户端密钥；
2. 写入 `WireGuardSlotTable`（IP 为 `.2` ~ `.254`）；
3. 返回完整 `wg0.conf` 内容（管理页会自动复制到剪贴板）。

> 同一台 VPS 只能初始化一次，重复执行会被拒绝。初始化前请确认 `ServerPrivateKey` 填写正确，`wg0.conf` 的 `[Interface] PrivateKey` 直接取自该字段。

### 6.4 写入节点配置

将 `wg0.conf` 粘贴到节点：

```bash
cat > /etc/wireguard/wg0.conf
wg-quick up wg0
systemctl enable wg-quick@wg0
```

### 6.5 NAT 与转发

```bash
echo "net.ipv4.ip_forward=1" >> /etc/sysctl.conf
sysctl -p

# <SUBNET> 为该 VPS 的客户端子网，<NIC> 为公网网卡
iptables -t nat -A POSTROUTING -s <SUBNET> -o <NIC> -j MASQUERADE
```

如需持久化 iptables 规则，按发行版使用 `iptables-persistent` 或 `netfilter-persistent`。

### 6.6 放行端口

```bash
ufw allow <PORT>/udp
```

### 6.7 验证

```bash
wg show            # 应看到 253 个 peer
systemctl status wg-quick@wg0
```

随后在 App 中选择该节点连接，确认隧道可用、心跳正常。

---

## 7. 示例节点

| 节点 | 客户端子网 | 端口 | 说明 |
|------|-----------|------|------|
| 节点 A | `10.0.0.0/24` | 443 | 示例，部署时替换为实际节点 |
| 节点 B | `10.0.1.0/24` | 443 | 示例，部署时替换为实际节点 |

> 实际节点数量与地址按运维记录填写；新增节点按第 6 节流程执行。

---

## 8. 常见问题

| 现象 | 排查方向 |
|------|---------|
| `init-slots` 报 `wg genkey 失败` | 控制面服务器未安装 `wireguard-tools`，或运行账户无执行权限 |
| 用户断开后槽位未立即释放 | 设计如此：心跳 15 秒、超时 40 秒、后台 10 秒扫描，最坏约 50 秒回收 |
| 槽位时间显示不一致 | 服务端统一使用 UTC 存储与比较，排查时注意时区换算 |
| 节点突然无法连接 | 检查 UDP 端口是否被运营商 / 防火墙封锁；更换端口需同步修改 `VpsServer.Port`、`wg0.conf` 的 `ListenPort` 并重启接口 |
| 应用提示强制更新 | 修改 `AppVersionConfig.LatestVersion` / `DownloadUrl`，或临时关闭 `ForceUpdate` |
| 接口返回 401 | 检查 JWT 是否过期、`Jwt.Key` 是否与签发端一致 |
| 接口返回 429 | 触发 IP 令牌桶限流，调整 `RateLimitingMiddlewareConfig` |

---

## 9. 安全建议

- 首次登录后立即修改管理员密码；
- `appsettings.json`、`seed-admin.sql` 中的密钥与初始密码不要外发；
- 定期轮换 JWT Key、支付密钥与邮箱授权码；
- 生产环境只开放必要端口（API 的 443、节点的 WireGuard UDP 端口）。
