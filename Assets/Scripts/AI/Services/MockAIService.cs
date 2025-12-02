using UnityEngine;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace VirtualCharacter.AI
{
    /// <summary>
    /// 模拟AI服务 - 用于开发和测试阶段
    /// </summary>
    public class MockAIService : IAIService
    {
        private readonly List<string> _mockResponses = new List<string>
        {
            "你好呀！今天过得怎么样？",
            "我在这里陪着你呢～有什么想聊的吗？",
            "哈哈，你说的真有趣！",
            "嗯嗯，我明白了～",
            "要不要我给你讲个笑话？",
            "我会一直陪着你的！"
        };

        private System.Random _random;

        public void Initialize()
        {
            _random = new System.Random();
            Debug.Log("[MockAIService] 模拟AI服务初始化完成");
        }

        public async Task<string> GetResponseAsync(string message, ConversationHistory history)
        {
            // 模拟网络延迟
            await Task.Delay(_random.Next(500, 1500));

            // 随机返回一个预设回复
            int index = _random.Next(_mockResponses.Count);
            return _mockResponses[index];
        }

        public bool IsAvailable()
        {
            return true;
        }
    }
}
