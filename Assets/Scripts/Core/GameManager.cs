using UnityEngine;
using System;

namespace VirtualCharacter.Core
{
    /// <summary>
    /// 游戏主管理器 - 单例模式
    /// 负责整体应用生命周期管理、模块初始化与协调
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        private static GameManager _instance;
        
        /// <summary>
        /// 单例实例访问点
        /// </summary>
        public static GameManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    var go = new GameObject("GameManager");
                    _instance = go.AddComponent<GameManager>();
                    DontDestroyOnLoad(go);
                }
                return _instance;
            }
        }

        /// <summary>
        /// 应用启动事件
        /// </summary>
        public event Action OnApplicationStarted;
        
        /// <summary>
        /// 应用暂停事件
        /// </summary>
        public event Action<bool> OnApplicationPaused;

        private bool _isInitialized = false;

        private void Awake()
        {
            // 双检锁确保单例唯一性
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }
            
            _instance = this;
            DontDestroyOnLoad(gameObject);
            
            InitializeCore();
        }

        /// <summary>
        /// 初始化核心系统
        /// </summary>
        private void InitializeCore()
        {
            if (_isInitialized) return;

            try
            {
                // 初始化配置管理器
                ConfigManager.Instance.Initialize();
                
                // 初始化数据管理器
                DataManager.Instance.Initialize();
                
                // 初始化事件系统
                EventManager.Instance.Initialize();
                
                // 初始化截图功能
                InitializeScreenshotCapture();
                
                _isInitialized = true;
                OnApplicationStarted?.Invoke();
                
                Debug.Log("[GameManager] 核心系统初始化完成");
            }
            catch (Exception ex)
            {
                Debug.LogError($"[GameManager] 核心系统初始化失败: {ex.Message}\n{ex.StackTrace}");
            }
        }

        /// <summary>
        /// 初始化截图功能
        /// </summary>
        private void InitializeScreenshotCapture()
        {
            // 检查是否已存在WindowsAPICapture组件
            WindowsAPICapture existingCapture = FindObjectOfType<WindowsAPICapture>();
            
            if (existingCapture == null)
            {
                // 在GameManager对象上添加WindowsAPICapture组件（专业Windows API实现）
                gameObject.AddComponent<WindowsAPICapture>();
                Debug.Log("[GameManager] Windows API截图功能已初始化 - 专业级全局钩子");
            }
            else
            {
                Debug.Log("[GameManager] 截图功能已存在");
            }
            
            // 初始化豆包AI分析器
            DoubaoImageAnalyzer existingAnalyzer = FindObjectOfType<DoubaoImageAnalyzer>();
            if (existingAnalyzer == null)
            {
                gameObject.AddComponent<DoubaoImageAnalyzer>();
                Debug.Log("[GameManager] 豆包AI图片分析器已初始化");
            }
            else
            {
                Debug.Log("[GameManager] 豆包AI分析器已存在");
            }
            
            // 重要：先初始化启动器，再初始化扫描器
            // 扫描器会在Start时自动将检测到的应用添加到启动器
            
            // 1. 先初始化语音应用启动器（准备好接收应用列表）
            VoiceAppLauncher existingLauncher = FindObjectOfType<VoiceAppLauncher>();
            if (existingLauncher == null)
            {
                gameObject.AddComponent<VoiceAppLauncher>();
                Debug.Log("[GameManager] 语音应用启动器已初始化");
            }
            else
            {
                Debug.Log("[GameManager] 语音应用启动器已存在");
            }
            
            // 2. 再初始化桌面应用扫描器（自动扫描并添加到启动器）
            DesktopAppScanner existingScanner = FindObjectOfType<DesktopAppScanner>();
            if (existingScanner == null)
            {
                gameObject.AddComponent<DesktopAppScanner>();
                Debug.Log("[GameManager] 桌面应用扫描器已初始化 - 将自动检测桌面应用");
            }
            else
            {
                Debug.Log("[GameManager] 桌面应用扫描器已存在");
            }
        }

        private void OnApplicationPause(bool pauseStatus)
        {
            OnApplicationPaused?.Invoke(pauseStatus);
        }

        private void OnApplicationQuit()
        {
            // 保存数据
            DataManager.Instance?.SaveAll();
        }
    }
}
