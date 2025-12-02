using UnityEngine;

/// <summary>
/// 截图功能一键设置脚本
/// 使用方法：
/// 1. 在场景中创建空物体，命名为"ScreenshotManager"
/// 2. 添加此脚本
/// 3. 运行游戏，按F12开始截图
/// </summary>
public class ScreenshotSetup : MonoBehaviour
{
    void Start()
    {
        // 检查是否已存在ScreenshotCapture组件
        ScreenshotCapture existingCapture = FindObjectOfType<ScreenshotCapture>();
        
        if (existingCapture == null)
        {
            // 添加ScreenshotCapture组件
            gameObject.AddComponent<ScreenshotCapture>();
            Debug.Log("[截图设置] 截图功能已自动配置完成！");
            Debug.Log("[截图设置] 按F12键开始选择截图区域");
        }
        else
        {
            Debug.Log("[截图设置] 截图功能已存在，无需重复添加");
        }
    }
}
