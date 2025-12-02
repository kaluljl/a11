using UnityEngine;
using System;
using System.IO;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using System.Diagnostics;

/// <summary>
/// 语音启动应用程序管理器
/// </summary>
public class VoiceAppLauncher : MonoBehaviour
{
    [System.Serializable]
    public class AppConfig
    {
        [Tooltip("应用名称（用于语音识别）")]
        public string appName;
        
        [Tooltip("语音命令（多个命令用逗号分隔，如：打开微信,启动微信,微信）")]
        public string voiceCommands;
        
        [Tooltip("应用程序路径或命令")]
        public string appPath;
        
        [Tooltip("是否为URL（网页）")]
        public bool isUrl = false;
        
        [HideInInspector]
        public string[] commands; // 解析后的命令数组
    }
    
    [Header("应用配置")]
    [Tooltip("配置要启动的应用程序")]
    public List<AppConfig> applications = new List<AppConfig>();
    
    [Header("焦点设置")]
    [Tooltip("启动应用后自动恢复Unity焦点（避免键盘失效）")]
    public bool restoreFocusAfterLaunch = true;
    
    // Windows API - 焦点控制
    [DllImport("user32.dll")]
    private static extern IntPtr GetForegroundWindow();
    
    [DllImport("user32.dll")]
    private static extern bool SetForegroundWindow(IntPtr hWnd);
    
    [DllImport("user32.dll", SetLastError = true)]
    private static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint processId);
    
    private IntPtr unityWindowHandle = IntPtr.Zero;
    
    void Start()
    {
        // 不再硬编码任何应用，完全由DesktopAppScanner自动检测
        // 用户可以在Inspector中手动添加想要的应用
        
        // 获取Unity窗口句柄
        unityWindowHandle = GetForegroundWindow();
        
        // 解析所有语音命令
        ParseVoiceCommands();
        
        UnityEngine.Debug.Log($"[语音应用启动器] 已初始化，当前配置 {applications.Count} 个应用（等待桌面扫描器自动添加）");
    }
    
    /// <summary>
    /// 解析语音命令
    /// </summary>
    void ParseVoiceCommands()
    {
        foreach (var app in applications)
        {
            if (!string.IsNullOrEmpty(app.voiceCommands))
            {
                app.commands = app.voiceCommands.Split(new[] { ',', '，' }, StringSplitOptions.RemoveEmptyEntries);
                for (int i = 0; i < app.commands.Length; i++)
                {
                    app.commands[i] = app.commands[i].Trim();
                }
            }
        }
    }
    
    /// <summary>
    /// 尝试通过语音命令启动应用
    /// </summary>
    /// <param name="voiceCommand">清理后的语音命令</param>
    /// <returns>是否成功匹配并启动</returns>
    public bool TryLaunchApp(string voiceCommand)
    {
        foreach (var app in applications)
        {
            if (app.commands == null || app.commands.Length == 0)
                continue;
            
            foreach (var cmd in app.commands)
            {
                if (voiceCommand.Contains(cmd))
                {
                    UnityEngine.Debug.Log($"[语音应用启动器] 匹配到命令: {cmd} -> {app.appName}");
                    return LaunchApp(app);
                }
            }
        }
        
        return false;
    }
    
    /// <summary>
    /// 启动应用程序
    /// </summary>
    bool LaunchApp(AppConfig app)
    {
        try
        {
            if (app.isUrl)
            {
                // 启动默认浏览器打开URL
                Application.OpenURL(app.appPath);
                UnityEngine.Debug.Log($"[语音应用启动器] ✅ 已在浏览器中打开: {app.appName}");
            }
            else
            {
                // 启动应用程序
                ProcessStartInfo startInfo = new ProcessStartInfo
                {
                    FileName = app.appPath,
                    UseShellExecute = true,
                    WindowStyle = ProcessWindowStyle.Normal
                };
                
                Process.Start(startInfo);
                UnityEngine.Debug.Log($"[语音应用启动器] ✅ 已启动应用: {app.appName}");
                
                // 等待一下让应用启动，然后恢复Unity焦点
                if (restoreFocusAfterLaunch && unityWindowHandle != IntPtr.Zero)
                {
                    StartCoroutine(RestoreFocusDelayed());
                }
            }
            
            return true;
        }
        catch (Exception ex)
        {
            UnityEngine.Debug.LogError($"[语音应用启动器] ❌ 启动 {app.appName} 失败: {ex.Message}");
            return false;
        }
    }
    
    /// <summary>
    /// 延迟恢复Unity窗口焦点
    /// </summary>
    System.Collections.IEnumerator RestoreFocusDelayed()
    {
        // 等待500毫秒让外部应用启动
        yield return new WaitForSeconds(0.5f);
        
        // 恢复Unity窗口焦点
        bool success = SetForegroundWindow(unityWindowHandle);
        
        if (success)
        {
            UnityEngine.Debug.Log("[语音应用启动器] ✅ 已恢复Unity窗口焦点（避免键盘失效）");
        }
        else
        {
            UnityEngine.Debug.LogWarning("[语音应用启动器] ⚠️ 恢复焦点失败，请手动点击Unity窗口");
        }
    }
    
    /// <summary>
    /// 获取所有应用命令（用于集成到ASR）
    /// </summary>
    public string[] GetAllCommands()
    {
        List<string> allCommands = new List<string>();
        
        foreach (var app in applications)
        {
            if (app.commands != null)
            {
                allCommands.AddRange(app.commands);
            }
        }
        
        return allCommands.ToArray();
    }
}
