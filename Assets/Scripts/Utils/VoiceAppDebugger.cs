using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// 语音应用启动器调试工具
/// 用于检查应用列表和语音命令
/// </summary>
public class VoiceAppDebugger : MonoBehaviour
{
    [Header("调试设置")]
    [Tooltip("启动时自动显示应用列表")]
    public bool showOnStart = true;
    
    [Tooltip("显示详细的命令信息")]
    public bool showDetailedCommands = true;
    
    void Start()
    {
        if (showOnStart)
        {
            // 延迟2秒，等待扫描完成
            Invoke("ShowAppList", 2f);
        }
    }
    
    void Update()
    {
        // 按F9显示应用列表
        if (Input.GetKeyDown(KeyCode.F9))
        {
            ShowAppList();
        }
    }
    
    /// <summary>
    /// 显示应用列表
    /// </summary>
    [ContextMenu("显示应用列表")]
    public void ShowAppList()
    {
        VoiceAppLauncher launcher = FindObjectOfType<VoiceAppLauncher>();
        
        if (launcher == null)
        {
            Debug.LogError("❌ 未找到VoiceAppLauncher组件！");
            return;
        }
        
        Debug.Log("========== 🚀 语音应用启动器状态 ==========");
        Debug.Log($"📋 应用总数: {launcher.applications.Count}");
        Debug.Log("=========================================");
        
        if (launcher.applications.Count == 0)
        {
            Debug.LogWarning("⚠️ 应用列表为空！可能原因：");
            Debug.LogWarning("   1. DesktopAppScanner未运行");
            Debug.LogWarning("   2. 扫描失败");
            Debug.LogWarning("   3. 应用未正确添加");
            return;
        }
        
        // 显示每个应用
        for (int i = 0; i < launcher.applications.Count; i++)
        {
            var app = launcher.applications[i];
            
            Debug.Log($"\n【应用 {i + 1}】");
            Debug.Log($"  📱 名称: {app.appName}");
            Debug.Log($"  📂 路径: {app.appPath}");
            Debug.Log($"  🔗 URL: {(app.isUrl ? "是" : "否")}");
            
            if (showDetailedCommands)
            {
                if (app.commands != null && app.commands.Length > 0)
                {
                    Debug.Log($"  🎤 语音命令 ({app.commands.Length}个):");
                    foreach (var cmd in app.commands)
                    {
                        Debug.Log($"     ✓ \"{cmd}\"");
                    }
                }
                else
                {
                    Debug.LogWarning($"  ⚠️ 没有语音命令！");
                }
            }
            else
            {
                int cmdCount = app.commands != null ? app.commands.Length : 0;
                Debug.Log($"  🎤 语音命令数: {cmdCount}");
            }
        }
        
        Debug.Log("\n========== 测试建议 ==========");
        if (launcher.applications.Count > 0)
        {
            var firstApp = launcher.applications[0];
            if (firstApp.commands != null && firstApp.commands.Length > 0)
            {
                Debug.Log($"💡 尝试说: \"{firstApp.commands[0]}\"");
            }
        }
        Debug.Log("===============================\n");
        
        // 显示统计
        ShowStatistics(launcher);
    }
    
    /// <summary>
    /// 显示统计信息
    /// </summary>
    void ShowStatistics(VoiceAppLauncher launcher)
    {
        int totalCommands = 0;
        int appsWithCommands = 0;
        int appsWithoutCommands = 0;
        
        foreach (var app in launcher.applications)
        {
            if (app.commands != null && app.commands.Length > 0)
            {
                totalCommands += app.commands.Length;
                appsWithCommands++;
            }
            else
            {
                appsWithoutCommands++;
            }
        }
        
        Debug.Log("========== 📊 统计信息 ==========");
        Debug.Log($"✅ 有命令的应用: {appsWithCommands}");
        Debug.Log($"❌ 无命令的应用: {appsWithoutCommands}");
        Debug.Log($"🎤 总命令数: {totalCommands}");
        Debug.Log($"📈 平均命令数: {(appsWithCommands > 0 ? (float)totalCommands / appsWithCommands : 0):F1}");
        Debug.Log("================================\n");
    }
    
    /// <summary>
    /// 测试应用启动
    /// </summary>
    [ContextMenu("测试启动第一个应用")]
    public void TestLaunchFirstApp()
    {
        VoiceAppLauncher launcher = FindObjectOfType<VoiceAppLauncher>();
        
        if (launcher == null || launcher.applications.Count == 0)
        {
            Debug.LogError("❌ 没有可用的应用！");
            return;
        }
        
        var firstApp = launcher.applications[0];
        Debug.Log($"🧪 测试启动: {firstApp.appName}");
        
        if (firstApp.commands != null && firstApp.commands.Length > 0)
        {
            bool success = launcher.TryLaunchApp(firstApp.commands[0]);
            
            if (success)
            {
                Debug.Log($"✅ 测试成功！");
            }
            else
            {
                Debug.LogError($"❌ 测试失败！");
            }
        }
        else
        {
            Debug.LogError($"❌ 应用没有语音命令！");
        }
    }
    
    /// <summary>
    /// 检查扫描器状态
    /// </summary>
    [ContextMenu("检查扫描器状态")]
    public void CheckScannerStatus()
    {
        DesktopAppScanner scanner = FindObjectOfType<DesktopAppScanner>();
        
        Debug.Log("========== 🔍 扫描器状态 ==========");
        
        if (scanner == null)
        {
            Debug.LogError("❌ 未找到DesktopAppScanner组件！");
            return;
        }
        
        Debug.Log($"✅ 找到扫描器");
        Debug.Log($"📋 检测到的应用数: {scanner.detectedApps.Count}");
        Debug.Log($"⚙️ 启动时扫描: {scanner.scanOnStart}");
        Debug.Log($"🖥️ 扫描桌面: {scanner.scanDesktop}");
        Debug.Log($"📂 扫描开始菜单: {scanner.scanStartMenu}");
        
        if (scanner.detectedApps.Count > 0)
        {
            Debug.Log("\n前5个检测到的应用:");
            for (int i = 0; i < Mathf.Min(5, scanner.detectedApps.Count); i++)
            {
                var app = scanner.detectedApps[i];
                Debug.Log($"  {i + 1}. {app.name} ({app.source})");
            }
        }
        
        Debug.Log("==================================\n");
    }
}
