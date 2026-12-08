# FlashConnect

基于 **ASP.NET Core 8** 的安全网络接入平台后端：控制面负责认证、订阅、节点分配与配置分发，数据面由多台 Linux VPS 承载 WireGuard 隧道。

> 配套客户端：[flashconnect-android](https://github.com/lxy1234cn/flashconnect-android)

> 个人项目，用于展示后端架构与线上问题处理。仓库内的地址、密钥、账号均为占位符，部署时按[部署指南](FlashConnect/Docs/deployment.md)替换。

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
    API -->|分配槽位 / 心跳| VPS
    App -->|WireGuard UDP| VPS
```

## 技术亮点

- **预制槽位**：每台 VPS 预生成 253 个 WireGuard 槽位，`wg0.conf` 一次性写死；用户连接时用 `UPDATE ... WHERE 占用为空` 原子分配，避免并发重复。
- **心跳回收**：客户端 15 秒心跳，服务端 40 秒超时，后台 10 秒扫描，异常退出的连接最迟约 50 秒释放槽位。
- **支付闭环**：易支付回调验签、重复通知拦截、订阅有效期结算。
- **管理后台**：VPS / 套餐 / 用户 / 订单管理与仪表盘统计。

## 技术栈

.NET 8 · ASP.NET Core · EF Core 8 · SQL Server · JWT · WireGuard

## 文档

| 文件 | 内容 |
|------|------|
| [项目说明](FlashConnect/Docs/README.md) | 功能、架构、核心机制、接口概览、本地运行 |
| [部署指南](FlashConnect/Docs/deployment.md) | 数据库、配置、发布、管理前端、VPS 节点 |
| [管理后台](FlashConnect/Docs/deploy/admin.html) | 静态管理页面 |
| [建库脚本](FlashConnect/init.sql) | 全新建库 SQL |

## 声明

本项目为个人技术作品，仅供学习与参考。如需实际部署，请自行评估所在国家/地区的法律与合规要求，并承担相应责任。

第三方组件（.NET 8、EF Core、SQL Server 客户端库等）遵循其各自许可证。
