using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 简化版ASR语音识别集成脚本
/// 避免类型依赖，专注于语音识别功能
/// </summary>
public class SimpleASRIntegration : MonoBehaviour
{
    [Header("ASR组件引用")]
    [SerializeField] private XunfeiSpeechToText asrComponent;
    
    [Header("UI配置")]
    [SerializeField] private Button voiceButton;
    [SerializeField] private Text statusText;
    [SerializeField] private bool showUIOnTransparentWindow = true;
    
    [Header("语音命令配置")]
    [SerializeField] private bool enableVoiceCommands = true;
    [SerializeField] private string[] wakeUpWords = {"小助手", "宠物", "你好"};
    [SerializeField] private string[] actionCommands = {"站立", "走路", "跑步", "跳跃", "跳一下", "蹦", "舞蹈", "跳舞", "跳个舞", "挥手", "转圈", "坐下"};
    [SerializeField] private string[] screenshotCommands = {"截图", "截屏", "拍照", "保存屏幕", "截取屏幕", "帮我截图", "帮我截屏", "截个图", "拍个照"};
    
    [Header("动画控制")]
    [SerializeField] private VirtualCharacter.Character.SimpleAnimator animator;
    
    [Header("应用启动器")]
    [SerializeField] private VoiceAppLauncher appLauncher;
    
    [Header("事件回调")]
    public UnityEngine.Events.UnityEvent<string> OnSpeechRecognized;
    public UnityEngine.Events.UnityEvent<string> OnVoiceCommand;
    public UnityEngine.Events.UnityEvent OnWakeUpDetected;
    
    private bool isListening = false;
    private string lastRecognizedText = "";

    private void Start()
    {
        // 强制重置actionCommands数组
        ResetActionCommands();
        
        InitializeASRIntegration();
        
        // 调试：显示当前的命令数组内容
        Debug.Log("=== 📱 动作命令数组内容 ===");
        for (int i = 0; i < actionCommands.Length; i++)
        {
            Debug.Log($"actionCommands[{i}]: '{actionCommands[i]}'");
        }
        Debug.Log("=== 动作命令数组结束 ===");
        
        Debug.Log("=== 📸 截图命令数组内容 ===");
        for (int i = 0; i < screenshotCommands.Length; i++)
        {
            Debug.Log($"screenshotCommands[{i}]: '{screenshotCommands[i]}'");
        }
        Debug.Log("=== 截图命令数组结束 ===");
        
        // 自动查找应用启动器
        if (appLauncher == null)
        {
            appLauncher = FindObjectOfType<VoiceAppLauncher>();
            if (appLauncher != null)
            {
                Debug.Log("[ASR] 已找到应用启动器组件");
            }
        }
    }
    
    /// <summary>
    /// 强制重置命令数组
    /// </summary>
    private void ResetActionCommands()
    {
        // 设置动作命令（仅包含实际可用的动画）
        actionCommands = new string[]
        {
            // 站立/待机动作
            "站立", "待机", "停止", "站好",
            // 走路动作
            "走路", "走", "行走", "移动",
            // 跑步动作  
            "跑步", "跑", "快跑", "奔跑",
            // 跳跃动作
            "跳跃", "跳", "跳一下", "蹦", "蹦跳",
            // 跳舞动作
            "跳舞", "舞蹈", "跳个舞", "来个舞蹈", "表演舞蹈"
        };
        
        // 设置截图命令（独立的截图功能）
        screenshotCommands = new string[]
        {
            "截图", "截屏", "拍照", "保存屏幕", "截取屏幕",
            "帮我截图", "帮我截屏", "截个图", "拍个照"
        };
        
        Debug.Log("✅ 动作命令和截图命令已分别重置");
        Debug.Log($"📱 动作命令数量: {actionCommands.Length} (站立/走路/跑步/跳跃/跳舞)");
        Debug.Log($"📸 截图命令数量: {screenshotCommands.Length}");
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
        
        // 查找动画控制器
        if (animator == null)
        {
            animator = FindObjectOfType<VirtualCharacter.Character.SimpleAnimator>();
        }
        
        // 监听ASR组件的语音识别事件
        if (asrComponent != null)
        {
            asrComponent.OnSpeechRecognized.AddListener(OnSpeechRecognizedCallback);
        }
        
        // 设置UI位置（适配透明窗口）
        if (showUIOnTransparentWindow && voiceButton != null)
        {
            SetupTransparentWindowUI();
        }
        
        Debug.Log("SimpleASRIntegration初始化完成");
        if (animator != null)
        {
            Debug.Log("已找到动画控制器，语音可以控制动画");
        }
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
    public void OnSpeechRecognizedCallback(string recognizedText)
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
        
        // 触发事件
        OnSpeechRecognized?.Invoke(recognizedText);
        
        // 处理语音命令
        if (enableVoiceCommands)
        {
            string commandResult = ProcessVoiceCommandWithResult(recognizedText);
            
            // 根据命令处理结果决定是否发送给DeepSeek
            if (commandResult == "screenshot_success")
            {
                // 截图成功，不发送给DeepSeek
                Debug.Log("📸 截图命令成功，不发送给DeepSeek");
            }
            else if (commandResult == "app_launch_success")
            {
                // 应用启动成功，发送给DeepSeek让AI回应
                Debug.Log("🚀 应用启动成功，发送给DeepSeek让AI回应");
                SendToDeepSeek(recognizedText);
            }
            else if (commandResult == "action_success")
            {
                // 动作命令成功，仍然发送给DeepSeek让AI回应
                Debug.Log("📱 动作命令成功，发送给DeepSeek让AI回应");
                SendToDeepSeek(recognizedText);
            }
            else
            {
                // 命令未处理或失败，发送给DeepSeek
                SendToDeepSeek(recognizedText);
            }
        }
        else
        {
            // 如果禁用了语音命令，直接发送给DeepSeek
            SendToDeepSeek(recognizedText);
        }
    }

    /// <summary>
    /// 处理语音命令并返回详细结果
    /// </summary>
    /// <param name="command">语音命令</param>
    /// <returns>处理结果：screenshot_success, action_success, failed</returns>
    private string ProcessVoiceCommandWithResult(string command)
    {
        // 去除所有标点符号，便于匹配
        string cleanCommand = command.Replace("。", "").Replace("，", "").Replace("！", "").Replace("？", "")
                                     .Replace("、", "").Replace("；", "").Replace("：", "").Replace("\"", "")
                                     .Replace("'", "").Replace(".", "").Replace(",", "")
                                     .Replace("!", "").Replace("?", "").Trim();
        
        // 检查唤醒词
        bool isWakeUpCommand = false;
        foreach (string wakeUpWord in wakeUpWords)
        {
            if (cleanCommand.Contains(wakeUpWord))
            {
                isWakeUpCommand = true;
                break;
            }
        }
        
        if (isWakeUpCommand)
        {
            Debug.Log("检测到唤醒词");
            TriggerWakeUpResponse();
            OnWakeUpDetected?.Invoke();
            return "wakeup_success";
        }
        
        Debug.Log($"清理后的命令: '{cleanCommand}'");
        
        // 首先检查截图命令
        Debug.Log($"📸 检查截图命令，数组长度: {screenshotCommands.Length}");
        for (int i = 0; i < screenshotCommands.Length; i++)
        {
            string screenshotCmd = screenshotCommands[i];
            bool contains = cleanCommand.Contains(screenshotCmd);
            Debug.Log($"[截图{i}] 检查命令匹配: '{cleanCommand}' 是否包含 '{screenshotCmd}' = {contains}");
            
            if (contains)
            {
                Debug.Log($"📸 检测到截图命令：{screenshotCmd}");
                
                // 执行截图功能
                bool screenshotExecuted = TriggerScreenshot();
                
                if (screenshotExecuted)
                {
                    OnVoiceCommand?.Invoke(screenshotCmd);
                    return "screenshot_success"; // 截图成功
                }
                else
                {
                    Debug.Log($"❌ 截图命令 {screenshotCmd} 执行失败，将发送给AI处理");
                    return "failed";
                }
            }
        }
        
        // 然后检查动作命令
        Debug.Log($"📱 检查动作命令，数组长度: {actionCommands.Length}");
        for (int i = 0; i < actionCommands.Length; i++)
        {
            string actionCmd = actionCommands[i];
            bool contains = cleanCommand.Contains(actionCmd);
            Debug.Log($"[动作{i}] 检查命令匹配: '{cleanCommand}' 是否包含 '{actionCmd}' = {contains}");
            
            if (contains)
            {
                Debug.Log($"📱 检测到动作命令：{actionCmd}");
                
                // 尝试执行动作命令
                bool commandExecuted = ExecuteActionCommand(actionCmd);
                
                if (commandExecuted)
                {
                    Debug.Log($"📱 动作命令 {actionCmd} 执行成功，同时发送给AI回应");
                    OnVoiceCommand?.Invoke(actionCmd);
                    return "action_success"; // 动作成功
                }
                else
                {
                    Debug.Log($"❌ 动作命令 {actionCmd} 执行失败，将发送给AI处理");
                    return "failed";
                }
            }
        }
        
        // 检查应用启动命令
        if (appLauncher != null)
        {
            Debug.Log($"🚀 检查应用启动命令");
            bool appLaunched = appLauncher.TryLaunchApp(cleanCommand);
            
            if (appLaunched)
            {
                Debug.Log($"🚀 应用启动成功");
                OnVoiceCommand?.Invoke("应用启动");
                return "app_launch_success";
            }
        }
        
        // 没有匹配到任何命令
        return "failed";
    }
    
    /// <summary>
    /// 处理语音命令
    /// </summary>
    /// <param name="command">语音命令</param>
    /// <returns>是否成功处理</returns>
    private bool ProcessVoiceCommand(string command)
    {
        // 去除所有标点符号，便于匹配
        string cleanCommand = command.Replace("。", "").Replace("，", "").Replace("！", "").Replace("？", "")
                                     .Replace("、", "").Replace("；", "").Replace("：", "").Replace("\"", "")
                                     .Replace("'", "").Replace(".", "").Replace(",", "")
                                     .Replace("!", "").Replace("?", "").Trim();
        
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
            OnWakeUpDetected?.Invoke();
            return true;
        }
        
        Debug.Log($"清理后的命令: '{cleanCommand}'");
        
        // 首先检查截图命令
        Debug.Log($"📸 检查截图命令，数组长度: {screenshotCommands.Length}");
        for (int i = 0; i < screenshotCommands.Length; i++)
        {
            string screenshotCmd = screenshotCommands[i];
            bool contains = cleanCommand.Contains(screenshotCmd);
            Debug.Log($"[截图{i}] 检查命令匹配: '{cleanCommand}' 是否包含 '{screenshotCmd}' = {contains}");
            
            if (contains)
            {
                Debug.Log($"📸 检测到截图命令：{screenshotCmd}");
                
                // 执行截图功能
                bool screenshotExecuted = TriggerScreenshot();
                
                if (screenshotExecuted)
                {
                    OnVoiceCommand?.Invoke(screenshotCmd);
                    return true;
                }
                else
                {
                    Debug.Log($"❌ 截图命令 {screenshotCmd} 执行失败，将发送给AI处理");
                    return false;
                }
            }
        }
        
        // 然后检查动作命令
        Debug.Log($"📱 检查动作命令，数组长度: {actionCommands.Length}");
        for (int i = 0; i < actionCommands.Length; i++)
        {
            string actionCmd = actionCommands[i];
            bool contains = cleanCommand.Contains(actionCmd);
            Debug.Log($"[动作{i}] 检查命令匹配: '{cleanCommand}' 是否包含 '{actionCmd}' = {contains}");
            
            if (contains)
            {
                Debug.Log($"📱 检测到动作命令：{actionCmd}");
                
                // 尝试执行动作命令
                bool commandExecuted = ExecuteActionCommand(actionCmd);
                
                if (commandExecuted)
                {
                    Debug.Log($"📱 动作命令 {actionCmd} 执行成功，同时发送给AI回应");
                    OnVoiceCommand?.Invoke(actionCmd);
                    // ✅ 动作命令成功后仍然发送给DeepSeek，让AI可以回应
                    return false; // 返回false让命令继续发送给DeepSeek
                }
                else
                {
                    Debug.Log($"❌ 动作命令 {actionCmd} 执行失败，将发送给AI处理");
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
            // 站立/待机动作
            case "站立":
            case "待机":
            case "停止":
            case "站好":
                if (animator == null)
                {
                    Debug.LogWarning("未找到动画控制器，无法执行站立");
                    return false;
                }
                Debug.Log("语音命令：站立/待机");
                animator.PlayIdle();
                return true;
                
            // 走路动作
            case "走路":
            case "走":
            case "行走":
            case "移动":
                if (animator == null)
                {
                    Debug.LogWarning("未找到动画控制器，无法执行走路");
                    return false;
                }
                Debug.Log("语音命令：走路");
                animator.PlayWalk();
                return true;
                
            // 跑步动作
            case "跑步":
            case "跑":
            case "快跑":
            case "奔跑":
                if (animator == null)
                {
                    Debug.LogWarning("未找到动画控制器，无法执行跑步");
                    return false;
                }
                Debug.Log("语音命令：跑步");
                animator.PlayRun();
                return true;
                
            // 跳跃动作
            case "跳跃":
            case "跳":
            case "跳一下":
            case "蹦":
            case "蹦跳":
                if (animator == null)
                {
                    Debug.LogWarning("未找到动画控制器，无法执行跳跃");
                    return false;
                }
                Debug.Log("语音命令：跳跃");
                animator.PlayJump();
                return true;
                
            // 跳舞动作
            case "舞蹈":
            case "跳舞":
            case "跳个舞":
            case "来个舞蹈":
            case "表演舞蹈":
                if (animator == null)
                {
                    Debug.LogWarning("未找到动画控制器，无法执行跳舞");
                    return false;
                }
                Debug.Log("语音命令：跳舞");
                animator.PlayDance();
                return true;
                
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
    /// 发送消息给DeepSeek处理
    /// </summary>
    /// <param name="message">用户消息</param>
    private void SendToDeepSeek(string message)
    {
        try
        {
            // 查找VoiceToDeepSeekIntegration组件
            VoiceToDeepSeekIntegration deepSeekIntegration = FindObjectOfType<VoiceToDeepSeekIntegration>();
            if (deepSeekIntegration != null)
            {
                Debug.Log($"发送给DeepSeek: {message}");
                deepSeekIntegration.SendMessageToDeepSeek(message);
                
                // 更新状态提示
                if (statusText != null)
                {
                    statusText.text = "AI正在思考...";
                }
            }
            else
            {
                Debug.LogWarning("未找到DeepSeek集成组件");
                if (statusText != null)
                {
                    statusText.text = "AI服务不可用";
                }
            }
        }
        catch (System.Exception ex)
        {
            Debug.LogError($"发送给DeepSeek失败: {ex.Message}");
            if (statusText != null)
            {
                statusText.text = "AI服务异常";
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
        // 如果之前有组件，先移除监听
        if (asrComponent != null)
        {
            asrComponent.OnSpeechRecognized.RemoveListener(OnSpeechRecognizedCallback);
        }
        
        asrComponent = asr;
        
        // 为新组件添加监听
        if (asrComponent != null)
        {
            asrComponent.OnSpeechRecognized.AddListener(OnSpeechRecognizedCallback);
        }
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
        if (asrComponent != null)
        {
            if (isListening)
            {
                StopVoiceRecognition();
            }
            // 移除事件监听
            asrComponent.OnSpeechRecognized.RemoveListener(OnSpeechRecognizedCallback);
        }
    }
}
