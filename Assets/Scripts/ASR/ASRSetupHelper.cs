using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// ASR语音识别配置辅助脚本
/// 用于快速配置语音识别功能
/// </summary>
public class ASRSetupHelper : MonoBehaviour
{
    [Header("ASR配置")]
    [SerializeField] private string appID = "请填写讯飞AppID";
    [SerializeField] private string apiKey = "请填写讯飞APIKey";
    [SerializeField] private string apiSecret = "请填写讯飞APISecret";

    [Header("UI配置")]
    [SerializeField] private Button voiceButton;
    [SerializeField] private Text buttonText;
    [SerializeField] private Text recordTips;

    [Header("自动创建UI")]
    [SerializeField] private bool autoCreateUI = true;
    [SerializeField] private Canvas targetCanvas;

    [ContextMenu("配置ASR语音识别")]
    public void SetupASR()
    {
        // 创建ASR管理器对象
        GameObject asrManager = new GameObject("ASRManager");
        XunfeiSpeechToText speechToText = asrManager.AddComponent<XunfeiSpeechToText>();

        // 配置API信息
        ConfigureASRSettings(speechToText);

        // 如果需要自动创建UI
        if (autoCreateUI)
        {
            CreateASRUI(speechToText);
        }
        else
        {
            // 使用现有UI组件
            ConfigureExistingUI(speechToText);
        }

        Debug.Log("ASR语音识别配置完成！");
        Debug.Log("请在Inspector中填写正确的讯飞AppID、APIKey和APISecret");
    }

    private void ConfigureASRSettings(XunfeiSpeechToText speechToText)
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

    private void CreateASRUI(XunfeiSpeechToText speechToText)
    {
        Canvas canvas = targetCanvas;
        if (canvas == null)
        {
            // 查找场景中的Canvas
            canvas = FindObjectOfType<Canvas>();
            if (canvas == null)
            {
                // 创建新的Canvas
                GameObject canvasObj = new GameObject("ASR_Canvas");
                canvas = canvasObj.AddComponent<Canvas>();
                canvas.renderMode = RenderMode.ScreenSpaceOverlay;
                canvasObj.AddComponent<CanvasScaler>();
                canvasObj.AddComponent<GraphicRaycaster>();
            }
        }

        // 创建录音按钮
        GameObject buttonObj = new GameObject("VoiceButton");
        buttonObj.transform.SetParent(canvas.transform, false);
        
        Button button = buttonObj.AddComponent<Button>();
        Image buttonImage = buttonObj.AddComponent<Image>();
        buttonImage.color = Color.cyan;

        // 设置按钮位置和大小
        RectTransform buttonRect = buttonObj.GetComponent<RectTransform>();
        buttonRect.anchoredPosition = new Vector2(0, -100);
        buttonRect.sizeDelta = new Vector2(200, 50);

        // 创建按钮文本
        GameObject buttonTextObj = new GameObject("ButtonText");
        buttonTextObj.transform.SetParent(buttonObj.transform, false);
        
        Text buttonTextComponent = buttonTextObj.AddComponent<Text>();
        buttonTextComponent.text = "按住录音";
        buttonTextComponent.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        buttonTextComponent.fontSize = 16;
        buttonTextComponent.color = Color.black;
        buttonTextComponent.alignment = TextAnchor.MiddleCenter;

        RectTransform textRect = buttonTextObj.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = Vector2.zero;
        textRect.offsetMax = Vector2.zero;

        // 创建提示文本
        GameObject tipsObj = new GameObject("RecordTips");
        tipsObj.transform.SetParent(canvas.transform, false);
        
        Text tipsText = tipsObj.AddComponent<Text>();
        tipsText.text = "准备录音...";
        tipsText.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        tipsText.fontSize = 14;
        tipsText.color = Color.white;
        tipsText.alignment = TextAnchor.MiddleCenter;

        RectTransform tipsRect = tipsObj.GetComponent<RectTransform>();
        tipsRect.anchoredPosition = new Vector2(0, -150);
        tipsRect.sizeDelta = new Vector2(300, 30);

        // 配置ASR组件的UI引用
        ConfigureUIReferences(speechToText, button, buttonTextComponent, tipsText);
    }

    private void ConfigureExistingUI(XunfeiSpeechToText speechToText)
    {
        if (voiceButton != null && buttonText != null && recordTips != null)
        {
            ConfigureUIReferences(speechToText, voiceButton, buttonText, recordTips);
        }
        else
        {
            Debug.LogWarning("请在Inspector中指定UI组件或启用自动创建UI选项");
        }
    }

    private void ConfigureUIReferences(XunfeiSpeechToText speechToText, Button button, Text buttonText, Text recordTips)
    {
        // 使用反射设置UI组件引用
        var type = typeof(XunfeiSpeechToText);
        
        var buttonField = type.GetField("m_VoiceInputBotton", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        var buttonTextField = type.GetField("m_VoiceBottonText", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        var tipsField = type.GetField("m_RecordTips", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);

        if (buttonField != null) buttonField.SetValue(speechToText, button);
        if (buttonTextField != null) buttonTextField.SetValue(speechToText, buttonText);
        if (tipsField != null) tipsField.SetValue(speechToText, recordTips);
    }

    [ContextMenu("创建简单测试UI")]
    public void CreateSimpleTestUI()
    {
        // 查找或创建Canvas
        Canvas canvas = FindObjectOfType<Canvas>();
        if (canvas == null)
        {
            GameObject canvasObj = new GameObject("TestCanvas");
            canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasObj.AddComponent<CanvasScaler>();
            canvasObj.AddComponent<GraphicRaycaster>();
        }

        // 创建简单的录音按钮
        GameObject buttonObj = new GameObject("SimpleVoiceButton");
        buttonObj.transform.SetParent(canvas.transform, false);
        
        Button button = buttonObj.AddComponent<Button>();
        Image buttonImage = buttonObj.AddComponent<Image>();
        buttonImage.color = new Color(0.2f, 0.8f, 1f, 0.8f);

        RectTransform buttonRect = buttonObj.GetComponent<RectTransform>();
        buttonRect.anchoredPosition = Vector2.zero;
        buttonRect.sizeDelta = new Vector2(150, 40);

        // 按钮文本
        GameObject textObj = new GameObject("Text");
        textObj.transform.SetParent(buttonObj.transform, false);
        
        Text text = textObj.AddComponent<Text>();
        text.text = "语音识别";
        text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        text.fontSize = 14;
        text.color = Color.white;
        text.alignment = TextAnchor.MiddleCenter;

        RectTransform textRect = textObj.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = Vector2.zero;
        textRect.offsetMax = Vector2.zero;

        // 保存引用
        voiceButton = button;
        buttonText = text;

        Debug.Log("简单测试UI创建完成！");
    }
}
