using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using VirtualCharacter.Core;

namespace VirtualCharacter.AI
{
    /// <summary>
    /// AI管理器 - 负责AI对话引擎集成、对话管理、智能回复
    /// 支持接入第三方AI服务（ChatGPT、百度智能云、科大讯飞等）
    /// </summary>
    public class AIManager : MonoBehaviour
    {
        private static AIManager _instance;
        public static AIManager Instance => _instance;

        [Header("AI服务配置")]
        [SerializeField] private AIServiceType _currentServiceType = AIServiceType.ChatGPT;
        
        private IAIService _currentAIService;
        private ConversationHistory _conversationHistory;
        private const int MAX_HISTORY_COUNT = 20; // 保留最近20轮对话

        /// <summary>
        /// AI响应事件
        /// </summary>
        public event Action<string> OnAIResponse;
        
        /// <summary>
        /// AI请求失败事件
        /// </summary>
        public event Action<string> OnAIError;

        private void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }

            _instance = this;
            DontDestroyOnLoad(gameObject);

            Initialize();
        }

        /// <summary>
        /// 初始化AI系统
        /// </summary>
        private void Initialize()
        {
            _conversationHistory = new ConversationHistory();
            InitializeAIService();

            Debug.Log("[AIManager] AI系统初始化完成");
        }

        /// <summary>
        /// 初始化AI服务
        /// </summary>
        private void InitializeAIService()
        {
            // 根据配置选择AI服务
            switch (_currentServiceType)
            {
                case AIServiceType.ChatGPT:
                    _currentAIService = new ChatGPTService();
                    break;
                case AIServiceType.BaiduAI:
                    _currentAIService = new BaiduAIService();
                    break;
                case AIServiceType.iFlytek:
                    _currentAIService = new IFlytekService();
                    break;
                default:
                    _currentAIService = new MockAIService(); // 默认使用模拟服务
                    break;
            }

            _currentAIService.Initialize();
        }

        /// <summary>
        /// 发送文字消息给AI
        /// </summary>
        /// <param name="message">用户消息</param>
        public new void SendMessage(string message)
        {
            if (string.IsNullOrWhiteSpace(message))
            {
                Debug.LogWarning("[AIManager] 消息为空，无法发送");
                return;
            }

            // 添加到对话历史
            _conversationHistory.AddUserMessage(message);

            // 异步请求AI响应
            StartCoroutine(RequestAIResponse(message));
        }

        /// <summary>
        /// 请求AI响应（协程）
        /// </summary>
        private IEnumerator RequestAIResponse(string message)
        {
            var config = ConfigManager.Instance.AppConfig;
            float timeout = config.AIRequestTimeout;
            int maxRetries = config.AIMaxRetryCount;
            float retryDelay = config.AIRetryDelay;

            for (int attempt = 0; attempt < maxRetries; attempt++)
            {
                // 显示"正在思考"状态（如果超过3秒）
                bool isThinking = false;
                float elapsedTime = 0f;

                // 使用策略模式调用当前AI服务
                var responseTask = _currentAIService.GetResponseAsync(message, _conversationHistory);

                while (!responseTask.IsCompleted && elapsedTime < timeout)
                {
                    elapsedTime += Time.deltaTime;

                    // 超过3秒显示思考动画
                    if (!isThinking && elapsedTime > 3f)
                    {
                        isThinking = true;
                        EventManager.Instance.TriggerEvent("AI_Thinking", true);
                    }

                    yield return null;
                }

                // 关闭思考状态
                if (isThinking)
                {
                    EventManager.Instance.TriggerEvent("AI_Thinking", false);
                }

                // 检查是否超时
                if (elapsedTime >= timeout)
                {
                    Debug.LogWarning($"[AIManager] AI请求超时，尝试次数: {attempt + 1}/{maxRetries}");
                    
                    if (attempt < maxRetries - 1)
                    {
                        yield return new WaitForSeconds(retryDelay * Mathf.Pow(2, attempt)); // 指数退避
                        continue;
                    }
                    else
                    {
                        HandleAIError("网络较慢，请重试");
                        yield break;
                    }
                }

                // 获取响应结果
                if (responseTask.IsCompletedSuccessfully && !string.IsNullOrEmpty(responseTask.Result))
                {
                    string aiResponse = responseTask.Result;
                    
                    // 添加AI响应到历史
                    _conversationHistory.AddAIMessage(aiResponse);
                    
                    // 限制历史记录数量
                    _conversationHistory.TrimHistory(MAX_HISTORY_COUNT);
                    
                    // 触发响应事件
                    OnAIResponse?.Invoke(aiResponse);
                    
                    Debug.Log($"[AIManager] AI响应: {aiResponse}");
                    yield break;
                }
                else
                {
                    Debug.LogWarning($"[AIManager] AI响应失败，尝试次数: {attempt + 1}/{maxRetries}");
                    
                    if (attempt < maxRetries - 1)
                    {
                        yield return new WaitForSeconds(retryDelay);
                    }
                }
            }

            // 所有重试失败后，使用降级策略
            HandleAIError("我现在有点卡，稍后再陪你聊吧～");
        }

        /// <summary>
        /// 处理AI错误
        /// </summary>
        private void HandleAIError(string errorMessage)
        {
            OnAIError?.Invoke(errorMessage);
            Debug.LogError($"[AIManager] AI错误: {errorMessage}");
        }

        /// <summary>
        /// 清除对话历史（隐私保护）
        /// </summary>
        public void ClearConversationHistory()
        {
            _conversationHistory.Clear();
            Debug.Log("[AIManager] 对话历史已清除");
        }
    }

    /// <summary>
    /// AI服务类型枚举
    /// </summary>
    public enum AIServiceType
    {
        ChatGPT,
        BaiduAI,
        iFlytek,
        Mock
    }

    /// <summary>
    /// 对话历史记录
    /// </summary>
    [Serializable]
    public class ConversationHistory
    {
        public List<ConversationMessage> Messages = new List<ConversationMessage>();

        public void AddUserMessage(string message)
        {
            Messages.Add(new ConversationMessage
            {
                Role = "user",
                Content = message,
                Timestamp = DateTime.Now
            });
        }

        public void AddAIMessage(string message)
        {
            Messages.Add(new ConversationMessage
            {
                Role = "assistant",
                Content = message,
                Timestamp = DateTime.Now
            });
        }

        public void Clear()
        {
            Messages.Clear();
        }

        public void TrimHistory(int maxCount)
        {
            if (Messages.Count > maxCount)
            {
                Messages.RemoveRange(0, Messages.Count - maxCount);
            }
        }
    }

    /// <summary>
    /// 对话消息
    /// </summary>
    [Serializable]
    public class ConversationMessage
    {
        public string Role; // "user" 或 "assistant"
        public string Content;
        public DateTime Timestamp;
    }
}
