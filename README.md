# IntranetFileShare

内网角色分权文件系统 — 集中控制面 + 分布式 PC 共享 + WPF 管理端/客户端。

## 组件

| 项目 | 说明 |
|------|------|
| `IntranetFileShare.Server` | ASP.NET Core 控制面 API + SQLite |
| `IntranetFileShare.Agent` | Windows Service，代理本机共享目录 |
| `IntranetFileShare.Admin` | WPF 管理端 |
| `IntranetFileShare.Client` | WPF 客户端 |
| `IntranetFileShare.Shared` | 共享 DTO 与枚举 |

## 快速开始（Windows）

```powershell
# 构建
dotnet restore
dotnet build -c Release

# 启动 Server
dotnet run --project src/IntranetFileShare.Server

# 启动管理端 / 客户端（需 Windows + WPF）
dotnet run --project src/IntranetFileShare.Admin
dotnet run --project src/IntranetFileShare.Client
```

默认管理员：`admin` / `admin123`

## 文档

- [部署指南](docs/deploy.md)
- [使用说明](docs/user-guide.md)

## 权限模型

```
DENY 优先 → ALLOW（User/Group/Role）→ 角色能力上限 → 超级管理员 bypass
```

## 端口

- Server: `8443`
- Agent: `5001`
