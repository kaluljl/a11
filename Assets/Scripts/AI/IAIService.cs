using System.Threading.Tasks;

namespace VirtualCharacter.AI
{
    /// <summary>
    /// AI服务接口 - 使用策略模式适配不同的AI服务提供商
    /// 便于切换ChatGPT、百度智能云、科大讯飞等不同AI引擎
    /// </summary>
    public interface IAIService
    {
        /// <summary>
        /// 初始化AI服务
        /// </summary>
        void Initialize();

        /// <summary>
        /// 异步获取AI响应
        /// </summary>
        /// <param name="message">用户消息</param>
        /// <param name="history">对话历史</param>
        /// <returns>AI响应内容</returns>
        Task<string> GetResponseAsync(string message, ConversationHistory history);

        /// <summary>
        /// 检查服务是否可用
        /// </summary>
        bool IsAvailable();
    }
}
