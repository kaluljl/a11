using UnityEngine;
using System.Threading.Tasks;

namespace VirtualCharacter.AI
{
    /// <summary>
    /// 百度智能云AI服务实现
    /// </summary>
    public class BaiduAIService : IAIService
    {
        private string _apiKey;
        private string _secretKey;

        public void Initialize()
        {
            // TODO: 从配置读取百度AI的API Key和Secret Key
            Debug.Log("[BaiduAIService] 百度AI服务初始化完成");
        }

        public async Task<string> GetResponseAsync(string message, ConversationHistory history)
        {
            // TODO: 实现百度文心一言API调用
            await Task.Delay(1000);
            
            Debug.LogWarning("[BaiduAIService] 百度AI API调用尚未实现，返回模拟响应");
            return $"这是百度AI的模拟回复：{message}";
        }

        public bool IsAvailable()
        {
            return !string.IsNullOrEmpty(_apiKey) && !string.IsNullOrEmpty(_secretKey);
        }
    }
}
