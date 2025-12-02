using UnityEngine;
using UnityEditor;

/// <summary>
/// 截图功能编辑器菜单
/// </summary>
public class ScreenshotSetupEditor : Editor
{
    [MenuItem("GameObject/桌面宠物/添加截图功能", false, 10)]
    static void AddScreenshotCapture()
    {
        // 查找或创建ScreenshotManager对象
        GameObject screenshotManager = GameObject.Find("ScreenshotManager");
        
        if (screenshotManager == null)
        {
            screenshotManager = new GameObject("ScreenshotManager");
            Debug.Log("[截图设置] 创建了ScreenshotManager对象");
        }
        
        // 检查是否已有ScreenshotCapture组件
        ScreenshotCapture capture = screenshotManager.GetComponent<ScreenshotCapture>();
        if (capture == null)
        {
            capture = screenshotManager.AddComponent<ScreenshotCapture>();
            Debug.Log("[截图设置] 已添加ScreenshotCapture组件");
        }
        else
        {
            Debug.Log("[截图设置] ScreenshotCapture组件已存在");
        }
        
        // 选中该对象
        Selection.activeGameObject = screenshotManager;
        
        EditorUtility.DisplayDialog("截图功能设置完成", 
            "截图功能已成功添加！\n\n使用方法：\n" +
            "1. 运行游戏\n" +
            "2. 按F12键\n" +
            "3. 拖动鼠标选择截图区域\n" +
            "4. 释放鼠标完成截图\n\n" +
            "截图将保存在项目根目录的Screenshots文件夹中", 
            "确定");
    }
    
    [MenuItem("工具/桌面宠物/打开截图文件夹")]
    static void OpenScreenshotFolder()
    {
        string path = System.IO.Path.Combine(Application.dataPath, "..", "Screenshots");
        
        if (!System.IO.Directory.Exists(path))
        {
            System.IO.Directory.CreateDirectory(path);
        }
        
        EditorUtility.RevealInFinder(path);
    }
}
