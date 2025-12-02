using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 桌面宠物ASR语音识别集成脚本
/// 将语音识别功能与现有宠物系统整合
/// </summary>
public class PetASRIntegration : MonoBehaviour
{
    [Header("ASR组件引用")]
    [SerializeField] private XunfeiSpeechToText asrComponent;
    
    [Header("宠物系统引用（可选）")]
    [SerializeField] private MonoBehaviour petController;
    [SerializeField] private MonoBehaviour aiManager;
    [SerializeField] private MonoBehaviour chatService;
    
    [Header("UI配置")]
    [SerializeField] private Button voiceButton;
    [SerializeField] private Text statusText;
    [SerializeField] private bool showUIOnTransparentWindow = true;
    
    [Header("语音命令配置")]
    [SerializeField] private bool enableVoiceCommands = true;
    [SerializeField] private string[] wakeUpWords = {"小助手", "宠物", "你好"};
    [SerializeField] private string[] actionCommands = {"跳舞", "挥手", "转圈", "坐下", "截图", "截屏", "拍照", "保存屏幕", "截取屏幕", "帮我截图", "帮我截屏", "截个图", "拍个照"};
    
    private bool isListening = false;
    private string lastRecognizedText = "";

    private void Start()
    {
        InitializeASRIntegration();
    }

    /// <summary>
    /// 初始化ASR集成
    /// </summary>
    private void InitializeASRIntegration()
    {
        // 查找ASR组件
        if (asrComponent == null)
        {
            asrComponent = FindObjectOfType<XunfeiSpeechToText>();
        }
        
        // 查找宠物系统组件（可选，如果存在的话）
        if (petController == null)
        {
            // 尝试通过名称查找，避免类型依赖
            GameObject petObj = GameObject.Find("VRMPetController");
            if (petObj != null)
                petController = petObj.GetComponent<MonoBehaviour>();
        }
        
        if (aiManager == null)
        {
            GameObject aiObj = GameObject.Find("AIManager");
            if (aiObj != null)
                aiManager = aiObj.GetComponent<MonoBehaviour>();
        }
        
        if (chatService == null)
        {
            GameObject chatObj = GameObject.Find("ChatGPTService");
            if (chatObj != null)
                chatService = chatObj.GetComponent<MonoBehaviour>();
        }
        
        // 设置UI位置（适配透明窗口）
        if (showUIOnTransparentWindow && voiceButton != null)
        {
            SetupTransparentWindowUI();
        }
        
        Debug.Log("PetASRIntegration初始化完成");
    }

    /// <summary>
    /// 设置透明窗口UI
    /// </summary>
    private void SetupTransparentWindowUI()
    {
        // 将语音按钮放置在适合透明窗口的位置
        RectTransform buttonRect = voiceButton.GetComponent<RectTransform>();
        if (buttonRect != null)
        {
            // 设置为屏幕右下角
            buttonRect.anchorMin = new Vector2(1, 0);
            buttonRect.anchorMax = new Vector2(1, 0);
            buttonRect.anchoredPosition = new Vector2(-60, 60);
            buttonRect.sizeDelta = new Vector2(100, 40);
        }
        
        // 设置按钮样式（半透明）
        Image buttonImage = voiceButton.GetComponent<Image>();
        if (buttonImage != null)
        {
            buttonImage.color = new Color(0.2f, 0.8f, 1f, 0.7f);
        }
    }

    /// <summary>
    /// 处理语音识别结果
    /// </summary>
    /// <param name="recognizedText">识别的文本</param>
    public void OnSpeechRecognized(string recognizedText)
    {
        if (string.IsNullOrEmpty(recognizedText))
            return;
            
        lastRecognizedText = recognizedText;
        Debug.Log($"语音识别结果：{recognizedText}");
        
        // 更新状态文本
        if (statusText != null)
        {
            statusText.text = $"识别结果：{recognizedText}";
        }
        
        // 处理语音命令
        if (enableVoiceCommands)
        {
            bool commandHandled = ProcessVoiceCommand(recognizedText);
            
            // 如果命令没有被处理，发送给AI系统
            if (!commandHandled)
            {
                SendToAISystem(recognizedText);
            }
        }
        else
        {
            // 如果禁用了语音命令，直接发送给AI系统
            SendToAISystem(recognizedText);
        }
    }

    /// <summary>
    /// 处理语音命令
    /// </summary>
    /// <param name="command">语音命令</param>
    /// <returns>是否成功处理命令</returns>
    private bool ProcessVoiceCommand(string command)
    {
        // 去除所有标点符号，便于匹配
        string cleanCommand = command.Replace("。", "").Replace("，", "").Replace("！", "").Replace("？", "")
                                     .Replace("、", "").Replace("；", "").Replace("：", "").Replace("\"", "")
                                     .Replace("'", "").Replace(".", "").Replace(",", "")
                                     .Replace("!", "").Replace("?", "").Trim();
        
        Debug.Log($"清理后的命令: '{cleanCommand}'");
        
        // 检查唤醒词
        bool isWakeUpCommand = false;
        foreach (string wakeWord in wakeUpWords)
        {
            if (cleanCommand.Contains(wakeWord))
            {
                isWakeUpCommand = true;
                break;
            }
        }
        
        if (isWakeUpCommand)
        {
            Debug.Log("检测到唤醒词");
            TriggerWakeUpResponse();
            return true;
        }
        
        // 检查动作命令
        foreach (string actionCmd in actionCommands)
        {
            Debug.Log($"检查命令匹配: '{cleanCommand}' 是否包含 '{actionCmd}'");
            if (cleanCommand.Contains(actionCmd))
            {
                Debug.Log($"检测到动作命令：{actionCmd}");
                
                // 尝试执行动作命令
                bool commandExecuted = ExecuteActionCommand(actionCmd);
                
                if (commandExecuted)
                {
                    return true;
                }
                else
                {
                    Debug.Log($"动作命令 {actionCmd} 执行失败，将发送给AI处理");
                    return false;
                }
            }
        }
        
        // 没有匹配到任何命令
        return false;
    }

    /// <summary>
    /// 触发唤醒响应
    /// </summary>
    private void TriggerWakeUpResponse()
    {
        // 宠物响应唤醒
        if (petController != null)
        {
            // 可以触发特定动画或行为
            Debug.Log("宠物响应唤醒");
        }
        
        // 更新状态
        if (statusText != null)
        {
            statusText.text = "我在听，请说话...";
        }
    }

    /// <summary>
    /// 执行动作命令
    /// </summary>
    /// <param name="action">动作名称</param>
    /// <returns>是否执行成功</returns>
    private bool ExecuteActionCommand(string action)
    {
        switch (action)
        {
            case "跳舞":
                if (petController == null)
                {
                    Debug.LogWarning("未找到宠物控制器，无法执行跳舞");
                    return false;
                }
                // 触发跳舞动画
                Debug.Log("宠物开始跳舞");
                return true;
                
            case "挥手":
                if (petController == null)
                {
                    Debug.LogWarning("未找到宠物控制器，无法执行挥手");
                    return false;
                }
                // 触发挥手动画
                Debug.Log("宠物挥手");
                return true;
                
            case "转圈":
                if (petController == null)
                {
                    Debug.LogWarning("未找到宠物控制器，无法执行转圈");
                    return false;
                }
                // 触发转圈动画
                Debug.Log("宠物转圈");
                return true;
                
            case "坐下":
                if (petController == null)
                {
                    Debug.LogWarning("未找到宠物控制器，无法执行坐下");
                    return false;
                }
                // 触发坐下动画
                Debug.Log("宠物坐下");
                return true;
                
            case "截图":
            case "截屏":
            case "拍照":
            case "保存屏幕":
            case "截取屏幕":
            case "帮我截图":
            case "帮我截屏":
            case "截个图":
            case "拍个照":
                Debug.Log("语音命令：截图");
                return TriggerScreenshot();
                
            default:
                Debug.Log($"未知动作命令：{action}");
                return false;
        }
    }

    /// <summary>
    /// 触发截图功能
    /// </summary>
    /// <returns>是否执行成功</returns>
    private bool TriggerScreenshot()
    {
        try
        {
            // 查找截图组件
            WindowsAPICapture screenshotCapture = FindObjectOfType<WindowsAPICapture>();
            if (screenshotCapture != null)
            {
                // 调用语音触发截图方法
                screenshotCapture.TriggerScreenshotByVoice();
                Debug.Log("语音触发截图成功");
                
                // 更新状态提示
                if (statusText != null)
                {
                    statusText.text = "正在截图...";
                }
                return true;
            }
            else
            {
                Debug.LogWarning("未找到截图组件，无法执行截图");
                if (statusText != null)
                {
                    statusText.text = "截图功能不可用";
                }
                return false;
            }
        }
        catch (System.Exception ex)
        {
            Debug.LogError($"语音触发截图失败: {ex.Message}");
            if (statusText != null)
            {
                statusText.text = "截图失败";
            }
            return false;
        }
    }

    /// <summary>
    /// 发送给AI系统处理
    /// </summary>
    /// <param name="userInput">用户输入</param>
    private void SendToAISystem(string userInput)
    {
        // 如果有ChatGPT服务，发送给AI处理
        if (chatService != null)
        {
            Debug.Log($"发送给AI系统：{userInput}");
            // 这里可以调用ChatGPT API
            // chatService.SendMessage(userInput);
        }
        
        // 如果有AI管理器，通过事件系统处理
        if (aiManager != null)
        {
            // 触发语音输入事件
            // EventManager.TriggerEvent("OnVoiceInput", userInput);
        }
    }

    /// <summary>
    /// 开始语音识别
    /// </summary>
    public void StartVoiceRecognition()
    {
        if (asrComponent != null)
        {
            isListening = true;
            asrComponent.StartRecord();
            
            if (statusText != null)
            {
                statusText.text = "正在录音...";
            }
        }
    }

    /// <summary>
    /// 停止语音识别
    /// </summary>
    public void StopVoiceRecognition()
    {
        if (asrComponent != null)
        {
            isListening = false;
            asrComponent.StopRecord();
            
            if (statusText != null)
            {
                statusText.text = "识别中...";
            }
        }
    }

    /// <summary>
    /// 切换语音识别状态
    /// </summary>
    public void ToggleVoiceRecognition()
    {
        if (isListening)
        {
            StopVoiceRecognition();
        }
        else
        {
            StartVoiceRecognition();
        }
    }

    /// <summary>
    /// 设置ASR组件引用
    /// </summary>
    /// <param name="asr">ASR组件</param>
    public void SetASRComponent(XunfeiSpeechToText asr)
    {
        asrComponent = asr;
        
        // 可以在这里设置回调
        // 由于XunfeiSpeechToText的DealingTextCallback是私有的，
        // 可能需要修改该脚本添加公共事件
    }

    /// <summary>
    /// 获取最后识别的文本
    /// </summary>
    /// <returns>最后识别的文本</returns>
    public string GetLastRecognizedText()
    {
        return lastRecognizedText;
    }

    /// <summary>
    /// 清除识别历史
    /// </summary>
    public void ClearRecognitionHistory()
    {
        lastRecognizedText = "";
        if (statusText != null)
        {
            statusText.text = "准备语音识别...";
        }
    }

    private void OnDestroy()
    {
        // 清理资源
        if (asrComponent != null && isListening)
        {
            StopVoiceRecognition();
        }
    }
}
