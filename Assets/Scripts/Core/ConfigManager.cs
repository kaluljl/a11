using System;
using System.IO;
using UnityEngine;

namespace VirtualCharacter.Core
{
    /// <summary>
    /// 配置管理器 - 负责加载和管理应用配置
    /// 所有配置项从配置文件读取，避免硬编码
    /// </summary>
    public class ConfigManager
    {
        private static ConfigManager _instance;
        public static ConfigManager Instance => _instance ??= new ConfigManager();

        private AppConfig _appConfig;
        private const string CONFIG_FILE_NAME = "AppConfig.json";

        /// <summary>
        /// 获取应用配置
        /// </summary>
        public AppConfig AppConfig => _appConfig;

        /// <summary>
        /// 初始化配置系统
        /// </summary>
        public void Initialize()
        {
            LoadConfig();
            Debug.Log("[ConfigManager] 配置系统初始化完成");
        }

        /// <summary>
        /// 加载配置文件
        /// </summary>
        private void LoadConfig()
        {
            try
            {
                string configPath = Path.Combine(Application.streamingAssetsPath, "Config", CONFIG_FILE_NAME);
                
                if (File.Exists(configPath))
                {
                    string jsonData = File.ReadAllText(configPath);
                    _appConfig = JsonUtility.FromJson<AppConfig>(jsonData);
                    Debug.Log($"[ConfigManager] 配置加载成功: {configPath}");
                }
                else
                {
                    // 如果配置文件不存在，使用默认配置
                    _appConfig = CreateDefaultConfig();
                    SaveConfig();
                    Debug.LogWarning($"[ConfigManager] 配置文件不存在，已创建默认配置: {configPath}");
                }
            }
            catch (Exception ex)
            {
                Debug.LogError($"[ConfigManager] 配置加载失败: {ex.Message}");
                _appConfig = CreateDefaultConfig();
            }
        }

        /// <summary>
        /// 保存配置文件
        /// </summary>
        public void SaveConfig()
        {
            try
            {
                string configPath = Path.Combine(Application.streamingAssetsPath, "Config", CONFIG_FILE_NAME);
                string directoryPath = Path.GetDirectoryName(configPath);
                
                if (!Directory.Exists(directoryPath))
                {
                    Directory.CreateDirectory(directoryPath);
                }

                string jsonData = JsonUtility.ToJson(_appConfig, true);
                File.WriteAllText(configPath, jsonData);
                Debug.Log("[ConfigManager] 配置保存成功");
            }
            catch (Exception ex)
            {
                Debug.LogError($"[ConfigManager] 配置保存失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 创建默认配置
        /// </summary>
        private AppConfig CreateDefaultConfig()
        {
            return new AppConfig
            {
                Version = "1.0.0",
                
                // AI配置
                AIRequestTimeout = 10f,
                AIMaxRetryCount = 3,
                AIRetryDelay = 1f,
                
                // 性能配置
                TargetFrameRate = 60,
                MaxMemoryUsageMB = 500,
                
                // UI配置
                InitialOpacity = 0.8f,
                EnableDarkMode = false,
                
                // 日志配置
                EnableLogging = true,
                LogLevel = LogLevel.Info
            };
        }

        /// <summary>
        /// 读取配置值（泛型方法）
        /// </summary>
        public T Read<T>(string key)
        {
            // TODO: 实现通过反射读取配置值
            return default(T);
        }
    }

    /// <summary>
    /// 应用配置数据结构
    /// </summary>
    [Serializable]
    public class AppConfig
    {
        [Header("版本信息")]
        public string Version = "1.0.0";

        [Header("AI配置")]
        [Tooltip("AI请求超时时间（秒）")]
        public float AIRequestTimeout = 10f;
        
        [Tooltip("AI请求最大重试次数")]
        public int AIMaxRetryCount = 3;
        
        [Tooltip("重试间隔（秒）")]
        public float AIRetryDelay = 1f;

        [Header("性能配置")]
        [Tooltip("目标帧率")]
        public int TargetFrameRate = 60;
        
        [Tooltip("最大内存占用（MB）")]
        public int MaxMemoryUsageMB = 500;

        [Header("UI配置")]
        [Tooltip("初始透明度 (0-1)")]
        [Range(0f, 1f)]
        public float InitialOpacity = 0.8f;
        
        [Tooltip("启用深色模式")]
        public bool EnableDarkMode = false;

        [Header("日志配置")]
        public bool EnableLogging = true;
        public LogLevel LogLevel = LogLevel.Info;
    }

    /// <summary>
    /// 日志级别枚举
    /// </summary>
    public enum LogLevel
    {
        Debug = 0,
        Info = 1,
        Warning = 2,
        Error = 3
    }
}
