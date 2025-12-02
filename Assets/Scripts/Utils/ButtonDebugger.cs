using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 按钮调试工具 - 在Scene视图中显示按钮的实际点击区域
/// </summary>
public class ButtonDebugger : MonoBehaviour
{
    [Header("调试设置")]
    public Color debugColor = Color.yellow;
    public bool showInGameView = true;
    
    private RectTransform rectTransform;
    
    void Start()
    {
        rectTransform = GetComponent<RectTransform>();
        
        if (rectTransform != null)
        {
            LogButtonInfo();
        }
    }
    
    void LogButtonInfo()
    {
        Debug.Log($"=== 按钮调试信息: {gameObject.name} ===");
        Debug.Log($"📐 RectTransform尺寸: {rectTransform.rect.width} x {rectTransform.rect.height}");
        Debug.Log($"📍 Position: {rectTransform.position}");
        Debug.Log($"📍 AnchoredPosition: {rectTransform.anchoredPosition}");
        Debug.Log($"⚓ Anchors: Min={rectTransform.anchorMin}, Max={rectTransform.anchorMax}");
        Debug.Log($"📌 Pivot: {rectTransform.pivot}");
        
        // 检查Image组件
        Image img = GetComponent<Image>();
        if (img != null)
        {
            Debug.Log($"🖼️ Image尺寸: {img.rectTransform.rect.width} x {img.rectTransform.rect.height}");
            Debug.Log($"🎯 Raycast Target: {img.raycastTarget}");
        }
        
        // 检查Layout组件
        LayoutElement layout = GetComponent<LayoutElement>();
        if (layout != null)
        {
            Debug.Log($"📏 Layout Element - Preferred: {layout.preferredWidth} x {layout.preferredHeight}");
        }
        
        ContentSizeFitter fitter = GetComponent<ContentSizeFitter>();
        if (fitter != null)
        {
            Debug.Log($"📐 Content Size Fitter - H:{fitter.horizontalFit}, V:{fitter.verticalFit}");
        }
    }
    
    // 在Scene视图中绘制调试框
    void OnDrawGizmos()
    {
        if (rectTransform == null)
            rectTransform = GetComponent<RectTransform>();
        
        if (rectTransform == null) return;
        
        // 获取四个角的世界坐标
        Vector3[] corners = new Vector3[4];
        rectTransform.GetWorldCorners(corners);
        
        // 绘制矩形框
        Gizmos.color = debugColor;
        Gizmos.DrawLine(corners[0], corners[1]);
        Gizmos.DrawLine(corners[1], corners[2]);
        Gizmos.DrawLine(corners[2], corners[3]);
        Gizmos.DrawLine(corners[3], corners[0]);
    }
    
    // 在Game视图中绘制（可选）
    void OnGUI()
    {
        if (!showInGameView || rectTransform == null) return;
        
        Vector3[] corners = new Vector3[4];
        rectTransform.GetWorldCorners(corners);
        
        // 转换到屏幕坐标
        Vector2 min = RectTransformUtility.WorldToScreenPoint(null, corners[0]);
        Vector2 max = RectTransformUtility.WorldToScreenPoint(null, corners[2]);
        
        // 翻转Y轴（GUI坐标系与屏幕坐标系不同）
        min.y = Screen.height - min.y;
        max.y = Screen.height - max.y;
        
        Rect screenRect = new Rect(min.x, max.y, max.x - min.x, min.y - max.y);
        
        // 绘制半透明矩形
        Color oldColor = GUI.color;
        GUI.color = new Color(debugColor.r, debugColor.g, debugColor.b, 0.3f);
        GUI.Box(screenRect, "");
        GUI.color = oldColor;
    }
}
