using UnityEngine;
using System;
using System.IO;
using System.Collections.Generic;
using System.Text;

/// <summary>
/// 桌面应用自动扫描器 - 自动检测桌面和开始菜单的应用
/// </summary>
public class DesktopAppScanner : MonoBehaviour
{
    [System.Serializable]
    public class DetectedApp
    {
        public string name;
        public string path;
        public string source; // Desktop, StartMenu, etc.
    }
    
    [Header("扫描设置")]
    [Tooltip("启动时自动扫描")]
    public bool scanOnStart = true;
    
    [Tooltip("扫描桌面快捷方式")]
    public bool scanDesktop = true;
    
    [Tooltip("扫描开始菜单")]
    public bool scanStartMenu = true;
    
    [Tooltip("扫描公共桌面")]
    public bool scanPublicDesktop = true;
    
    [Header("检测到的应用")]
    public List<DetectedApp> detectedApps = new List<DetectedApp>();
    
    void Start()
    {
        if (scanOnStart)
        {
            ScanApplications();
        }
    }
    
    /// <summary>
    /// 扫描所有应用程序
    /// </summary>
    public void ScanApplications()
    {
        detectedApps.Clear();
        
        UnityEngine.Debug.Log("[桌面应用扫描器] 开始扫描应用...");
        
        if (scanDesktop)
        {
            ScanFolder(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "桌面");
        }
        
        if (scanPublicDesktop)
        {
            ScanFolder(Environment.GetFolderPath(Environment.SpecialFolder.CommonDesktopDirectory), "公共桌面");
        }
        
        if (scanStartMenu)
        {
            ScanFolder(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.StartMenu), "Programs"), "开始菜单");
            ScanFolder(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonStartMenu), "Programs"), "公共开始菜单");
            
            // 扫描Windows附件（系统应用通常在这里）
            ScanFolder(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonStartMenu), "Programs", "Accessories"), "Windows附件");
        }
        
        UnityEngine.Debug.Log(string.Format("[桌面应用扫描器] ✅ 扫描完成，检测到 {0} 个应用", detectedApps.Count));
        
        // 自动应用到VoiceAppLauncher
        ApplyToLauncher();
    }
    
    /// <summary>
    /// 扫描指定文件夹
    /// </summary>
    void ScanFolder(string folderPath, string source)
    {
        if (!Directory.Exists(folderPath))
        {
            UnityEngine.Debug.LogWarning(string.Format("[桌面应用扫描器] 路径不存在: {0}", folderPath));
            return;
        }
        
        try
        {
            // 扫描.lnk快捷方式
            string[] shortcuts = Directory.GetFiles(folderPath, "*.lnk", SearchOption.AllDirectories);
            
            foreach (string shortcut in shortcuts)
            {
                try
                {
                    string targetPath = GetShortcutTarget(shortcut);
                    
                    if (!string.IsNullOrEmpty(targetPath) && File.Exists(targetPath))
                    {
                        string appName = Path.GetFileNameWithoutExtension(shortcut);
                        
                        // 过滤掉卸载程序等
                        if (!IsSystemApp(appName, targetPath))
                        {
                            detectedApps.Add(new DetectedApp
                            {
                                name = appName,
                                path = targetPath,
                                source = source
                            });
                            
                            UnityEngine.Debug.Log(string.Format("[桌面应用扫描器] 发现应用: {0} ({1})", appName, source));
                        }
                    }
                }
                catch (Exception ex)
                {
                    UnityEngine.Debug.LogWarning(string.Format("[桌面应用扫描器] 处理快捷方式失败 {0}: {1}", shortcut, ex.Message));
                }
            }
        }
        catch (Exception ex)
        {
            UnityEngine.Debug.LogError(string.Format("[桌面应用扫描器] 扫描文件夹失败 {0}: {1}", folderPath, ex.Message));
        }
    }
    
    /// <summary>
    /// 获取快捷方式目标路径（纯二进制解析，无COM依赖）
    /// </summary>
    string GetShortcutTarget(string shortcutPath)
    {
        if (!File.Exists(shortcutPath))
            return null;
            
        try
        {
            // 读取.lnk文件的二进制数据
            byte[] fileBytes = File.ReadAllBytes(shortcutPath);
            
            // .lnk文件格式解析 - 查找目标路径
            for (int i = 0x14; i < fileBytes.Length - 260; i++)
            {
                // 检查所有盘符（A-Z）
                if (fileBytes.Length > i + 2 && 
                    fileBytes[i + 1] == (byte)':' && 
                    fileBytes[i + 2] == (byte)'\\' &&
                    char.IsLetter((char)fileBytes[i]))
                {
                    // 提取路径字符串
                    StringBuilder path = new StringBuilder();
                    for (int j = i; j < fileBytes.Length && fileBytes[j] != 0; j++)
                    {
                        char c = (char)fileBytes[j];
                        if (c >= 32 && c < 127) // 可打印ASCII字符
                        {
                            path.Append(c);
                        }
                        else
                        {
                            break;
                        }
                    }
                    
                    string targetPath = path.ToString();
                    
                    // 验证路径
                    if (targetPath.EndsWith(".exe", StringComparison.OrdinalIgnoreCase) && 
                        File.Exists(targetPath))
                    {
                        return targetPath;
                    }
                }
            }
            
            return null;
        }
        catch (Exception ex)
        {
            UnityEngine.Debug.LogWarning(string.Format("[桌面应用扫描器] 解析快捷方式失败 {0}: {1}", shortcutPath, ex.Message));
            return null;
        }
    }
    
    /// <summary>
    /// 判断是否为系统应用（过滤）
    /// </summary>
    bool IsSystemApp(string appName, string appPath)
    {
        string lowerName = appName.ToLower();
        string lowerPath = appPath.ToLower();
        
        // 过滤卸载程序
        if (lowerName.Contains("uninstall") || lowerName.Contains("卸载"))
            return true;
        
        // 过滤帮助文件
        if (lowerName.Contains("readme") || lowerName.Contains("help") || lowerName.Contains("说明"))
            return true;
        
        // 过滤更新程序
        if (lowerName.Contains("update") || lowerName.Contains("更新"))
            return true;
        
        // 过滤installer
        if (lowerName.Contains("install") || lowerName.Contains("setup"))
            return true;
        
        return false;
    }
    
    /// <summary>
    /// 应用到VoiceAppLauncher
    /// </summary>
    void ApplyToLauncher()
    {
        VoiceAppLauncher launcher = FindObjectOfType<VoiceAppLauncher>();
        
        if (launcher == null)
        {
            UnityEngine.Debug.LogWarning("[桌面应用扫描器] 未找到VoiceAppLauncher组件");
            return;
        }
        
        int addedCount = 0;
        
        foreach (DetectedApp app in detectedApps)
        {
            // 检查是否已存在
            bool exists = false;
            foreach (VoiceAppLauncher.AppConfig existingApp in launcher.applications)
            {
                if (existingApp.appPath == app.path)
                {
                    exists = true;
                    break;
                }
            }
            
            if (!exists)
            {
                // 生成语音命令
                string voiceCommands = GenerateVoiceCommands(app.name);
                
                launcher.applications.Add(new VoiceAppLauncher.AppConfig
                {
                    appName = app.name,
                    voiceCommands = voiceCommands,
                    appPath = app.path,
                    isUrl = false
                });
                
                addedCount++;
                UnityEngine.Debug.Log(string.Format("[桌面应用扫描器] ➕ 添加应用: {0} - 语音命令: {1}", app.name, voiceCommands));
            }
        }
        
        if (addedCount > 0)
        {
            // 重新解析命令（使用反射调用私有方法）
            System.Reflection.MethodInfo parseMethod = launcher.GetType().GetMethod("ParseVoiceCommands", 
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            
            if (parseMethod != null)
            {
                parseMethod.Invoke(launcher, null);
            }
            
            UnityEngine.Debug.Log(string.Format("[桌面应用扫描器] ✅ 已添加 {0} 个新应用到语音启动器", addedCount));
        }
        else
        {
            UnityEngine.Debug.Log("[桌面应用扫描器] 没有新应用需要添加");
        }
    }
    
    /// <summary>
    /// 生成语音命令
    /// </summary>
    string GenerateVoiceCommands(string appName)
    {
        List<string> commands = new List<string>();
        
        // 基础命令
        commands.Add(string.Format("打开{0}", appName));
        commands.Add(string.Format("启动{0}", appName));
        commands.Add(appName);
        
        // 处理常见应用的别名
        string lowerName = appName.ToLower();
        
        if (lowerName.Contains("wechat") || lowerName.Contains("微信"))
        {
            commands.Add("微信");
        }
        else if (lowerName.Contains("qq"))
        {
            commands.Add("QQ");
        }
        else if (lowerName.Contains("chrome"))
        {
            commands.Add("谷歌浏览器");
            commands.Add("Chrome");
        }
        else if (lowerName.Contains("edge"))
        {
            commands.Add("Edge");
            commands.Add("浏览器");
        }
        else if (lowerName.Contains("word"))
        {
            commands.Add("Word");
            commands.Add("文档");
        }
        else if (lowerName.Contains("excel"))
        {
            commands.Add("Excel");
            commands.Add("表格");
        }
        else if (lowerName.Contains("ppt") || lowerName.Contains("powerpoint"))
        {
            commands.Add("PPT");
            commands.Add("演示文稿");
        }
        else if (lowerName.Contains("vscode") || lowerName.Contains("visual studio code"))
        {
            commands.Add("VSCode");
            commands.Add("代码编辑器");
        }
        else if (lowerName.Contains("steam"))
        {
            commands.Add("Steam");
            commands.Add("游戏平台");
        }
        
        return string.Join(",", commands.ToArray());
    }
    
    /// <summary>
    /// 在Inspector中显示扫描按钮
    /// </summary>
    [ContextMenu("立即扫描应用")]
    public void ScanNow()
    {
        ScanApplications();
    }
    
    /// <summary>
    /// 清除检测到的应用
    /// </summary>
    [ContextMenu("清除检测结果")]
    public void ClearDetected()
    {
        detectedApps.Clear();
        UnityEngine.Debug.Log("[桌面应用扫描器] 已清除检测结果");
    }
}
