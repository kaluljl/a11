using UnityEngine;
using UnityEngine.UI;
using System.Collections;

/// <summary>
/// 语音识别到DeepSeek的集成脚本
/// 自动将语音识别结果发送给DeepSeek并处理回复
/// </summary>
public class VoiceToDeepSeekIntegration : MonoBehaviour
{
    [Header("组件引用")]
    [SerializeField] private XunfeiSpeechToText asrComponent;
    [SerializeField] private DeepSeekService deepSeekService;
    [SerializeField] private SimpleASRIntegration asrIntegration;
    [SerializeField] private XunfeiTextToSpeech ttsComponent;
    
    [Header("UI显示")]
    [SerializeField] private Text userInputText;
    [SerializeField] private Text aiResponseText;
    [SerializeField] private Text statusText;
    [SerializeField] private ScrollRect chatScrollRect;
    
    [Header("对话配置")]
    [SerializeField] private bool autoSendToDeepSeek = true;
    [SerializeField] private string userPrefix = "用户: ";
    [SerializeField] private string aiPrefix = "AI: ";
    
    [Header("过滤设置")]
    [SerializeField] private string[] ignoreWords = {"嗯", "啊", "呃", "那个"};
    [SerializeField] private int minTextLength = 2;
    
    [Header("TTS语音合成配置")]
    [SerializeField] private bool enableTTS = true;
    [SerializeField] private bool autoPlayAIResponse = true;
    
    [Header("聊天气泡配置")]
    [SerializeField] private ChatBubble chatBubble;
    [SerializeField] private bool enableChatBubble = true;
    [SerializeField] private Transform characterTransform;
    [SerializeField] private Vector3 bubbleOffset = new Vector3(0, 2f, 0);
    
    // TTS请求管理
    private bool isTTSPlaying = false;
    private System.Collections.Generic.Queue<string> ttsQueue = new System.Collections.Generic.Queue<string>();
    private AudioClip currentAudioClip; // 当前播放的音频片段
    private string currentTTSText; // 当前播放的文本
    
    private string chatHistory = "";
    
    private void Start()
    {
        InitializeComponents();
        SetupEventListeners();
    }
    
    /// <summary>
    /// 初始化组件
    /// </summary>
    private void InitializeComponents()
    {
        // 自动查找组件
        if (asrComponent == null)
        {
            asrComponent = FindObjectOfType<XunfeiSpeechToText>();
        }
        
        if (deepSeekService == null)
        {
            deepSeekService = FindObjectOfType<DeepSeekService>();
        }
        
        if (asrIntegration == null)
        {
            asrIntegration = FindObjectOfType<SimpleASRIntegration>();
        }
        
        if (ttsComponent == null)
        {
            ttsComponent = FindObjectOfType<XunfeiTextToSpeech>();
        }
        
        // 如果没有DeepSeek服务，自动创建
        if (deepSeekService == null)
        {
            GameObject deepSeekObj = new GameObject("DeepSeekService");
            deepSeekService = deepSeekObj.AddComponent<DeepSeekService>();
        }
        
        // 如果启用TTS但没有TTS组件，自动创建
        if (enableTTS && ttsComponent == null)
        {
            GameObject ttsObj = new GameObject("XunfeiTTSService");
            ttsComponent = ttsObj.AddComponent<XunfeiTextToSpeech>();
        }
        
        Debug.Log("VoiceToDeepSeek集成组件初始化完成");
    }
    
    /// <summary>
    /// 设置事件监听
    /// </summary>
    private void SetupEventListeners()
    {
        // ✅ 重新监听语音识别事件，但会与SimpleASRIntegration协调处理
        // SimpleASRIntegration会优先处理，我们通过SendToDeepSeek方法接收需要AI回应的命令
        if (asrIntegration != null)
        {
            Debug.Log("🔧 VoiceToDeepSeek: 监听ASR集成组件事件");
        }
        else if (asrComponent != null)
        {
            // 如果没有ASR集成组件，才直接监听ASR组件
            asrComponent.OnSpeechRecognized.AddListener(OnSpeechRecognized);
            Debug.Log("🔧 VoiceToDeepSeek: 监听ASR组件事件");
        }
        
        // 监听DeepSeek响应
        if (deepSeekService != null)
        {
            deepSeekService.OnResponseReceived.AddListener(OnDeepSeekResponse);
            deepSeekService.OnErrorOccurred.AddListener(OnDeepSeekError);
        }
    }
    
    /// <summary>
    /// 处理语音识别结果
    /// </summary>
    private void OnSpeechRecognized(string recognizedText)
    {
        if (string.IsNullOrEmpty(recognizedText))
            return;
            
        // 过滤无效输入
        if (!IsValidInput(recognizedText))
        {
            Debug.Log($"过滤无效输入: {recognizedText}");
            return;
        }
        
        Debug.Log($"语音识别结果: {recognizedText}");
        
        // 显示用户输入
        DisplayUserInput(recognizedText);
        
        // 自动发送给DeepSeek
        if (autoSendToDeepSeek && deepSeekService != null)
        {
            UpdateStatus("正在思考中...");
            
            // 显示"思考中"气泡（较长时间，会被AI回复气泡自动替换）
            Debug.Log($"💬 准备显示思考中气泡 - enableChatBubble: {enableChatBubble}, chatBubble: {chatBubble != null}, characterTransform: {characterTransform != null}");
            
            if (enableChatBubble && chatBubble != null && characterTransform != null)
            {
                chatBubble.SetPositionRelativeToCharacter(characterTransform, bubbleOffset);
                chatBubble.ShowMessage("思考中...", 10f); // 显示10秒，但会被AI回复自动中断
                Debug.Log($"💬 显示思考中气泡");
            }
            else
            {
                Debug.LogWarning($"💬 无法显示思考中气泡 - enableChatBubble: {enableChatBubble}, chatBubble: {chatBubble != null}, characterTransform: {characterTransform != null}");
            }
            
            deepSeekService.SendMessage(recognizedText);
        }
    }
    
    /// <summary>
    /// 验证输入是否有效
    /// </summary>
    private bool IsValidInput(string input)
    {
        // 检查长度
        if (input.Length < minTextLength)
            return false;
            
        // 检查是否只包含忽略词
        string trimmedInput = input.Trim();
        foreach (string ignoreWord in ignoreWords)
        {
            if (trimmedInput == ignoreWord)
                return false;
        }
        
        return true;
    }
    
    /// <summary>
    /// 显示用户输入
    /// </summary>
    private void DisplayUserInput(string userInput)
    {
        if (userInputText != null)
        {
            userInputText.text = userPrefix + userInput;
        }
        
        // 添加到聊天历史
        AddToChatHistory(userPrefix + userInput);
    }
    
    /// <summary>
    /// 处理DeepSeek响应
    /// </summary>
    private void OnDeepSeekResponse(string response)
    {
        Debug.Log($"DeepSeek回复: {response}");
        
        // 解析动作标记并触发动画
        string cleanResponse = ParseAndExecuteAction(response);
        
        // 显示AI回复（去除动作标记）
        if (aiResponseText != null)
        {
            aiResponseText.text = aiPrefix + cleanResponse;
        }
        
        // 添加到聊天历史
        AddToChatHistory(aiPrefix + cleanResponse);
        
        // 如果启用TTS，自动播放AI回复语音（TTS完成后会自动显示气泡）
        if (enableTTS && autoPlayAIResponse && ttsComponent != null)
        {
            PlayTTSWithQueue(cleanResponse);
        }
        else
        {
            // 如果没有启用TTS，使用默认时长显示气泡
            if (enableChatBubble && chatBubble != null)
            {
                ShowChatBubble(cleanResponse, 3f);
            }
            UpdateStatus("对话完成");
        }
        
        // 滚动到底部
        ScrollToBottom();
    }
    
    /// <summary>
    /// 解析AI回复中的动作标记并执行动画
    /// </summary>
    /// <param name="response">AI回复</param>
    /// <returns>去除动作标记后的文本</returns>
    private string ParseAndExecuteAction(string response)
    {
        // 检查是否包含动作标记
        if (response.Contains("[ACTION:"))
        {
            // 提取动作标记
            int startIndex = response.IndexOf("[ACTION:");
            int endIndex = response.IndexOf("]", startIndex);
            
            if (endIndex > startIndex)
            {
                string actionTag = response.Substring(startIndex + 8, endIndex - startIndex - 8);
                Debug.Log($"检测到动作标记: {actionTag}");
                
                // 执行对应的动画
                ExecuteAnimation(actionTag);
                
                // 移除动作标记，返回纯文本
                return response.Substring(endIndex + 1).Trim();
            }
        }
        
        return response;
    }
    
    /// <summary>
    /// 执行动画
    /// </summary>
    /// <param name="actionName">动作名称</param>
    private void ExecuteAnimation(string actionName)
    {
        var animator = FindObjectOfType<VirtualCharacter.Character.SimpleAnimator>();
        if (animator == null)
        {
            Debug.LogWarning("未找到SimpleAnimator组件");
            return;
        }
        
        switch (actionName)
        {
            case "Idle":
                Debug.Log("AI触发动作：站立");
                animator.PlayIdle();
                break;
            case "Walk":
                Debug.Log("AI触发动作：走路");
                animator.PlayWalk();
                break;
            case "Run":
                Debug.Log("AI触发动作：跑步");
                animator.PlayRun();
                break;
            case "Jump":
                Debug.Log("AI触发动作：跳跃");
                animator.PlayJump();
                break;
            case "Dance":
                Debug.Log("AI触发动作：跳舞");
                animator.PlayDance();
                break;
            default:
                Debug.LogWarning($"未知的动作: {actionName}");
                break;
        }
    }
    
    /// <summary>
    /// TTS语音合成完成回调
    /// </summary>
    private void OnTTSCompleted(AudioClip audioClip, string text)
    {
        UpdateStatus("语音播放中...");
        Debug.Log($"AI语音合成完成，正在播放：{text}");
        
        // 保存当前音频片段和文本
        currentAudioClip = audioClip;
        currentTTSText = text;
        
        // 播放音频
        if (ttsComponent != null && audioClip != null)
        {
            // 获取TTS组件的AudioSource并播放
            var audioSource = ttsComponent.GetComponent<AudioSource>();
            if (audioSource != null)
            {
                Debug.Log($"开始播放音频，AudioSource状态: {audioSource != null}");
                Debug.Log($"AudioClip状态: {audioClip != null}, 时长: {audioClip.length}秒");
                Debug.Log($"AudioSource.enabled: {audioSource.enabled}");
                Debug.Log($"AudioSource.volume: {audioSource.volume}");
                Debug.Log($"AudioSource.mute: {audioSource.mute}");
                Debug.Log($"AudioListener存在: {FindObjectOfType<AudioListener>() != null}");
                
                // 确保AudioSource配置正确
                audioSource.volume = 1.0f;
                audioSource.mute = false;
                audioSource.enabled = true;
                audioSource.loop = false; // 确保不循环播放
                audioSource.playOnAwake = false; // 确保不自动播放
                
                // 停止当前可能正在播放的音频
                if (audioSource.isPlaying)
                {
                    Debug.Log("停止当前正在播放的音频");
                    audioSource.Stop();
                }
                
                // 设置新的AudioClip并播放
                audioSource.clip = audioClip;
                audioSource.Play();
                
                Debug.Log($"AudioSource.isPlaying: {audioSource.isPlaying}");
                Debug.Log($"Unity主音量: {AudioListener.volume}");
                Debug.Log($"AudioClip实际样本数: {audioClip.samples}");
                
                // 启动协程，等待TTS数据接收完成后再显示气泡
                if (enableChatBubble && chatBubble != null)
                {
                    StartCoroutine(ShowBubbleAfterTTSReceived(text));
                }
            }
            else
            {
                Debug.LogError("TTS组件上没有AudioSource，无法播放音频！");
            }
        }
        
        // 可以在这里添加额外的处理逻辑
        // 比如显示播放进度、添加播放完成的回调等
        Debug.Log($"[OnTTSCompleted] 准备启动WaitForAudioComplete协程");
        StartCoroutine(WaitForAudioComplete(audioClip));
        Debug.Log($"[OnTTSCompleted] WaitForAudioComplete协程已启动");
    }
    
    /// <summary>
    /// 等待音频播放完成
    /// </summary>
    private System.Collections.IEnumerator WaitForAudioComplete(AudioClip audioClip)
    {
        Debug.Log("[播放监测] WaitForAudioComplete协程开始执行");
        
        // 获取AudioSource
        var audioSource = ttsComponent?.GetComponent<AudioSource>();
        
        if (audioSource != null)
        {
            Debug.Log($"[播放监测] 开始监测音频播放状态，AudioSource存在: {audioSource != null}");
            
            // 等待AudioSource开始播放
            float waitTime = 0f;
            while (!audioSource.isPlaying && waitTime < 1f)
            {
                yield return new WaitForSeconds(0.1f);
                waitTime += 0.1f;
                Debug.Log($"[播放监测] 等待开始播放... {waitTime}s, isPlaying: {audioSource.isPlaying}");
            }
            
            if (!audioSource.isPlaying)
            {
                Debug.LogWarning($"[播放监测] 1秒后仍未开始播放！isPlaying: {audioSource.isPlaying}");
                // 如果没有开始播放，直接结束等待
                Debug.Log("[播放监测] 音频未能开始播放，结束等待");
            }
            else
            {
                Debug.Log($"[播放监测] 音频开始播放！");
                
                // 等待播放完成（同时检测isPlaying状态和实际数据播放状态）
                float playingTime = 0f;
                XunfeiTextToSpeech xunfeiTTS = ttsComponent as XunfeiTextToSpeech;
                int emptyDataFrameCount = 0; // 连续空数据帧计数
                
                while (audioSource.isPlaying)
                {
                    yield return new WaitForSeconds(0.1f);
                    playingTime += 0.1f;
                    
                    // 每0.5秒输出一次状态
                    if (playingTime % 0.5f < 0.15f)
                    {
                        bool dataComplete = xunfeiTTS != null && xunfeiTTS.IsPlaybackComplete();
                        string playbackStatus = xunfeiTTS != null ? xunfeiTTS.GetPlaybackStatus() : "TTS组件不可用";
                        Debug.Log($"[播放监测] 正在播放... {playingTime}s, isPlaying: {audioSource.isPlaying}, 状态: {playbackStatus}");
                        
                        // 更保守的判断逻辑：
                        // 1. 数据必须已经播放完成
                        // 2. 已经播放了至少一定时间
                        // 3. 连续多次检测到完成状态
                        if (dataComplete)
                        {
                            emptyDataFrameCount++;
                            Debug.Log($"[播放监测] 检测到数据播放完成，连续次数: {emptyDataFrameCount}");
                            
                            // 只有连续3次检测到完成状态，并且播放时间超过2秒时，才停止
                            if (emptyDataFrameCount >= 3 && playingTime > 2.0f)
                            {
                                Debug.Log("[播放监测] 数据已播放完成，强制停止AudioSource");
                                audioSource.Stop();
                                break;
                            }
                        }
                        else
                        {
                            // 重置计数器
                            emptyDataFrameCount = 0;
                        }
                    }
                }
                
                Debug.Log($"[播放监测] 播放结束！总播放时间: {playingTime}s");
            }
            
            // 额外等待0.1秒确保播放完全结束
            yield return new WaitForSeconds(0.1f);
        }
        else
        {
            Debug.LogWarning("[播放监测] AudioSource不存在，等待默认时间");
            yield return new WaitForSeconds(0.5f);
        }
        
        Debug.Log("[播放监测] 音频播放完成，检查队列");
        
        // 标记TTS播放完成
        isTTSPlaying = false;
        
        // 检查队列中是否还有待播放的内容
        if (ttsQueue.Count > 0)
        {
            string nextText = ttsQueue.Dequeue();
            Debug.Log($"播放队列中的下一个文本: {nextText}");
            PlayTTSWithQueue(nextText);
        }
        else
        {
            UpdateStatus("对话完成");
        }
    }
    
    /// <summary>
    /// 等待TTS数据接收完成后显示气泡
    /// </summary>
    private IEnumerator ShowBubbleAfterTTSReceived(string text)
    {
        XunfeiTextToSpeech xunfeiTTS = ttsComponent as XunfeiTextToSpeech;
        if (xunfeiTTS == null)
        {
            Debug.LogWarning("无法获取XunfeiTextToSpeech组件");
            yield break;
        }
        
        // 等待TTS数据接收完成（最多等待10秒）
        float waitTime = 0f;
        while (!xunfeiTTS.IsReceiveComplete() && waitTime < 10f)
        {
            yield return new WaitForSeconds(0.1f);
            waitTime += 0.1f;
        }
        
        // 获取总接收样本数并计算实际音频时长
        int totalSamples = xunfeiTTS.GetTotalReceivedSamples();
        float totalDuration = totalSamples / 16000f;
        
        Debug.Log($"💬 TTS数据接收完成，总样本数: {totalSamples}, 总时长: {totalDuration}秒");
        
        // 使用总时长作为气泡显示时长 - 淡入淡出时间
        float bubbleDuration = totalDuration - 0.8f;
        bubbleDuration = Mathf.Max(bubbleDuration, 0.5f);
        
        ShowChatBubble(text, bubbleDuration);
        Debug.Log($"💬 显示气泡，时长: {bubbleDuration}秒 (总音频: {totalDuration}秒)");
    }
    
    /// <summary>
    /// 使用队列管理TTS播放
    /// </summary>
    private void PlayTTSWithQueue(string text)
    {
        if (string.IsNullOrEmpty(text)) return;
        
        if (isTTSPlaying)
        {
            // 如果正在播放，加入队列
            ttsQueue.Enqueue(text);
            Debug.Log($"TTS正在播放中，将文本加入队列: {text}");
        }
        else
        {
            // 开始播放
            isTTSPlaying = true;
            UpdateStatus("正在生成语音...");
            ttsComponent.SpeechSynthesis(text, OnTTSCompleted);
        }
    }
    
    /// <summary>
    /// 处理DeepSeek错误
    /// </summary>
    private void OnDeepSeekError(string error)
    {
        Debug.LogError($"DeepSeek错误: {error}");
        
        if (aiResponseText != null)
        {
            aiResponseText.text = "抱歉，AI服务暂时不可用";
        }
        
        UpdateStatus("AI服务错误");
    }
    
    /// <summary>
    /// 添加到聊天历史
    /// </summary>
    private void AddToChatHistory(string message)
    {
        chatHistory += message + "\n";
        
        // 限制历史长度
        if (chatHistory.Length > 5000)
        {
            int cutIndex = chatHistory.IndexOf('\n', 1000);
            if (cutIndex > 0)
            {
                chatHistory = chatHistory.Substring(cutIndex + 1);
            }
        }
    }
    
    /// <summary>
    /// 更新状态显示
    /// </summary>
    private void UpdateStatus(string status)
    {
        if (statusText != null)
        {
            statusText.text = status;
        }
    }
    
    /// <summary>
    /// 滚动到底部
    /// </summary>
    private void ScrollToBottom()
    {
        if (chatScrollRect != null)
        {
            Canvas.ForceUpdateCanvases();
            chatScrollRect.verticalNormalizedPosition = 0f;
        }
    }
    
    /// <summary>
    /// 手动发送消息给DeepSeek
    /// </summary>
    public void SendMessageToDeepSeek(string message)
    {
        if (deepSeekService != null && !string.IsNullOrEmpty(message))
        {
            UpdateStatus("正在思考中...");
            
            // 显示"思考中"气泡
            if (enableChatBubble && chatBubble != null && characterTransform != null)
            {
                chatBubble.SetPositionRelativeToCharacter(characterTransform, bubbleOffset);
                chatBubble.ShowMessage("思考中...", 10f);
                Debug.Log($"💬 显示思考中气泡");
            }
            else
            {
                Debug.LogWarning($"💬 无法显示思考中气泡 - enableChatBubble: {enableChatBubble}, chatBubble: {chatBubble != null}, characterTransform: {characterTransform != null}");
            }
            
            deepSeekService.SendMessage(message);
        }
    }
    
    /// <summary>
    /// 清除聊天历史
    /// </summary>
    public void ClearChatHistory()
    {
        chatHistory = "";
        
        if (userInputText != null)
            userInputText.text = "";
            
        if (aiResponseText != null)
            aiResponseText.text = "";
            
        // 同时清除DeepSeek的对话历史
        if (deepSeekService != null)
        {
            deepSeekService.ClearConversationHistory();
        }
            
        UpdateStatus("聊天历史已清除");
    }
    
    /// <summary>
    /// 获取聊天历史
    /// </summary>
    public string GetChatHistory()
    {
        return chatHistory;
    }
    
    /// <summary>
    /// 手动播放文本语音
    /// </summary>
    public void PlayTextToSpeech(string text)
    {
        if (enableTTS && ttsComponent != null && !string.IsNullOrEmpty(text))
        {
            UpdateStatus("正在生成语音...");
            ttsComponent.SpeechSynthesis(text, OnTTSCompleted);
        }
    }
    
    /// <summary>
    /// 停止当前语音播放
    /// </summary>
    public void StopTTS()
    {
        if (ttsComponent != null)
        {
            ttsComponent.StopPlaying();
        }
        
        // 清理TTS状态和队列
        isTTSPlaying = false;
        ttsQueue.Clear();
        UpdateStatus("语音播放已停止");
    }
    
    /// <summary>
    /// 切换TTS功能开关
    /// </summary>
    public void ToggleTTS()
    {
        enableTTS = !enableTTS;
        Debug.Log($"TTS功能已{(enableTTS ? "开启" : "关闭")}");
        UpdateStatus($"TTS功能已{(enableTTS ? "开启" : "关闭")}");
    }
    
    /// <summary>
    /// 设置TTS组件引用
    /// </summary>
    public void SetTTSComponent(XunfeiTextToSpeech tts)
    {
        ttsComponent = tts;
    }
    
    private void OnDestroy()
    {
        // 清理事件监听
        if (asrIntegration != null)
        {
            // asrIntegration.OnSpeechRecognized.RemoveListener(OnSpeechRecognized);
        }
        else if (asrComponent != null)
        {
            asrComponent.OnSpeechRecognized.RemoveListener(OnSpeechRecognized);
        }
        
        if (deepSeekService != null)
        {
            deepSeekService.OnResponseReceived.RemoveListener(OnDeepSeekResponse);
            deepSeekService.OnErrorOccurred.RemoveListener(OnDeepSeekError);
        }
    }
    
    /// <summary>
    /// 显示聊天气泡（使用默认时长）
    /// </summary>
    /// <param name="message">要显示的消息</param>
    private void ShowChatBubble(string message)
    {
        ShowChatBubble(message, 0f); // 0表示使用默认时长
    }
    
    /// <summary>
    /// 显示聊天气泡（指定时长）
    /// </summary>
    /// <param name="message">要显示的消息</param>
    /// <param name="duration">显示时长（秒），0表示使用默认时长</param>
    private void ShowChatBubble(string message, float duration)
    {
        if (chatBubble == null || string.IsNullOrEmpty(message))
            return;
            
        // 设置气泡位置（相对于角色）
        if (characterTransform != null)
        {
            chatBubble.SetPositionRelativeToCharacter(characterTransform, bubbleOffset);
        }
        
        // 显示消息（指定时长或使用默认时长）
        if (duration > 0f)
        {
            chatBubble.ShowMessage(message, duration);
            Debug.Log($"💬 显示AI回复气泡: {message}，时长: {duration}秒");
        }
        else
        {
            chatBubble.ShowMessage(message);
            Debug.Log($"💬 显示AI回复气泡: {message}（默认时长）");
        }
    }
    
    /// <summary>
    /// 显示思考状态气泡
    /// </summary>
    private void ShowThinkingBubble()
    {
        if (chatBubble == null)
            return;
            
        // 设置气泡位置（相对于角色）
        if (characterTransform != null)
        {
            chatBubble.SetPositionRelativeToCharacter(characterTransform, bubbleOffset);
        }
        
        // 显示思考动画
        chatBubble.ShowThinkingWithAnimation();
        
        Debug.Log("🤔 显示思考状态气泡");
    }
}
