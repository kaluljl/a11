using UnityEngine;
using System.IO;
using System;

/// <summary>
/// 截图功能 - 支持F12快捷键和自定义区域截图
/// </summary>
public class ScreenshotCapture : MonoBehaviour
{
    [Header("截图设置")]
    [Tooltip("截图保存文件夹（相对于项目根目录）")]
    public string screenshotFolder = "Screenshots";
    
    [Tooltip("是否启用F12快捷键")]
    public bool enableF12Hotkey = true;
    
    [Header("区域选择UI")]
    [Tooltip("选择框的颜色")]
    public Color selectionBoxColor = new Color(0, 1, 0, 0.3f);
    
    [Tooltip("选择框边框颜色")]
    public Color selectionBorderColor = Color.green;
    
    [Tooltip("选择框边框宽度")]
    public float borderWidth = 2f;
    
    // 私有变量
    private bool isSelecting = false;
    private Vector2 selectionStart;
    private Vector2 selectionEnd;
    private Texture2D selectionTexture;
    private Texture2D borderTexture;
    private string savePath;
    
    void Start()
    {
        // 创建截图保存文件夹
        savePath = Path.Combine(Application.dataPath, "..", screenshotFolder);
        if (!Directory.Exists(savePath))
        {
            Directory.CreateDirectory(savePath);
            Debug.Log($"[截图] 创建截图文件夹: {savePath}");
        }
        
        // 创建选择框纹理
        selectionTexture = new Texture2D(1, 1);
        selectionTexture.SetPixel(0, 0, selectionBoxColor);
        selectionTexture.Apply();
        
        borderTexture = new Texture2D(1, 1);
        borderTexture.SetPixel(0, 0, selectionBorderColor);
        borderTexture.Apply();
        
        Debug.Log("[截图] 截图功能已启动 - 按F12开始选择截图区域");
    }
    
    void Update()
    {
        // F12快捷键
        if (enableF12Hotkey && Input.GetKeyDown(KeyCode.F12))
        {
            if (!isSelecting)
            {
                StartSelection();
            }
        }
        
        // 区域选择逻辑
        if (isSelecting)
        {
            // 鼠标左键按下 - 开始选择
            if (Input.GetMouseButtonDown(0))
            {
                selectionStart = Input.mousePosition;
                selectionEnd = Input.mousePosition;
            }
            
            // 鼠标拖动 - 更新选择区域
            if (Input.GetMouseButton(0))
            {
                selectionEnd = Input.mousePosition;
            }
            
            // 鼠标左键释放 - 完成选择并截图
            if (Input.GetMouseButtonUp(0))
            {
                // 先关闭选择状态，避免UI阻挡
                isSelecting = false;
                CaptureSelectedArea();
            }
            
            // ESC取消
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                CancelSelection();
            }
        }
    }
    
    void OnGUI()
    {
        if (isSelecting)
        {
            // 绘制半透明遮罩
            DrawScreenOverlay();
            
            // 绘制选择框
            DrawSelectionBox();
            
            // 绘制提示文字
            DrawInstructions();
        }
    }
    
    /// <summary>
    /// 开始区域选择
    /// </summary>
    public void StartSelection()
    {
        isSelecting = true;
        selectionStart = Vector2.zero;
        selectionEnd = Vector2.zero;
        Debug.Log("[截图] 开始选择截图区域 - 拖动鼠标选择区域，ESC取消");
    }
    
    /// <summary>
    /// 取消选择
    /// </summary>
    void CancelSelection()
    {
        isSelecting = false;
        Debug.Log("[截图] 已取消截图");
    }
    
    /// <summary>
    /// 截取选中区域
    /// </summary>
    void CaptureSelectedArea()
    {
        // 计算选择区域
        float x = Mathf.Min(selectionStart.x, selectionEnd.x);
        float y = Mathf.Min(selectionStart.y, selectionEnd.y);
        float width = Mathf.Abs(selectionEnd.x - selectionStart.x);
        float height = Mathf.Abs(selectionEnd.y - selectionStart.y);
        
        // 检查区域大小
        if (width < 10 || height < 10)
        {
            Debug.LogWarning("[截图] 选择区域太小，已取消");
            return;
        }
        
        // Unity的屏幕坐标是从左下角开始的，需要转换
        y = Screen.height - y - height;
        
        // 确保截图区域在屏幕范围内
        x = Mathf.Clamp(x, 0, Screen.width);
        y = Mathf.Clamp(y, 0, Screen.height);
        width = Mathf.Clamp(width, 1, Screen.width - x);
        height = Mathf.Clamp(height, 1, Screen.height - y);
        
        Debug.Log($"[截图] 截图区域: ({x}, {y}, {width}, {height})");
        
        // 等待一帧后截图（确保UI已隐藏）
        StartCoroutine(CaptureScreenshotCoroutine(new Rect(x, y, width, height)));
    }
    
    /// <summary>
    /// 截图协程
    /// </summary>
    System.Collections.IEnumerator CaptureScreenshotCoroutine(Rect captureRect)
    {
        // 等待渲染完成
        yield return new WaitForEndOfFrame();
        
        // 读取屏幕像素
        Texture2D screenshot = new Texture2D((int)captureRect.width, (int)captureRect.height, TextureFormat.RGB24, false);
        screenshot.ReadPixels(captureRect, 0, 0);
        screenshot.Apply();
        
        // 生成文件名
        string timestamp = DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss");
        string filename = $"Screenshot_{timestamp}.png";
        string fullPath = Path.Combine(savePath, filename);
        
        // 保存文件
        byte[] bytes = screenshot.EncodeToPNG();
        File.WriteAllBytes(fullPath, bytes);
        
        Debug.Log($"[截图] 截图已保存: {fullPath}");
        
        // 清理
        Destroy(screenshot);
    }
    
    /// <summary>
    /// 绘制屏幕遮罩
    /// </summary>
    void DrawScreenOverlay()
    {
        Color overlayColor = new Color(0, 0, 0, 0.5f);
        Texture2D overlayTexture = new Texture2D(1, 1);
        overlayTexture.SetPixel(0, 0, overlayColor);
        overlayTexture.Apply();
        
        GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), overlayTexture);
        
        Destroy(overlayTexture);
    }
    
    /// <summary>
    /// 绘制选择框
    /// </summary>
    void DrawSelectionBox()
    {
        if (selectionStart == Vector2.zero && selectionEnd == Vector2.zero)
            return;
        
        // 转换坐标（Unity GUI坐标系从左上角开始）
        Vector2 guiStart = new Vector2(selectionStart.x, Screen.height - selectionStart.y);
        Vector2 guiEnd = new Vector2(selectionEnd.x, Screen.height - selectionEnd.y);
        
        float x = Mathf.Min(guiStart.x, guiEnd.x);
        float y = Mathf.Min(guiStart.y, guiEnd.y);
        float width = Mathf.Abs(guiEnd.x - guiStart.x);
        float height = Mathf.Abs(guiEnd.y - guiStart.y);
        
        Rect selectionRect = new Rect(x, y, width, height);
        
        // 绘制半透明填充
        GUI.DrawTexture(selectionRect, selectionTexture);
        
        // 绘制边框
        DrawBorder(selectionRect, borderWidth);
        
        // 显示尺寸信息
        string sizeText = $"{(int)width} x {(int)height}";
        GUIStyle style = new GUIStyle();
        style.normal.textColor = Color.white;
        style.fontSize = 14;
        style.fontStyle = FontStyle.Bold;
        
        Vector2 textSize = style.CalcSize(new GUIContent(sizeText));
        GUI.Label(new Rect(x + width - textSize.x - 5, y + height + 5, textSize.x, textSize.y), sizeText, style);
    }
    
    /// <summary>
    /// 绘制边框
    /// </summary>
    void DrawBorder(Rect rect, float thickness)
    {
        // 上边框
        GUI.DrawTexture(new Rect(rect.x, rect.y, rect.width, thickness), borderTexture);
        // 下边框
        GUI.DrawTexture(new Rect(rect.x, rect.y + rect.height - thickness, rect.width, thickness), borderTexture);
        // 左边框
        GUI.DrawTexture(new Rect(rect.x, rect.y, thickness, rect.height), borderTexture);
        // 右边框
        GUI.DrawTexture(new Rect(rect.x + rect.width - thickness, rect.y, thickness, rect.height), borderTexture);
    }
    
    /// <summary>
    /// 绘制操作提示
    /// </summary>
    void DrawInstructions()
    {
        GUIStyle style = new GUIStyle();
        style.normal.textColor = Color.white;
        style.fontSize = 16;
        style.fontStyle = FontStyle.Bold;
        style.alignment = TextAnchor.UpperCenter;
        
        // 添加阴影效果
        GUIStyle shadowStyle = new GUIStyle(style);
        shadowStyle.normal.textColor = Color.black;
        
        string instructions = "拖动鼠标选择截图区域 | ESC取消";
        
        float y = 20;
        
        // 绘制阴影
        GUI.Label(new Rect(1, y + 1, Screen.width, 30), instructions, shadowStyle);
        // 绘制文字
        GUI.Label(new Rect(0, y, Screen.width, 30), instructions, style);
    }
    
    /// <summary>
    /// 公开方法：通过代码触发截图
    /// </summary>
    public void TriggerScreenshot()
    {
        if (!isSelecting)
        {
            StartSelection();
        }
    }
    
    void OnDestroy()
    {
        if (selectionTexture != null)
            Destroy(selectionTexture);
        if (borderTexture != null)
            Destroy(borderTexture);
    }
}
