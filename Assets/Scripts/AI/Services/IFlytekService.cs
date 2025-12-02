using UnityEngine;
using System.Threading.Tasks;

namespace VirtualCharacter.AI
{
    /// <summary>
    /// 科大讯飞AI服务实现
    /// </summary>
    public class IFlytekService : IAIService
    {
        private string _appId;
        private string _apiKey;

        public void Initialize()
        {
            // TODO: 从配置读取科大讯飞的AppID和API Key
            Debug.Log("[IFlytekService] 科大讯飞AI服务初始化完成");
        }

        public async Task<string> GetResponseAsync(string message, ConversationHistory history)
        {
            // TODO: 实现科大讯飞星火API调用
            await Task.Delay(1000);
            
            Debug.LogWarning("[IFlytekService] 科大讯飞API调用尚未实现，返回模拟响应");
            return $"这是科大讯飞的模拟回复：{message}";
        }

        public bool IsAvailable()
        {
            return !string.IsNullOrEmpty(_appId) && !string.IsNullOrEmpty(_apiKey);
        }
    }
}
