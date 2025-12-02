using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 菜单调试器 - 用于测试菜单显示问题
/// </summary>
public class MenuDebugger : MonoBehaviour
{
    [Header("测试按钮")]
    public KeyCode testKey = KeyCode.T;
    
    void Update()
    {
        if (Input.GetKeyDown(testKey))
        {
            CreateTestMenu();
        }
    }
    
    void CreateTestMenu()
    {
        Debug.Log("=== 创建测试菜单 ===");
        
        // 查找Canvas
        Canvas canvas = FindObjectOfType<Canvas>();
        if (canvas == null)
        {
            Debug.LogError("未找到Canvas！");
            return;
        }
        
        Debug.Log($"找到Canvas: {canvas.name}, RenderMode: {canvas.renderMode}");
        
        // 创建测试面板
        GameObject testPanel = new GameObject("TestMenuPanel");
        testPanel.transform.SetParent(canvas.transform, false);
        
        // 添加Image组件（背景）
        Image panelImage = testPanel.AddComponent<Image>();
        panelImage.color = Color.red; // 红色背景，非常显眼
        
        // 设置RectTransform
        RectTransform panelRect = testPanel.GetComponent<RectTransform>();
        panelRect.anchorMin = new Vector2(0.5f, 0.5f);
        panelRect.anchorMax = new Vector2(0.5f, 0.5f);
        panelRect.pivot = new Vector2(0.5f, 0.5f);
        panelRect.anchoredPosition = Vector2.zero; // 屏幕中央
        panelRect.sizeDelta = new Vector2(200, 100); // 200x100像素
        
        // 创建文本
        GameObject textObj = new GameObject("TestText");
        textObj.transform.SetParent(testPanel.transform, false);
        
        Text text = textObj.AddComponent<Text>();
        text.text = "测试菜单\nTest Menu";
        text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        text.fontSize = 16;
        text.color = Color.white;
        text.alignment = TextAnchor.MiddleCenter;
        
        // 设置文本RectTransform
        RectTransform textRect = textObj.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = Vector2.zero;
        textRect.offsetMax = Vector2.zero;
        
        Debug.Log($"测试菜单已创建，位置: {panelRect.anchoredPosition}, 大小: {panelRect.sizeDelta}");
        Debug.Log("如果你能看到红色的测试菜单，说明Canvas工作正常");
        Debug.Log("如果看不到，说明Canvas配置有问题");
        
        // 5秒后自动删除
        Destroy(testPanel, 5f);
    }
}
