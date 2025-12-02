using UnityEngine;
using System.Threading.Tasks;

namespace VirtualCharacter.AI
{
    /// <summary>
    /// ChatGPT AI服务实现
    /// </summary>
    public class ChatGPTService : IAIService
    {
        private string _apiKey;
#pragma warning disable CS0414 // 变量已赋值但从未使用过它的值
        private string _apiEndpoint = "https://api.openai.com/v1/chat/completions";
#pragma warning restore CS0414

        public void Initialize()
        {
            // TODO: 从配置文件或环境变量读取API Key
            // 注意：遵循安全要求，不能硬编码API Key
            _apiKey = "YOUR_API_KEY_HERE"; // 需要从安全配置读取
            
            Debug.Log("[ChatGPTService] ChatGPT服务初始化完成");
        }

        public async Task<string> GetResponseAsync(string message, ConversationHistory history)
        {
            // TODO: 实现ChatGPT API调用
            // 1. 构建请求payload（包含历史对话）
            // 2. 发送HTTP POST请求到ChatGPT API
            // 3. 解析JSON响应
            // 4. 返回AI生成的文本

            await Task.Delay(1000); // 模拟网络延迟
            
            Debug.LogWarning("[ChatGPTService] ChatGPT API调用尚未实现，返回模拟响应");
            return $"这是ChatGPT的模拟回复：{message}";
        }

        public bool IsAvailable()
        {
            return !string.IsNullOrEmpty(_apiKey);
        }
    }
}
