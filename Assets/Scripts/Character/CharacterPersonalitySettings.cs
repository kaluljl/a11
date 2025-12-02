using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 人物身份设定管理器
/// 简化版本：主要用于设置AI的身份提示词
/// </summary>
public class CharacterPersonalitySettings : MonoBehaviour
{
    [Header("UI引用")]
    public InputField personalityPromptInput; // 身份提示词输入框
    public Button applySettingsButton;        // 应用设置按钮
    public Button resetSettingsButton;        // 重置设置按钮
    public Text previewText;                  // 预览文本
    
    [Header("当前设置")]
    public string currentPersonalityPrompt = "";
    
    // 默认提示词模板
    private string defaultPrompt = "你是一个温柔可爱的虚拟角色，说话风格活泼有趣，喜欢和用户聊天互动。";
    
    void Start()
    {
        InitializeUI();
        LoadSettings();
        SetupEventListeners();
    }
    
    /// <summary>
    /// 初始化UI组件
    /// </summary>
    void InitializeUI()
    {
        // 设置输入框占位符文本
        if (personalityPromptInput != null)
        {
            personalityPromptInput.placeholder.GetComponent<Text>().text = "请输入AI的身份设定，例如：你是一个温柔的虚拟助手...";
            
            // 设置为多行文本输入模式
            personalityPromptInput.lineType = InputField.LineType.MultiLineNewline;
            
            // 增加输入框高度，让它能显示更多内容
            RectTransform inputRect = personalityPromptInput.GetComponent<RectTransform>();
            if (inputRect != null)
            {
                inputRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, 150f);
            }
            
            // 添加LayoutElement确保输入框有固定高度
            UnityEngine.UI.LayoutElement layout = personalityPromptInput.GetComponent<UnityEngine.UI.LayoutElement>();
            if (layout == null)
            {
                layout = personalityPromptInput.gameObject.AddComponent<UnityEngine.UI.LayoutElement>();
            }
            layout.minHeight = 150;
            layout.preferredHeight = 150;
            
            // 获取输入框内的Text组件，设置自动换行
            Text inputText = personalityPromptInput.textComponent;
            if (inputText != null)
            {
                inputText.horizontalOverflow = HorizontalWrapMode.Wrap;
                inputText.verticalOverflow = VerticalWrapMode.Truncate;
            }
            
            Debug.Log("✅ 输入框引用正常，已设置为多行模式，高度150px");
            
            // 调试输入框状态
            Debug.Log($"🔍 输入框激活状态: {personalityPromptInput.gameObject.activeSelf}");
            Debug.Log($"🔍 输入框可交互: {personalityPromptInput.interactable}");
            Debug.Log($"🔍 输入框位置: {personalityPromptInput.transform.position}");
            
            // 检查Image组件的Raycast Target
            Image inputImage = personalityPromptInput.GetComponent<Image>();
            if (inputImage != null)
            {
                Debug.Log($"🔍 输入框Raycast Target: {inputImage.raycastTarget}");
            }
        }
        else
        {
            Debug.LogWarning("❌ 输入框引用为空！");
        }
        
        // 检查按钮引用并紧凑排列在左下角
        if (resetSettingsButton != null && applySettingsButton != null && personalityPromptInput != null)
        {
            // 确保按钮和输入框在同一个父容器下
            Transform parentPanel = personalityPromptInput.transform.parent;
            
            // 设置按钮间距参数
            float buttonWidth = 55f;   // 按钮宽度
            float buttonHeight = 28f;  // 按钮高度
            float buttonSpacing = 8f;  // 按钮之间的间距
            float bottomMargin = 10f;  // 距离底部的边距
            
            // 使用中心锚点并向左偏移
            float offsetFromCenter = 67f;  // 从中心向右偏移的距离
            
            // 设置重置按钮 - 中心偏左
            resetSettingsButton.transform.SetParent(parentPanel);
            resetSettingsButton.gameObject.SetActive(true);
            
            RectTransform resetRect = resetSettingsButton.GetComponent<RectTransform>();
            if (resetRect != null)
            {
                // 锚点设置为底部中心
                resetRect.anchorMin = new Vector2(0.5f, 0);
                resetRect.anchorMax = new Vector2(0.5f, 0);
                resetRect.pivot = new Vector2(0.5f, 0);
                // 从中心向左偏移
                resetRect.anchoredPosition = new Vector2(offsetFromCenter, bottomMargin);
                resetRect.sizeDelta = new Vector2(buttonWidth, buttonHeight);
            }
            
            // 设置应用按钮 - 紧挨着重置按钮右边
            applySettingsButton.transform.SetParent(parentPanel);
            applySettingsButton.gameObject.SetActive(true);
            
            RectTransform applyRect = applySettingsButton.GetComponent<RectTransform>();
            if (applyRect != null)
            {
                // 锚点也设置为底部中心
                applyRect.anchorMin = new Vector2(0.5f, 0);
                applyRect.anchorMax = new Vector2(0.5f, 0);
                applyRect.pivot = new Vector2(0.5f, 0);
                // 位置 = 第一个按钮位置 + 第一个按钮宽度 + 间距
                applyRect.anchoredPosition = new Vector2(offsetFromCenter + buttonWidth + buttonSpacing, bottomMargin);
                applyRect.sizeDelta = new Vector2(buttonWidth, buttonHeight);
            }
            
            Debug.Log("✅ 按钮已紧凑排列在左下角");
            Debug.Log($"🔍 重置按钮位置: {resetRect.anchoredPosition}");
            Debug.Log($"🔍 应用按钮位置: {applyRect.anchoredPosition}");
        }
        else
        {
            if (resetSettingsButton == null)
                Debug.LogWarning("❌ 重置按钮引用为空！");
            if (applySettingsButton == null)
                Debug.LogWarning("❌ 应用按钮引用为空！");
            if (personalityPromptInput == null)
                Debug.LogWarning("❌ 输入框引用为空！");
        }  
        
        Debug.Log("人物身份设定UI初始化完成");
    }
    
    /// <summary>
    /// 设置事件监听
    /// </summary>
    void SetupEventListeners()
    {
        // 输入框文本变化事件
        if (personalityPromptInput != null)
        {
            personalityPromptInput.onValueChanged.AddListener(OnPromptChanged);
        }
        
        // 应用设置按钮
        if (applySettingsButton != null)
        {
            applySettingsButton.onClick.AddListener(ApplySettings);
        }
        
        // 重置设置按钮
        if (resetSettingsButton != null)
        {
            resetSettingsButton.onClick.AddListener(ResetSettings);
        }
    }
    
    /// <summary>
    /// 提示词文本变化处理
    /// </summary>
    void OnPromptChanged(string newText)
    {
        currentPersonalityPrompt = newText;
        
        // 更新预览文本
        if (previewText != null)
        {
            previewText.text = string.IsNullOrEmpty(newText) ? "预览：" + defaultPrompt : "预览：" + newText;
        }
    }
    
    /// <summary>
    /// 应用设置
    /// </summary>
    void ApplySettings()
    {
        // 获取当前输入的提示词
        if (personalityPromptInput != null)
        {
            currentPersonalityPrompt = personalityPromptInput.text;
        }
        
        // 如果为空，使用默认提示词
        if (string.IsNullOrEmpty(currentPersonalityPrompt))
        {
            currentPersonalityPrompt = defaultPrompt;
        }
        
        // 保存设置到PlayerPrefs
        SaveSettings();
        
        // 应用到AI系统
        ApplyToAISystem();
        
        Debug.Log("人物身份设定已应用");
        Debug.Log($"当前提示词: {currentPersonalityPrompt}");
    }
    
    /// <summary>
    /// 重置设置为默认值
    /// </summary>
    void ResetSettings()
    {
        currentPersonalityPrompt = defaultPrompt;
        
        // 更新UI
        if (personalityPromptInput != null)
        {
            personalityPromptInput.text = defaultPrompt;
        }
        
        if (previewText != null)
        {
            previewText.text = "预览：" + defaultPrompt;
        }
        
        // 同时重置DeepSeek的人物设定
        DeepSeekService deepSeekService = FindObjectOfType<DeepSeekService>();
        if (deepSeekService != null)
        {
            deepSeekService.ResetPersonalitySettings();
        }
        
        Debug.Log("🔄 人物身份设定已重置为默认值");
    }
    
    /// <summary>
    /// 保存设置到本地
    /// </summary>
    void SaveSettings()
    {
        PlayerPrefs.SetString("CharacterPersonalityPrompt", currentPersonalityPrompt);
        PlayerPrefs.Save();
    }
    
    /// <summary>
    /// 从本地加载设置
    /// </summary>
    void LoadSettings()
    {
        currentPersonalityPrompt = PlayerPrefs.GetString("CharacterPersonalityPrompt", defaultPrompt);
        
        // 更新UI显示
        UpdateUIFromSettings();
    }
    
    /// <summary>
    /// 根据设置更新UI显示
    /// </summary>
    void UpdateUIFromSettings()
    {
        // 直接在输入框中显示当前设定，用户可以直接编辑
        if (personalityPromptInput != null)
        {
            personalityPromptInput.text = currentPersonalityPrompt;
        }
    }
    
    /// <summary>
    /// 应用设置到AI系统
    /// </summary>
    void ApplyToAISystem()
    {
        // 查找DeepSeek服务组件
        DeepSeekService deepSeekService = FindObjectOfType<DeepSeekService>();
        if (deepSeekService != null)
        {
            // 调用DeepSeek服务的方法来更新人物设定
            deepSeekService.UpdatePersonalitySettings(currentPersonalityPrompt);
            Debug.Log($"✅ 人物设定已成功应用到AI系统");
            Debug.Log($"📝 设定内容: {currentPersonalityPrompt}");
        }
        else
        {
            Debug.LogWarning("❌ 未找到DeepSeek服务组件，无法应用人物设定");
        }
    }
    
    /// <summary>
    /// 获取当前人物设定信息
    /// </summary>
    public string GetCurrentPersonalityPrompt()
    {
        return currentPersonalityPrompt;
    }
    
    /// <summary>
    /// 应用设置（供外部调用）
    /// </summary>
    public void ApplySettings(string prompt)
    {
        currentPersonalityPrompt = prompt;
        SaveSettings();
        ApplyToAISystem();
    }
    
    /// <summary>
    /// 重置设置（供外部调用）
    /// </summary>
    public void ResetSettingsPublic()
    {
        ResetSettings();
    }
}
