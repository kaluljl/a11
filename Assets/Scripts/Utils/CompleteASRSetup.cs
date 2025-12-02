using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 完整ASR语音识别配置脚本
/// 一键配置所有ASR相关功能，包括与桌面宠物的集成
/// </summary>
public class CompleteASRSetup : MonoBehaviour
{
    [Header("科大讯飞API配置")]
    [SerializeField] private string appID = "请填写讯飞AppID";
    [SerializeField] private string apiKey = "请填写讯飞APIKey";
    [SerializeField] private string apiSecret = "请填写讯飞APISecret";
    
    [Header("集成配置")]
    [SerializeField] private bool integrateWithExistingPet = true;
    [SerializeField] private bool createTransparentUI = true;
    [SerializeField] private bool enableDeepSeekIntegration = true;
    
    [Header("DeepSeek API配置")]
    [SerializeField] private string deepSeekApiKey = "sk-1e5ce9bf614b4b35a9a0dd918b94301a";
    [SerializeField] private string deepSeekSystemPrompt = "你是一个友好的AI桌面宠物助手，请用简洁明了的方式回答用户的问题。";
    [SerializeField] private int historyKeepCount = 15; // 保留的对话轮数
    
    [Header("TTS语音合成配置")]
    [SerializeField] private bool enableTTS = true;
    [SerializeField] private XunfeiTextToSpeech.Speaker defaultSpeaker = XunfeiTextToSpeech.Speaker.讯飞小燕;
    [SerializeField] private int ttsVolume = 50;
    [SerializeField] private int ttsPitch = 50;
    [SerializeField] private int ttsSpeed = 50;
    
    [ContextMenu("完整配置ASR系统")]
    public void SetupCompleteASRSystem()
    {
        Debug.Log("开始配置完整ASR系统...");
        
        // 1. 创建ASR管理器
        GameObject asrManager = CreateASRManager();
        
        // 2. 创建UI界面
        GameObject uiCanvas = CreateASRUI();
        
        // 3. 配置集成组件
        if (integrateWithExistingPet)
        {
            CreatePetIntegration(asrManager);
        }
        
        // 4. 配置DeepSeek集成
        if (enableDeepSeekIntegration)
        {
            CreateDeepSeekIntegration(asrManager);
            CreateChatUI(uiCanvas);
        }
        
        // 5. 配置TTS语音合成
        if (enableTTS)
        {
            CreateTTSService();
        }
        
        // 5. 最终配置检查
        ValidateSetup();
        
        Debug.Log("完整ASR系统配置完成！");
        Debug.Log("请填写正确的讯飞API信息，然后测试语音识别功能。");
    }
    
    /// <summary>
    /// 创建ASR管理器
    /// </summary>
    private GameObject CreateASRManager()
    {
        // 检查是否已存在ASR管理器
        XunfeiSpeechToText existingASR = FindObjectOfType<XunfeiSpeechToText>();
        if (existingASR != null)
        {
            Debug.Log("发现现有ASR组件，将更新配置");
            ConfigureASRComponent(existingASR);
            return existingASR.gameObject;
        }
        
        // 创建新的ASR管理器
        GameObject asrManager = new GameObject("ASRManager");
        XunfeiSpeechToText speechToText = asrManager.AddComponent<XunfeiSpeechToText>();
        
        // 配置API信息
        ConfigureASRComponent(speechToText);
        
        Debug.Log("ASR管理器创建完成");
        return asrManager;
    }
    
    /// <summary>
    /// 配置ASR组件
    /// </summary>
    private void ConfigureASRComponent(XunfeiSpeechToText speechToText)
    {
        // 使用反射设置私有字段
        var type = typeof(XunfeiSpeechToText);
        
        var appIDField = type.GetField("m_AppID", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        var apiKeyField = type.GetField("m_APIKey", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        var apiSecretField = type.GetField("m_APISecret", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        
        if (appIDField != null) appIDField.SetValue(speechToText, appID);
        if (apiKeyField != null) apiKeyField.SetValue(speechToText, apiKey);
        if (apiSecretField != null) apiSecretField.SetValue(speechToText, apiSecret);
    }
    
    /// <summary>
    /// 创建ASR UI界面
    /// </summary>
    private GameObject CreateASRUI()
    {
        // 查找或创建Canvas
        Canvas canvas = FindObjectOfType<Canvas>();
        if (canvas == null)
        {
            GameObject canvasObj = new GameObject("ASR_Canvas");
            canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasObj.AddComponent<CanvasScaler>();
            canvasObj.AddComponent<GraphicRaycaster>();
            
            // 如果是透明窗口模式，设置Canvas排序
            if (createTransparentUI)
            {
                canvas.sortingOrder = 100; // 确保在透明窗口上显示
            }
        }
        
        // 创建语音按钮
        GameObject voiceButton = CreateVoiceButton(canvas);
        
        // 创建状态文本
        GameObject statusText = CreateStatusText(canvas);
        
        // 配置UI位置（适配透明窗口）
        if (createTransparentUI)
        {
            ConfigureTransparentWindowUI(voiceButton, statusText);
        }
        
        // 绑定UI到ASR组件
        XunfeiSpeechToText asrComponent = FindObjectOfType<XunfeiSpeechToText>();
        if (asrComponent != null)
        {
            BindUIToASR(asrComponent, voiceButton.GetComponent<Button>(), 
                       voiceButton.GetComponentInChildren<Text>(), 
                       statusText.GetComponent<Text>());
        }
        
        Debug.Log("ASR UI界面创建完成");
        return canvas.gameObject;
    }
    
    /// <summary>
    /// 创建语音按钮
    /// </summary>
    private GameObject CreateVoiceButton(Canvas canvas)
    {
        GameObject buttonObj = new GameObject("VoiceButton");
        buttonObj.transform.SetParent(canvas.transform, false);
        
        Button button = buttonObj.AddComponent<Button>();
        Image buttonImage = buttonObj.AddComponent<Image>();
        
        // 设置按钮样式
        if (createTransparentUI)
        {
            buttonImage.color = new Color(0.2f, 0.8f, 1f, 0.8f);
        }
        else
        {
            buttonImage.color = Color.cyan;
        }
        
        // 设置按钮大小和位置
        RectTransform buttonRect = buttonObj.GetComponent<RectTransform>();
        buttonRect.sizeDelta = new Vector2(120, 40);
        
        // 创建按钮文本
        GameObject textObj = new GameObject("ButtonText");
        textObj.transform.SetParent(buttonObj.transform, false);
        
        Text text = textObj.AddComponent<Text>();
        text.text = "按住录音";
        text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        text.fontSize = 14;
        text.color = Color.white;
        text.alignment = TextAnchor.MiddleCenter;
        
        RectTransform textRect = textObj.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = Vector2.zero;
        textRect.offsetMax = Vector2.zero;
        
        return buttonObj;
    }
    
    /// <summary>
    /// 创建状态文本
    /// </summary>
    private GameObject CreateStatusText(Canvas canvas)
    {
        GameObject textObj = new GameObject("StatusText");
        textObj.transform.SetParent(canvas.transform, false);
        
        Text text = textObj.AddComponent<Text>();
        text.text = "准备语音识别...";
        text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        text.fontSize = 12;
        text.color = createTransparentUI ? new Color(1f, 1f, 1f, 0.9f) : Color.white;
        text.alignment = TextAnchor.MiddleCenter;
        
        RectTransform textRect = textObj.GetComponent<RectTransform>();
        textRect.sizeDelta = new Vector2(300, 25);
        
        return textObj;
    }
    
    /// <summary>
    /// 配置透明窗口UI
    /// </summary>
    private void ConfigureTransparentWindowUI(GameObject voiceButton, GameObject statusText)
    {
        // 将按钮放在右下角
        RectTransform buttonRect = voiceButton.GetComponent<RectTransform>();
        buttonRect.anchorMin = new Vector2(1, 0);
        buttonRect.anchorMax = new Vector2(1, 0);
        buttonRect.anchoredPosition = new Vector2(-70, 50);
        
        // 将状态文本放在按钮上方
        RectTransform statusRect = statusText.GetComponent<RectTransform>();
        statusRect.anchorMin = new Vector2(1, 0);
        statusRect.anchorMax = new Vector2(1, 0);
        statusRect.anchoredPosition = new Vector2(-150, 100);
        
        Debug.Log("透明窗口UI配置完成");
    }
    
    /// <summary>
    /// 绑定UI到ASR组件
    /// </summary>
    private void BindUIToASR(XunfeiSpeechToText asrComponent, Button button, Text buttonText, Text statusText)
    {
        var type = typeof(XunfeiSpeechToText);
        
        var buttonField = type.GetField("m_VoiceInputBotton", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        var buttonTextField = type.GetField("m_VoiceBottonText", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        var statusField = type.GetField("m_RecordTips", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        
        if (buttonField != null) buttonField.SetValue(asrComponent, button);
        if (buttonTextField != null) buttonTextField.SetValue(asrComponent, buttonText);
        if (statusField != null) statusField.SetValue(asrComponent, statusText);
        
        Debug.Log("UI组件绑定完成");
    }
    
    /// <summary>
    /// 创建宠物集成组件
    /// </summary>
    private void CreatePetIntegration(GameObject asrManager)
    {
        // 检查是否已存在集成组件
        SimpleASRIntegration existingIntegration = FindObjectOfType<SimpleASRIntegration>();
        if (existingIntegration != null)
        {
            Debug.Log("发现现有集成组件，跳过创建");
            return;
        }
        
        // 创建简化版集成组件
        GameObject integrationObj = new GameObject("SimpleASRIntegration");
        SimpleASRIntegration integration = integrationObj.AddComponent<SimpleASRIntegration>();
        
        // 设置ASR组件引用
        XunfeiSpeechToText asrComponent = asrManager.GetComponent<XunfeiSpeechToText>();
        if (asrComponent != null)
        {
            integration.SetASRComponent(asrComponent);
        }
        
        Debug.Log("简化版集成组件创建完成");
    }
    
    /// <summary>
    /// 验证配置
    /// </summary>
    private void ValidateSetup()
    {
        bool isValid = true;
        
        // 检查ASR组件
        XunfeiSpeechToText asrComponent = FindObjectOfType<XunfeiSpeechToText>();
        if (asrComponent == null)
        {
            Debug.LogError("ASR组件未找到！");
            isValid = false;
        }
        
        // 检查UI组件
        Button voiceButton = FindObjectOfType<Button>();
        if (voiceButton == null)
        {
            Debug.LogError("语音按钮未找到！");
            isValid = false;
        }
        
        // 检查API配置
        if (string.IsNullOrEmpty(appID) || appID.Contains("请填写"))
        {
            Debug.LogWarning("请填写正确的AppID");
            isValid = false;
        }
        
        if (string.IsNullOrEmpty(apiKey) || apiKey.Contains("请填写"))
        {
            Debug.LogWarning("请填写正确的APIKey");
            isValid = false;
        }
        
        if (string.IsNullOrEmpty(apiSecret) || apiSecret.Contains("请填写"))
        {
            Debug.LogWarning("请填写正确的APISecret");
            isValid = false;
        }
        
        if (isValid)
        {
            Debug.Log("✓ ASR系统配置验证通过！");
        }
        else
        {
            Debug.LogWarning("⚠ ASR系统配置存在问题，请检查上述警告信息");
        }
    }
    
    [ContextMenu("清理ASR组件")]
    public void CleanupASRComponents()
    {
        // 清理现有ASR组件
        XunfeiSpeechToText[] asrComponents = FindObjectsOfType<XunfeiSpeechToText>();
        foreach (var component in asrComponents)
        {
            DestroyImmediate(component.gameObject);
        }
        
        // 清理集成组件
        SimpleASRIntegration[] integrations = FindObjectsOfType<SimpleASRIntegration>();
        foreach (var integration in integrations)
        {
            DestroyImmediate(integration.gameObject);
        }
        
        Debug.Log("ASR组件清理完成");
    }
    
    [ContextMenu("测试API配置")]
    public void TestAPIConfiguration()
    {
        if (string.IsNullOrEmpty(appID) || appID.Contains("请填写"))
        {
            Debug.LogError("AppID未配置");
            return;
        }
        
        if (string.IsNullOrEmpty(apiKey) || apiKey.Contains("请填写"))
        {
            Debug.LogError("APIKey未配置");
            return;
        }
        
        if (string.IsNullOrEmpty(apiSecret) || apiSecret.Contains("请填写"))
        {
            Debug.LogError("APISecret未配置");
            return;
        }
        
        Debug.Log("✓ API配置信息完整，可以进行语音识别测试");
        Debug.Log($"AppID: {appID.Substring(0, Mathf.Min(8, appID.Length))}...");
        Debug.Log($"APIKey: {apiKey.Substring(0, Mathf.Min(8, apiKey.Length))}...");
        Debug.Log($"APISecret: {apiSecret.Substring(0, Mathf.Min(8, apiSecret.Length))}...");
    }
    
    /// <summary>
    /// 创建DeepSeek集成组件
    /// </summary>
    private void CreateDeepSeekIntegration(GameObject asrManager)
    {
        // 检查是否已存在DeepSeek服务
        DeepSeekService existingService = FindObjectOfType<DeepSeekService>();
        if (existingService == null)
        {
            // 创建DeepSeek服务
            GameObject deepSeekObj = new GameObject("DeepSeekService");
            DeepSeekService deepSeekService = deepSeekObj.AddComponent<DeepSeekService>();
            
            // 配置DeepSeek服务
            deepSeekService.SetApiKey(deepSeekApiKey);
            deepSeekService.SetSystemPrompt(deepSeekSystemPrompt);
            deepSeekService.SetHistoryKeepCount(historyKeepCount);
        }
        
        // 检查是否已存在语音到DeepSeek集成组件
        VoiceToDeepSeekIntegration existingIntegration = FindObjectOfType<VoiceToDeepSeekIntegration>();
        if (existingIntegration == null)
        {
            // 创建语音到DeepSeek集成组件
            GameObject integrationObj = new GameObject("VoiceToDeepSeekIntegration");
            VoiceToDeepSeekIntegration integration = integrationObj.AddComponent<VoiceToDeepSeekIntegration>();
            
            Debug.Log("DeepSeek集成组件创建完成");
        }
        else
        {
            Debug.Log("发现现有DeepSeek集成组件，跳过创建");
        }
    }
    
    /// <summary>
    /// 创建聊天UI界面
    /// </summary>
    private void CreateChatUI(GameObject canvasObj)
    {
        Canvas canvas = canvasObj.GetComponent<Canvas>();
        if (canvas == null) return;
        
        // 检查是否已存在聊天UI
        VoiceChatUI existingChatUI = FindObjectOfType<VoiceChatUI>();
        if (existingChatUI == null)
        {
            // 创建聊天UI
            GameObject chatUI = VoiceChatUI.CreateChatUI(canvas);
            Debug.Log("语音聊天UI创建完成");
        }
        else
        {
            Debug.Log("发现现有聊天UI，跳过创建");
        }
    }
    
    /// <summary>
    /// 创建TTS语音合成服务
    /// </summary>
    private void CreateTTSService()
    {
        // 检查是否已存在TTS服务
        XunfeiTextToSpeech existingTTS = FindObjectOfType<XunfeiTextToSpeech>();
        if (existingTTS == null)
        {
            // 创建TTS服务
            GameObject ttsObj = new GameObject("XunfeiTTSService");
            XunfeiTextToSpeech ttsService = ttsObj.AddComponent<XunfeiTextToSpeech>();
            
            // 配置TTS服务（使用与ASR相同的API信息）
            ttsService.SetAPIInfo(appID, apiKey, apiSecret);
            ttsService.SetVoiceSettings(defaultSpeaker, ttsVolume, ttsPitch, ttsSpeed);
            
            Debug.Log("TTS语音合成服务创建完成");
        }
        else
        {
            Debug.Log("发现现有TTS服务，跳过创建");
            // 更新现有TTS服务的配置
            existingTTS.SetAPIInfo(appID, apiKey, apiSecret);
            existingTTS.SetVoiceSettings(defaultSpeaker, ttsVolume, ttsPitch, ttsSpeed);
        }
    }
}
