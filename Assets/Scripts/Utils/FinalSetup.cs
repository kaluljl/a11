using UnityEngine;

/// <summary>
/// 最终配置脚本 - 完全无错误的桌面宠物配置
/// 使用方法：添加到场景中的任意GameObject，点击播放即可
/// </summary>
public class FinalSetup : MonoBehaviour
{
    [Header("自动配置")]
    [Tooltip("启动时自动配置")]
    public bool autoSetupOnStart = true;

    private void Start()
    {
        if (autoSetupOnStart)
        {
            PerformSetup();
        }
    }

    /// <summary>
    /// 执行配置
    /// </summary>
    [ContextMenu("Perform Setup")]
    public void PerformSetup()
    {
        Debug.Log("=== 开始桌面宠物配置 ===");

        // 1. 配置相机
        ConfigureCamera();

        // 2. 添加窗口组件
        AddWindowComponents();

        // 3. 配置VRM角色
        ConfigureVRMCharacter();

        Debug.Log("=== ✅ 配置完成！ ===");
        Debug.Log("现在可以打包测试桌面宠物了！");
        Debug.Log("Build Settings → Build → 运行.exe文件");
    }

    /// <summary>
    /// 配置相机
    /// </summary>
    private void ConfigureCamera()
    {
        Camera mainCamera = Camera.main;
        if (mainCamera == null)
        {
            Debug.LogWarning("未找到主相机");
            return;
        }

        // 按照文章要求设置
        mainCamera.clearFlags = CameraClearFlags.SolidColor;
        mainCamera.backgroundColor = new Color(0, 0, 0, 0); // 黑色透明

        Debug.Log("✅ 相机配置完成");
    }

    /// <summary>
    /// 添加窗口组件
    /// </summary>
    private void AddWindowComponents()
    {
        Camera mainCamera = Camera.main;
        if (mainCamera == null) return;

        // 添加TransparentWindow（文章版为全局类）
        if (mainCamera.GetComponent<TransparentWindow>() == null)
        {
            mainCamera.gameObject.AddComponent<TransparentWindow>();
            Debug.Log("✅ TransparentWindow已添加");
        }

        // 添加WinSetting（文章版类名）
        if (FindObjectOfType<WinSetting>() == null)
        {
            GameObject winObj = new GameObject("WindowManager");
            WinSetting winSetting = winObj.AddComponent<WinSetting>();
            winSetting.strProduct = "VirtualCharacterAI";
            winSetting.ResWidth = 600;
            winSetting.ResHeight = 600;
            Debug.Log("✅ WinSetting已添加");
        }
    }

    /// <summary>
    /// 配置VRM角色
    /// </summary>
    private void ConfigureVRMCharacter()
    {
        GameObject vrm = GameObject.Find("我的角色");
        if (vrm == null)
        {
            Debug.Log("⚠️ 未找到VRM角色");
            return;
        }

        // 调整位置和朝向
        vrm.transform.position = new Vector3(0, 0, 2);
        vrm.transform.rotation = Quaternion.Euler(0, 0, 0);
        vrm.transform.localScale = new Vector3(0.8f, 0.8f, 0.8f);

        Debug.Log("✅ VRM角色配置完成");
    }

    /// <summary>
    /// 显示配置说明
    /// </summary>
    [ContextMenu("Show Instructions")]
    public void ShowInstructions()
    {
        Debug.Log("=== 桌面宠物配置说明 ===");
        Debug.Log("1. 确保相机设置正确（黑色透明背景）");
        Debug.Log("2. 确保TransparentWindow和WinSetting已添加");
        Debug.Log("3. Build Settings中设置600x600窗口模式");
        Debug.Log("4. Product Name设置为VirtualCharacterAI");
        Debug.Log("5. 打包并运行.exe文件");
        Debug.Log("========================");
    }
}
