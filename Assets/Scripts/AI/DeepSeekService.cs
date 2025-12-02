using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

/// <summary>
/// DeepSeek API服务
/// 处理与DeepSeek AI的对话交互
/// </summary>
public class DeepSeekService : MonoBehaviour
{
    [Header("DeepSeek API配置")]
    [SerializeField] private string apiKey = "sk-1e5ce9bf614b4b35a9a0dd918b94301a";
    [SerializeField] private string apiUrl = "https://api.deepseek.com/v1/chat/completions";
    [SerializeField] private string model = "deepseek-chat";
    
    [Header("对话配置")]
    [TextArea(3, 10)]
    [SerializeField] private string systemPrompt = @"你是虚拟角色，必须严格遵守以下规则：

【动作标记规则-必须执行】
用户说话包含这些词时，回复必须以标记开头：
跳/蹦/跳跃 → [ACTION:Jump]
跳舞/舞蹈 → [ACTION:Dance]
走/走路 → [ACTION:Walk]
跑/跑步 → [ACTION:Run]
站/站立 → [ACTION:Idle]

【回复格式-严格要求】
标记+文字，无空格无换行
示例：[ACTION:Jump]好呀！
错误：好呀！[ACTION:Jump]

回复限15字内，活泼俏皮。";
    [SerializeField] private int maxTokens = 500;
    [SerializeField] private float temperature = 0.7f;
    [SerializeField] private int historyKeepCount = 15; // 保留的对话轮数
    
    [Header("事件回调")]
    public UnityEngine.Events.UnityEvent<string> OnResponseReceived;
    public UnityEngine.Events.UnityEvent<string> OnErrorOccurred;
    
    [Header("调试信息")]
    [SerializeField] private bool enableDebugLog = true;
    
    // 对话历史存储
    private List<DeepSeekMessage> conversationHistory = new List<DeepSeekMessage>();
    
    // 人物设定相关
    private string originalSystemPrompt;
    private string personalityPrompt = "";
    
    private void Start()
    {
        // 自动修复API密钥（如果未正确配置）
        if (string.IsNullOrEmpty(apiKey) || apiKey.Contains("请填写"))
        {
            apiKey = "sk-1e5ce9bf614b4b35a9a0dd918b94301a";
            Debug.Log("已自动设置DeepSeek API密钥");
        }
        
        // 保存原始系统提示词
        originalSystemPrompt = systemPrompt;
        
        if (enableDebugLog)
        {
            Debug.Log("DeepSeek服务已启动");
            Debug.Log($"API密钥状态: {(string.IsNullOrEmpty(apiKey) ? "未配置" : "已配置")}");
        }
        
        // 初始化对话历史，添加系统提示词
        InitializeConversation();
    }
    
    /// <summary>
    /// 初始化对话
    /// </summary>
    private void InitializeConversation()
    {
        conversationHistory.Clear();
        conversationHistory.Add(new DeepSeekMessage { role = "system", content = systemPrompt });
    }
    
    /// <summary>
    /// 发送消息给DeepSeek
    /// </summary>
    /// <param name="userMessage">用户消息</param>
    public new void SendMessage(string userMessage)
    {
        if (string.IsNullOrEmpty(userMessage))
        {
            Debug.LogWarning("用户消息为空，跳过发送");
            return;
        }
        
        if (string.IsNullOrEmpty(apiKey) || apiKey.Contains("请填写"))
        {
            string error = "请先配置DeepSeek API Key";
            Debug.LogError(error);
            OnErrorOccurred?.Invoke(error);
            return;
        }
        
        StartCoroutine(SendMessageCoroutine(userMessage));
    }
    
    /// <summary>
    /// 发送消息的协程
    /// </summary>
    private IEnumerator SendMessageCoroutine(string userMessage)
    {
        if (enableDebugLog)
        {
            Debug.Log($"发送消息给DeepSeek: {userMessage}");
        }
        
        // 添加用户消息到历史记录
        conversationHistory.Add(new DeepSeekMessage { role = "user", content = userMessage });
        
        // 管理历史记录长度（保留系统提示词 + historyKeepCount轮对话）
        ManageConversationHistory();
        
        // 构建请求数据，使用完整的对话历史
        var requestData = new DeepSeekRequest
        {
            model = this.model,
            messages = conversationHistory.ToArray(),
            max_tokens = maxTokens,
            temperature = temperature
        };
        
        string jsonData = JsonUtility.ToJson(requestData);
        
        // 创建HTTP请求
        using (UnityWebRequest request = new UnityWebRequest(apiUrl, "POST"))
        {
            byte[] bodyRaw = Encoding.UTF8.GetBytes(jsonData);
            request.uploadHandler = new UploadHandlerRaw(bodyRaw);
            request.downloadHandler = new DownloadHandlerBuffer();
            
            // 设置请求头
            request.SetRequestHeader("Content-Type", "application/json");
            request.SetRequestHeader("Authorization", $"Bearer {apiKey}");
            
            // 发送请求
            yield return request.SendWebRequest();
            
            // 处理响应
            if (request.result == UnityWebRequest.Result.Success)
            {
                HandleSuccessResponse(request.downloadHandler.text);
            }
            else
            {
                HandleErrorResponse(request.error, request.downloadHandler.text);
            }
        }
    }
    
    /// <summary>
    /// 处理成功响应
    /// </summary>
    private void HandleSuccessResponse(string responseText)
    {
        try
        {
            var response = JsonUtility.FromJson<DeepSeekResponse>(responseText);
            
            if (response.choices != null && response.choices.Length > 0)
            {
                string aiResponse = response.choices[0].message.content;
                
                // 将AI回复添加到对话历史
                conversationHistory.Add(new DeepSeekMessage { role = "assistant", content = aiResponse });
                
                if (enableDebugLog)
                {
                    Debug.Log($"DeepSeek回复: {aiResponse}");
                    Debug.Log($"当前对话历史长度: {conversationHistory.Count}");
                }
                
                OnResponseReceived?.Invoke(aiResponse);
            }
            else
            {
                string error = "DeepSeek响应格式异常";
                Debug.LogError(error);
                OnErrorOccurred?.Invoke(error);
            }
        }
        catch (Exception e)
        {
            string error = $"解析DeepSeek响应失败: {e.Message}";
            Debug.LogError(error);
            OnErrorOccurred?.Invoke(error);
        }
    }
    
    /// <summary>
    /// 处理错误响应
    /// </summary>
    private void HandleErrorResponse(string error, string responseText)
    {
        string errorMessage = $"DeepSeek API请求失败: {error}";
        
        if (!string.IsNullOrEmpty(responseText))
        {
            errorMessage += $"\n响应内容: {responseText}";
        }
        
        Debug.LogError(errorMessage);
        OnErrorOccurred?.Invoke(errorMessage);
    }
    
    /// <summary>
    /// 设置API Key
    /// </summary>
    public void SetApiKey(string key)
    {
        apiKey = key;
    }
    
    /// <summary>
    /// 设置系统提示词
    /// </summary>
    public void SetSystemPrompt(string prompt)
    {
        systemPrompt = prompt;
        // 重新初始化对话，使用新的系统提示词
        InitializeConversation();
    }
    
    /// <summary>
    /// 管理对话历史长度
    /// </summary>
    private void ManageConversationHistory()
    {
        // 计算需要保留的消息数量：系统提示词(1) + 用户和AI的对话轮数(historyKeepCount * 2)
        int maxMessages = 1 + (historyKeepCount * 2);
        
        if (conversationHistory.Count > maxMessages)
        {
            // 保留系统提示词（第一条消息）
            var systemMessage = conversationHistory[0];
            
            // 保留最近的对话
            var recentMessages = conversationHistory.Skip(conversationHistory.Count - (historyKeepCount * 2)).ToList();
            
            // 重建对话历史
            conversationHistory.Clear();
            conversationHistory.Add(systemMessage);
            conversationHistory.AddRange(recentMessages);
            
            if (enableDebugLog)
            {
                Debug.Log($"对话历史已整理，当前长度: {conversationHistory.Count}");
            }
        }
    }
    
    /// <summary>
    /// 清除对话历史
    /// </summary>
    public void ClearConversationHistory()
    {
        InitializeConversation();
        if (enableDebugLog)
        {
            Debug.Log("对话历史已清除");
        }
    }
    
    /// <summary>
    /// 获取对话历史
    /// </summary>
    public List<DeepSeekMessage> GetConversationHistory()
    {
        return new List<DeepSeekMessage>(conversationHistory);
    }
    
    /// <summary>
    /// 设置历史保留条数
    /// </summary>
    public void SetHistoryKeepCount(int count)
    {
        historyKeepCount = Mathf.Max(1, count);
        ManageConversationHistory();
    }
    
    /// <summary>
    /// 更新人物设定
    /// </summary>
    /// <param name="newPersonalityPrompt">新的人物设定提示词</param>
    public void UpdatePersonalitySettings(string newPersonalityPrompt)
    {
        personalityPrompt = newPersonalityPrompt;
        
        // 重新构建系统提示词
        if (!string.IsNullOrEmpty(personalityPrompt))
        {
            // 用户设定完全替换系统提示词
            systemPrompt = personalityPrompt;
        }
        else
        {
            systemPrompt = originalSystemPrompt;
        }
        
        // 重新初始化对话历史
        InitializeConversation();
        
        if (enableDebugLog)
        {
            Debug.Log($"✅ 人物设定已更新: {personalityPrompt}");
            Debug.Log($"📝 新的系统提示词长度: {systemPrompt.Length} 字符");
        }
    }
    
    /// <summary>
    /// 获取当前人物设定
    /// </summary>
    /// <returns>当前的人物设定提示词</returns>
    public string GetCurrentPersonalitySettings()
    {
        return personalityPrompt;
    }
    
    /// <summary>
    /// 重置人物设定为默认值
    /// </summary>
    public void ResetPersonalitySettings()
    {
        personalityPrompt = "";
        systemPrompt = originalSystemPrompt;
        InitializeConversation();
        
        if (enableDebugLog)
        {
            Debug.Log("🔄 人物设定已重置为默认值");
        }
    }
}

#region 数据结构定义

[Serializable]
public class DeepSeekRequest
{
    public string model;
    public DeepSeekMessage[] messages;
    public int max_tokens;
    public float temperature;
}

[Serializable]
public class DeepSeekMessage
{
    public string role;
    public string content;
}

[Serializable]
public class DeepSeekResponse
{
    public string id;
    public string @object;
    public long created;
    public string model;
    public DeepSeekChoice[] choices;
    public DeepSeekUsage usage;
}

[Serializable]
public class DeepSeekChoice
{
    public int index;
    public DeepSeekMessage message;
    public string finish_reason;
}

[Serializable]
public class DeepSeekUsage
{
    public int prompt_tokens;
    public int completion_tokens;
    public int total_tokens;
}

#endregion
