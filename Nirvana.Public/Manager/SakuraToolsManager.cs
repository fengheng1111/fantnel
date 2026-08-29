using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;
using Nirvana.Common.Utils;
using Nirvana.Game.Launcher.Utils;
using Serilog;

namespace Nirvana.Public.Manager;

/**
 * 半自动托盒代理 (SakuraTools)
 * https://github.com/GzSakura1338/SakuraTools/releases/tag/v1.0
 * injector.exe MinecraftProxy.dll
 */
public static class SakuraToolsManager {
    private const string InjectorName = "injector.exe";
    private const string ProxyDllName = "MinecraftProxy.dll";

    private const string InjectorUrl = "https://github.com/GzSakura1338/SakuraTools/releases/download/v1.0/injector.exe";
    private const string ProxyDllUrl = "https://github.com/GzSakura1338/SakuraTools/releases/download/v1.0/MinecraftProxy.dll";

    public static readonly string InjectorPath = Path.Combine(PathUtil.SakuraToolsPath, InjectorName);
    public static readonly string ProxyDllPath = Path.Combine(PathUtil.SakuraToolsPath, ProxyDllName);

    /**
     * 确保 SakuraTools 已就绪 (缺失时自动下载)
     */
    public static async Task EnsureToolsAsync()
    {
        if (File.Exists(InjectorPath) && File.Exists(ProxyDllPath)) {
            return;
        }

        Directory.CreateDirectory(PathUtil.SakuraToolsPath);
        await DownloadToolAsync(InjectorUrl, InjectorPath);
        await DownloadToolAsync(ProxyDllUrl, ProxyDllPath);
    }

    /**
     * 以管理员权限运行 injector.exe MinecraftProxy.dll
     * 注入器会自动等待游戏窗口出现后完成注入
     */
    public static void StartInjector()
    {
        var startInfo = new ProcessStartInfo {
            FileName = InjectorPath,
            Arguments = ProxyDllName,
            WorkingDirectory = PathUtil.SakuraToolsPath,
            UseShellExecute = true,
            Verb = "runas"
        };

        Log.Information("正在以管理员权限运行: {0} {1}", InjectorName, ProxyDllName);
        try {
            Process.Start(startInfo);
        } catch (Win32Exception ex) when (ex.NativeErrorCode == 1223) {
            // 用户取消了 UAC 授权
            throw new SakuraToolsException("已取消管理员授权，半自动托盒代理启动失败");
        }
    }

    private static async Task DownloadToolAsync(string url, string path)
    {
        if (File.Exists(path)) {
            return;
        }

        // 先下载到临时文件，成功后再移动，避免留下不完整的文件
        var tempPath = path + ".download";
        Log.Information("正在下载 SakuraTools: {0}", Path.GetFileName(path));
        await DownloadUtil.DownloadAsync(url, tempPath);
        File.Move(tempPath, path, true);
        Log.Information("SakuraTools 下载完成: {0}", path);
    }
}

public class SakuraToolsException(string message) : Exception(message);
