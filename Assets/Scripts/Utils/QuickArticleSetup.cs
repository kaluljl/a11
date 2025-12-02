using UnityEngine;

namespace VirtualCharacter.Utils
{
    /// <summary>
    /// 快速文章配置 - 解决编译错误的简化版本
    /// </summary>
    public class QuickArticleSetup : MonoBehaviour
    {
        [Header("自动配置")]
        [SerializeField] private bool _autoSetupOnStart = true;

        private void Start()
        {
            if (_autoSetupOnStart)
            {
                QuickSetup();
            }
        }

        /// <summary>
        /// 快速配置
        /// </summary>
        [ContextMenu("Quick Setup")]
        public void QuickSetup()
        {
            Debug.Log("=== 开始快速配置 ===");

            // 1. 配置相机
            SetupCamera();

            // 2. 添加TransparentWindow
            SetupTransparentWindow();

            // 3. 添加WinSetting
            SetupWinSetting();

            Debug.Log("=== ✅ 快速配置完成！ ===");
        }

        /// <summary>
        /// 配置相机
        /// </summary>
        private void SetupCamera()
        {
            Camera mainCamera = Camera.main;
            if (mainCamera == null) return;

            Debug.Log("配置相机...");
            mainCamera.clearFlags = CameraClearFlags.SolidColor;
            mainCamera.backgroundColor = new Color(0, 0, 0, 0);
            Debug.Log("✅ 相机配置完成");
        }

        /// <summary>
        /// 设置TransparentWindow
        /// </summary>
        private void SetupTransparentWindow()
        {
            Camera mainCamera = Camera.main;
            if (mainCamera == null) return;

            Debug.Log("添加TransparentWindow...");
            
            global::TransparentWindow tw = mainCamera.GetComponent<global::TransparentWindow>();
            if (tw == null)
            {
                tw = mainCamera.gameObject.AddComponent<global::TransparentWindow>();
                Debug.Log("✅ TransparentWindow已添加");
            }
        }

        /// <summary>
        /// 设置WinSetting
        /// </summary>
        private void SetupWinSetting()
        {
            Debug.Log("添加WinSetting...");

            global::WinSetting winSetting = FindObjectOfType<global::WinSetting>();
            if (winSetting == null)
            {
                GameObject winObj = new GameObject("WindowManager");
                winSetting = winObj.AddComponent<global::WinSetting>();
                
                // 直接设置参数
                winSetting.strProduct = "VirtualCharacterAI";
                winSetting.ResWidth = 600;
                winSetting.ResHeight = 600;
                
                Debug.Log("✅ WinSetting已添加");
            }
        }
    }
}
