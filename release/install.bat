@echo off
setlocal
echo ========================================
echo  IntranetFileShare 一键安装
echo ========================================
echo.

set INSTALL_ROOT=%ProgramFiles%\IntranetFileShare
set SCRIPT_DIR=%~dp0

echo [1/4] 安装 Server 到 %INSTALL_ROOT%\Server
mkdir "%INSTALL_ROOT%\Server" 2>nul
xcopy /E /Y /I "%SCRIPT_DIR%Server\*" "%INSTALL_ROOT%\Server\" >nul

echo [2/4] 安装 Admin 管理端
mkdir "%INSTALL_ROOT%\Admin" 2>nul
xcopy /E /Y /I "%SCRIPT_DIR%Admin\*" "%INSTALL_ROOT%\Admin\" >nul

echo [3/4] 安装 Client 客户端
mkdir "%INSTALL_ROOT%\Client" 2>nul
xcopy /E /Y /I "%SCRIPT_DIR%Client\*" "%INSTALL_ROOT%\Client\" >nul

echo [4/4] 安装 Agent 文件代理
mkdir "%INSTALL_ROOT%\Agent" 2>nul
xcopy /E /Y /I "%SCRIPT_DIR%Agent\*" "%INSTALL_ROOT%\Agent\" >nul
if not exist "%INSTALL_ROOT%\Agent\agent.json" (
    copy /Y "%SCRIPT_DIR%Agent\agent.json.example" "%INSTALL_ROOT%\Agent\agent.json" >nul
)

echo.
echo 创建桌面快捷方式...
powershell -Command "$ws=New-Object -ComObject WScript.Shell; $s=$ws.CreateShortcut('%USERPROFILE%\Desktop\内网文件共享-管理端.lnk'); $s.TargetPath='%INSTALL_ROOT%\Admin\IntranetFileShare.Admin.exe'; $s.Save()"
powershell -Command "$ws=New-Object -ComObject WScript.Shell; $s=$ws.CreateShortcut('%USERPROFILE%\Desktop\内网文件共享-客户端.lnk'); $s.TargetPath='%INSTALL_ROOT%\Client\IntranetFileShare.Client.exe'; $s.Save()"

echo.
echo ========================================
echo  安装完成！
echo  Server:  %INSTALL_ROOT%\Server\IntranetFileShare.Server.exe
echo  Admin:   %INSTALL_ROOT%\Admin\IntranetFileShare.Admin.exe
echo  Client:  %INSTALL_ROOT%\Client\IntranetFileShare.Client.exe
echo  Agent:   %INSTALL_ROOT%\Agent\IntranetFileShare.Agent.exe
echo.
echo  默认管理员: admin / admin123
echo  请先启动 Server，再运行管理端配置用户与共享。
echo ========================================
pause
