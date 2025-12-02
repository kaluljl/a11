using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 语音聊天UI界面
/// 显示用户语音输入和AI回复
/// </summary>
public class VoiceChatUI : MonoBehaviour
{
    [Header("UI组件")]
    [SerializeField] private Text userInputText;
    [SerializeField] private Text aiResponseText;
    [SerializeField] private Text statusText;
    [SerializeField] private ScrollRect chatScrollRect;
    [SerializeField] private Button clearButton;
    
    [Header("显示配置")]
    [SerializeField] private bool showInTransparentWindow = true;
    [SerializeField] private Color userTextColor = Color.cyan;
    [SerializeField] private Color aiTextColor = Color.white;
    [SerializeField] private Color statusTextColor = Color.yellow;
    
    private VoiceToDeepSeekIntegration integration;
    
    private void Start()
    {
        InitializeUI();
        FindIntegrationComponent();
    }
    
    /// <summary>
    /// 初始化UI
    /// </summary>
    private void InitializeUI()
    {
        // 设置文本颜色
        if (userInputText != null)
            userInputText.color = userTextColor;
            
        if (aiResponseText != null)
            aiResponseText.color = aiTextColor;
            
        if (statusText != null)
            statusText.color = statusTextColor;
        
        // 设置清除按钮事件
        if (clearButton != null)
        {
            clearButton.onClick.AddListener(ClearChat);
        }
        
        // 适配透明窗口
        if (showInTransparentWindow)
        {
            ConfigureForTransparentWindow();
        }
        
        // 初始状态
        UpdateStatus("准备语音对话...");
    }
    
    /// <summary>
    /// 查找集成组件
    /// </summary>
    private void FindIntegrationComponent()
    {
        integration = FindObjectOfType<VoiceToDeepSeekIntegration>();
        if (integration != null)
        {
            // 将UI组件引用设置到集成组件
            SetUIReferencesToIntegration();
        }
    }
    
    /// <summary>
    /// 设置UI引用到集成组件
    /// </summary>
    private void SetUIReferencesToIntegration()
    {
        if (integration == null) return;
        
        // 使用反射设置UI组件引用
        var type = typeof(VoiceToDeepSeekIntegration);
        
        var userInputField = type.GetField("userInputText", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        var aiResponseField = type.GetField("aiResponseText", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        var statusField = type.GetField("statusText", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        var scrollField = type.GetField("chatScrollRect", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        
        if (userInputField != null) userInputField.SetValue(integration, userInputText);
        if (aiResponseField != null) aiResponseField.SetValue(integration, aiResponseText);
        if (statusField != null) statusField.SetValue(integration, statusText);
        if (scrollField != null) scrollField.SetValue(integration, chatScrollRect);
        
        Debug.Log("UI组件引用已设置到VoiceToDeepSeekIntegration");
    }
    
    /// <summary>
    /// 配置透明窗口显示
    /// </summary>
    private void ConfigureForTransparentWindow()
    {
        // 设置UI位置，避免与录音按钮重叠
        RectTransform rectTransform = GetComponent<RectTransform>();
        if (rectTransform != null)
        {
            // 设置为左侧显示
            rectTransform.anchorMin = new Vector2(0, 0.5f);
            rectTransform.anchorMax = new Vector2(0, 0.5f);
            rectTransform.anchoredPosition = new Vector2(200, 0);
            rectTransform.sizeDelta = new Vector2(350, 300);
        }
        
        // 设置半透明背景
        Image backgroundImage = GetComponent<Image>();
        if (backgroundImage != null)
        {
            backgroundImage.color = new Color(0, 0, 0, 0.7f);
        }
    }
    
    /// <summary>
    /// 更新状态显示
    /// </summary>
    public void UpdateStatus(string status)
    {
        if (statusText != null)
        {
            statusText.text = status;
        }
    }
    
    /// <summary>
    /// 显示用户输入
    /// </summary>
    public void ShowUserInput(string input)
    {
        if (userInputText != null)
        {
            userInputText.text = "用户: " + input;
        }
    }
    
    /// <summary>
    /// 显示AI回复
    /// </summary>
    public void ShowAIResponse(string response)
    {
        if (aiResponseText != null)
        {
            aiResponseText.text = "AI: " + response;
        }
    }
    
    /// <summary>
    /// 清除聊天内容
    /// </summary>
    public void ClearChat()
    {
        if (userInputText != null)
            userInputText.text = "";
            
        if (aiResponseText != null)
            aiResponseText.text = "";
            
        if (integration != null)
        {
            integration.ClearChatHistory();
        }
        
        UpdateStatus("聊天记录已清除");
    }
    
    /// <summary>
    /// 创建聊天UI界面
    /// </summary>
    public static GameObject CreateChatUI(Canvas parentCanvas)
    {
        // 创建主面板
        GameObject chatPanel = new GameObject("VoiceChatPanel");
        chatPanel.transform.SetParent(parentCanvas.transform, false);
        
        // 添加背景
        Image panelImage = chatPanel.AddComponent<Image>();
        panelImage.color = new Color(0, 0, 0, 0.7f);
        
        // 设置面板大小和位置
        RectTransform panelRect = chatPanel.GetComponent<RectTransform>();
        panelRect.sizeDelta = new Vector2(350, 300);
        panelRect.anchorMin = new Vector2(0, 0.5f);
        panelRect.anchorMax = new Vector2(0, 0.5f);
        panelRect.anchoredPosition = new Vector2(200, 0);
        
        // 创建用户输入文本
        GameObject userTextObj = CreateTextObject("UserInputText", chatPanel.transform, new Vector2(0, 100), "用户: ");
        Text userText = userTextObj.GetComponent<Text>();
        userText.color = Color.cyan;
        
        // 创建AI回复文本
        GameObject aiTextObj = CreateTextObject("AIResponseText", chatPanel.transform, new Vector2(0, 50), "AI: ");
        Text aiText = aiTextObj.GetComponent<Text>();
        aiText.color = Color.white;
        
        // 创建状态文本
        GameObject statusTextObj = CreateTextObject("StatusText", chatPanel.transform, new Vector2(0, -100), "准备语音对话...");
        Text statusText = statusTextObj.GetComponent<Text>();
        statusText.color = Color.yellow;
        statusText.fontSize = 12;
        
        // 创建清除按钮
        GameObject clearButtonObj = CreateButton("ClearButton", chatPanel.transform, new Vector2(0, -130), "清除");
        
        // 添加VoiceChatUI组件
        VoiceChatUI chatUI = chatPanel.AddComponent<VoiceChatUI>();
        chatUI.userInputText = userText;
        chatUI.aiResponseText = aiText;
        chatUI.statusText = statusText;
        chatUI.clearButton = clearButtonObj.GetComponent<Button>();
        
        return chatPanel;
    }
    
    /// <summary>
    /// 创建文本对象
    /// </summary>
    private static GameObject CreateTextObject(string name, Transform parent, Vector2 position, string defaultText)
    {
        GameObject textObj = new GameObject(name);
        textObj.transform.SetParent(parent, false);
        
        Text text = textObj.AddComponent<Text>();
        text.text = defaultText;
        text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        text.fontSize = 14;
        text.color = Color.white;
        text.alignment = TextAnchor.MiddleLeft;
        
        RectTransform textRect = textObj.GetComponent<RectTransform>();
        textRect.sizeDelta = new Vector2(320, 30);
        textRect.anchoredPosition = position;
        
        return textObj;
    }
    
    /// <summary>
    /// 创建按钮对象
    /// </summary>
    private static GameObject CreateButton(string name, Transform parent, Vector2 position, string buttonText)
    {
        GameObject buttonObj = new GameObject(name);
        buttonObj.transform.SetParent(parent, false);
        
        Button button = buttonObj.AddComponent<Button>();
        Image buttonImage = buttonObj.AddComponent<Image>();
        buttonImage.color = new Color(0.3f, 0.3f, 0.3f, 0.8f);
        
        RectTransform buttonRect = buttonObj.GetComponent<RectTransform>();
        buttonRect.sizeDelta = new Vector2(80, 25);
        buttonRect.anchoredPosition = position;
        
        // 创建按钮文本
        GameObject textObj = new GameObject("Text");
        textObj.transform.SetParent(buttonObj.transform, false);
        
        Text text = textObj.AddComponent<Text>();
        text.text = buttonText;
        text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        text.fontSize = 12;
        text.color = Color.white;
        text.alignment = TextAnchor.MiddleCenter;
        
        RectTransform textRect = textObj.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = Vector2.zero;
        textRect.offsetMax = Vector2.zero;
        
        return buttonObj;
    }
}
