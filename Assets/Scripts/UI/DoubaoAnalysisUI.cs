using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// 豆包AI分析UI控制器
/// </summary>
public class DoubaoAnalysisUI : MonoBehaviour
{
    [Header("UI组件")]
    [Tooltip("分析按钮")]
    public Button analyzeButton;
    
    [Tooltip("自定义提示输入框")]
    public TMP_InputField promptInputField;
    
    [Tooltip("分析结果显示区域")]
    public TMP_Text resultText;
    
    [Tooltip("状态显示文本")]
    public TMP_Text statusText;
    
    [Tooltip("滚动视图")]
    public ScrollRect scrollRect;
    
    private DoubaoImageAnalyzer analyzer;
    
    void Start()
    {
        // 获取豆包分析器
        analyzer = FindObjectOfType<DoubaoImageAnalyzer>();
        if (analyzer == null)
        {
            // 如果没有找到，自动添加一个
            GameObject analyzerObj = new GameObject("DoubaoImageAnalyzer");
            analyzer = analyzerObj.AddComponent<DoubaoImageAnalyzer>();
        }
        
        // 设置UI事件
        if (analyzeButton != null)
        {
            analyzeButton.onClick.AddListener(OnAnalyzeButtonClick);
        }
        
        // 设置默认提示
        if (promptInputField != null)
        {
            promptInputField.text = "我给你发了一个图片请分析图片具体内容";
        }
        
        // 订阅分析事件
        DoubaoImageAnalyzer.OnAnalysisComplete += OnAnalysisComplete;
        DoubaoImageAnalyzer.OnAnalysisError += OnAnalysisError;
        
        // 初始状态
        UpdateStatus("准备就绪 - 截图后点击分析按钮");
        
        UnityEngine.Debug.Log("[豆包UI] 豆包AI分析界面已初始化");
    }
    
    void OnDestroy()
    {
        // 取消订阅
        DoubaoImageAnalyzer.OnAnalysisComplete -= OnAnalysisComplete;
        DoubaoImageAnalyzer.OnAnalysisError -= OnAnalysisError;
    }
    
    /// <summary>
    /// 分析按钮点击事件
    /// </summary>
    private void OnAnalyzeButtonClick()
    {
        if (analyzer == null)
        {
            UpdateStatus("❌ 豆包分析器未找到");
            return;
        }
        
        string customPrompt = promptInputField != null ? promptInputField.text : null;
        if (string.IsNullOrEmpty(customPrompt))
        {
            customPrompt = "我给你发了一个图片请分析图片具体内容";
        }
        
        UpdateStatus("🔍 正在分析最新截图...");
        SetButtonEnabled(false);
        
        // 分析最新截图
        analyzer.AnalyzeLatestScreenshot(customPrompt);
    }
    
    /// <summary>
    /// 分析完成回调
    /// </summary>
    private void OnAnalysisComplete(string analysis)
    {
        UpdateStatus("✅ 分析完成");
        SetButtonEnabled(true);
        
        if (resultText != null)
        {
            resultText.text = $"🤖 豆包AI分析结果:\n\n{analysis}";
            
            // 滚动到顶部
            if (scrollRect != null)
            {
                Canvas.ForceUpdateCanvases();
                scrollRect.verticalNormalizedPosition = 1f;
            }
        }
        
        UnityEngine.Debug.Log($"[豆包UI] 分析完成: {analysis}");
    }
    
    /// <summary>
    /// 分析错误回调
    /// </summary>
    private void OnAnalysisError(string error)
    {
        UpdateStatus($"❌ 分析失败: {error}");
        SetButtonEnabled(true);
        
        if (resultText != null)
        {
            resultText.text = $"❌ 分析失败:\n\n{error}\n\n请检查网络连接和API配置。";
        }
        
        UnityEngine.Debug.LogError($"[豆包UI] 分析失败: {error}");
    }
    
    /// <summary>
    /// 更新状态文本
    /// </summary>
    private void UpdateStatus(string status)
    {
        if (statusText != null)
        {
            statusText.text = status;
        }
    }
    
    /// <summary>
    /// 设置按钮可用状态
    /// </summary>
    private void SetButtonEnabled(bool enabled)
    {
        if (analyzeButton != null)
        {
            analyzeButton.interactable = enabled;
        }
    }
    
    /// <summary>
    /// 清空结果
    /// </summary>
    public void ClearResult()
    {
        if (resultText != null)
        {
            resultText.text = "等待分析结果...";
        }
        UpdateStatus("准备就绪 - 截图后点击分析按钮");
    }
    
    /// <summary>
    /// 设置自定义提示
    /// </summary>
    public void SetCustomPrompt(string prompt)
    {
        if (promptInputField != null)
        {
            promptInputField.text = prompt;
        }
    }
    
    /// <summary>
    /// 快速分析预设
    /// </summary>
    public void QuickAnalyze(string presetPrompt)
    {
        SetCustomPrompt(presetPrompt);
        OnAnalyzeButtonClick();
    }
    
    /// <summary>
    /// 分析界面元素
    /// </summary>
    public void AnalyzeUI()
    {
        QuickAnalyze("请分析这个界面的UI元素、布局和功能，包括按钮、文本、图标等组件。");
    }
    
    /// <summary>
    /// 分析文字内容
    /// </summary>
    public void AnalyzeText()
    {
        QuickAnalyze("请识别并提取图片中的所有文字内容，包括标题、正文、按钮文字等。");
    }
    
    /// <summary>
    /// 分析游戏截图
    /// </summary>
    public void AnalyzeGame()
    {
        QuickAnalyze("请分析这个游戏截图，包括游戏类型、界面元素、角色、场景等信息。");
    }
}
