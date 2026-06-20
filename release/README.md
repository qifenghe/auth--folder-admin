# Release 安装包说明

本目录包含 Windows x64 自包含可执行文件（无需安装 .NET Runtime）。

## 目录结构

| 目录 | 可执行文件 | 用途 |
|------|-----------|------|
| `Server/` | `IntranetFileShare.Server.exe` | 控制面 API（端口 8443） |
| `Admin/` | `IntranetFileShare.Admin.exe` | 管理端 |
| `Client/` | `IntranetFileShare.Client.exe` | 客户端 |
| `Agent/` | `IntranetFileShare.Agent.exe` | 本机文件代理（端口 5001） |

## 快速安装

1. 以管理员身份运行 `install.bat`
2. 文件安装到 `C:\Program Files\IntranetFileShare\`
3. 桌面会创建管理端和客户端快捷方式

## 手动运行

```cmd
:: 1. 启动 Server
Server\IntranetFileShare.Server.exe

:: 2. 启动管理端（另开窗口）
Admin\IntranetFileShare.Admin.exe

:: 3. 用户 PC 运行客户端
Client\IntranetFileShare.Client.exe

:: 4. 共享本机目录的 PC 运行 Agent（需配置 agent.json）
Agent\IntranetFileShare.Agent.exe
```

## Zip 包

- `IntranetFileShare-Server-win-x64.zip`
- `IntranetFileShare-Admin-win-x64.zip`
- `IntranetFileShare-Client-win-x64.zip`
- `IntranetFileShare-Agent-win-x64.zip`
- `IntranetFileShare-Full-win-x64.zip`（完整包 + install.bat）

## 默认账户

- 用户名：`admin`
- 密码：`admin123`

详细部署见 [docs/deploy.md](../docs/deploy.md)。
