using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 修复Canvas背景问题
/// 可以设置Canvas背景为透明或调整其颜色
/// </summary>
public class CanvasBackgroundFixer : MonoBehaviour
{
    [Header("Canvas设置")]
    [SerializeField] private Canvas targetCanvas;
    
    [Header("背景设置")]
    [SerializeField] private bool makeTransparent = true;
    [SerializeField] private Color backgroundColor = new Color(0, 0, 0, 0.5f);
    
    private void Start()
    {
        if (targetCanvas == null)
        {
            targetCanvas = FindObjectOfType<Canvas>();
        }
        
        FixCanvasBackground();
    }
    
    [ContextMenu("修复Canvas背景")]
    public void FixCanvasBackground()
    {
        if (targetCanvas == null)
        {
            Debug.LogError("未找到Canvas组件！");
            return;
        }
        
        // 查找Canvas下的所有Image组件
        Image[] images = targetCanvas.GetComponentsInChildren<Image>(true);
        
        foreach (var image in images)
        {
            // 如果是背景图像（通常是Canvas的直接子对象或名为Background/DragArea的对象）
            if (image.transform.parent == targetCanvas.transform || 
                image.gameObject.name.Contains("Background") || 
                image.gameObject.name.Contains("DragArea") ||
                image.gameObject.name.Contains("Panel"))
            {
                if (makeTransparent)
                {
                    // 保持Alpha通道为0（完全透明）但保留Raycast Target功能
                    Color color = image.color;
                    color.a = 0f;
                    image.color = color;
                    Debug.Log($"已将 {image.gameObject.name} 设置为透明");
                }
                else
                {
                    // 使用指定的背景颜色
                    image.color = backgroundColor;
                    Debug.Log($"已将 {image.gameObject.name} 设置为指定颜色");
                }
            }
        }
        
        Debug.Log("Canvas背景修复完成！");
    }
    
    [ContextMenu("查找所有背景元素")]
    public void FindAllBackgroundElements()
    {
        if (targetCanvas == null)
        {
            targetCanvas = FindObjectOfType<Canvas>();
            if (targetCanvas == null)
            {
                Debug.LogError("场景中没有Canvas！");
                return;
            }
        }
        
        Debug.Log("=== Canvas中的所有Image组件 ===");
        
        Image[] images = targetCanvas.GetComponentsInChildren<Image>(true);
        foreach (var image in images)
        {
            Debug.Log($"- {GetFullPath(image.transform)}: Color={image.color}, RaycastTarget={image.raycastTarget}");
        }
    }
    
    private string GetFullPath(Transform transform)
    {
        string path = transform.name;
        Transform parent = transform.parent;
        
        while (parent != null)
        {
            path = parent.name + "/" + path;
            parent = parent.parent;
        }
        
        return path;
    }
}
