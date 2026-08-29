using System;
using System.IO;
using System.Runtime.InteropServices;

namespace Nirvana.Common.Utils;

public static class PathUtil {
    // 系统架构 - win.x64
    public static readonly string DetectOperating = Tools.DetectOperatingSystemMode();
    public static readonly string SystemArch = DetectOperating + "." + Tools.DetectArchitectureMode();

    // 应用根目录 (单文件发布时 BaseDirectory 指向 %TEMP%\.net\... 临时解压目录, 优先使用可执行文件所在目录)
    public static readonly string AppDirectory = GetAppDirectory();

    public static readonly string CachePath = Path.Combine(AppDirectory, ".game_cache");
    public static readonly string ResourcePath = Path.Combine(AppDirectory, "resources");

    public static readonly string UpdaterBasePath = AppDirectory;
    public static readonly string UpdaterPath = Path.Combine(UpdaterBasePath, "updater");
    public static readonly string PluginsPath = Path.Combine(AppDirectory, "plugins");

    /**
     * 获取应用根目录
     * 单文件发布(自解压)时 BaseDirectory 指向 %TEMP%\.net\... 临时目录, 此时使用可执行文件所在目录
     */
    private static string GetAppDirectory()
    {
        var baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
        var extractMark = $"{Path.DirectorySeparatorChar}.net{Path.DirectorySeparatorChar}";
        if (baseDirectory.Contains(extractMark)) {
            var processPath = Environment.ProcessPath;
            if (!string.IsNullOrEmpty(processPath)) {
                var directory = Path.GetDirectoryName(processPath);
                if (!string.IsNullOrEmpty(directory)) {
                    return directory;
                }
            }
        }

        return baseDirectory;
    }

    // 脚本后缀
    public static readonly string ScriptSuffix = RuntimeInformation.IsOSPlatform(OSPlatform.Windows) ? ".bat" : RuntimeInformation.IsOSPlatform(OSPlatform.OSX) ? ".command" : ".sh";

    public static readonly string ScriptPath = Path.Combine(UpdaterPath, "update" + ScriptSuffix);

    public static readonly string CustomModsPath = Path.Combine(ResourcePath, "mods");

    public static readonly string SakuraToolsPath = Path.Combine(ResourcePath, "SakuraTools");

    public static readonly string GamePath = Path.Combine(CachePath, "Game");

    public static readonly string GameBasePath = Path.Combine(GamePath, "Base");
    public static readonly string GameBaseMcPath = Path.Combine(GameBasePath, ".minecraft");

    public static readonly string GameModsPath = Path.Combine(CachePath, "GameMods");

    public static readonly string CppGamePath = Path.Combine(CachePath, "CppGame");

    // 分割路径
    public static readonly string PathSeparator = RuntimeInformation.IsOSPlatform(OSPlatform.Windows) ? ";" : ":";

    public static readonly string WebSitePath = Path.Combine(ResourcePath, "static");

    public static readonly string CacheImagePath = Path.Combine(WebSitePath, "image");

    public static readonly string JavaPath = Path.Combine(CachePath, "Java");

    public static readonly string Jre8Path = Path.Combine(JavaPath, "jre8");

    public static readonly string Jre17Path = Path.Combine(JavaPath, "jdk17");

    public static readonly string Jre21Path = Path.Combine(JavaPath, "jdk21");

    public static readonly string ConfigPath = Path.Combine(ResourcePath, "nirvanaAccount.json");

    public static string JavaExePath => GetJavaExePath(); // javaw.exe

    private static string GetJavaExePath()
    {
        // Mac / Linux 没有 javaw.exe
        if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows)) {
            return NirvanaConfig.GetValue<bool>("useJavaW") ? "javaw.exe" : "java.exe";
        }

        return "java";
    }

    // public static void OpenDirectory(string path)
    // {
    //     try
    //     {
    //         if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
    //             Process.Start("explorer.exe", path);
    //         else if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
    //             Process.Start("open", path);
    //         else
    //             Process.Start("xdg-open", path);
    //     }
    //     catch (Exception ex)
    //     {
    //         Log.Error(ex, "Failed to open directory: {Path}", path);
    //     }
    // }
}