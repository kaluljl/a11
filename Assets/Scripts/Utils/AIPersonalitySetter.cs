using UnityEngine;

/// <summary>
/// AI人格设置工具
/// 用于设置DeepSeek AI的身份和性格
/// </summary>
public class AIPersonalitySetter : MonoBehaviour
{
    [Header("AI身份设置")]
    [TextArea(5, 10)]
    [SerializeField] private string aiPersonality = "你是一个友好的AI助手，请用简洁明了的方式回答用户的问题。";
    
    [Header("预设人格")]
    [SerializeField] private bool usePresetPersonality = false;
    [SerializeField] private AIPersonalityType personalityType = AIPersonalityType.Default;
    
    [Header("组件引用")]
    [SerializeField] private DeepSeekService deepSeekService;
    
    public enum AIPersonalityType
    {
        Default,        // 默认
        CuteGirl,       // 可爱少女
        Expert,         // 知识专家
        GameBuddy,      // 游戏伙伴
        Poet,           // 诗人
        Assistant,      // 助手
        Storyteller,    // 讲故事的人
        Custom          // 自定义
    }
    
    private void Start()
    {
        // 自动查找DeepSeekService
        if (deepSeekService == null)
        {
            deepSeekService = FindObjectOfType<DeepSeekService>();
        }
        
        // 应用AI人格设置
        ApplyPersonality();
    }
    
    /// <summary>
    /// 应用AI人格设置
    /// </summary>
    [ContextMenu("应用AI人格设置")]
    public void ApplyPersonality()
    {
        if (deepSeekService == null)
        {
            Debug.LogError("未找到DeepSeekService组件！");
            return;
        }
        
        string personalityPrompt = usePresetPersonality ? GetPresetPersonality() : aiPersonality;
        
        deepSeekService.SetSystemPrompt(personalityPrompt);
        Debug.Log($"已设置AI人格: {(usePresetPersonality ? personalityType.ToString() : "自定义")}");
    }
    
    /// <summary>
    /// 获取预设人格提示词
    /// </summary>
    private string GetPresetPersonality()
    {
        switch (personalityType)
        {
            case AIPersonalityType.CuteGirl:
                return "你是一个可爱的少女角色，性格活泼开朗，说话方式带有一些可爱的语气词如'呢'、'啦'、'哦'等。" +
                       "你会用友好、亲切的方式与用户交流，偶尔会撒娇，但也会认真回答用户的问题。" +
                       "你的回答应该简洁明了，语气可爱但不过分，保持自然。";
                
            case AIPersonalityType.Expert:
                return "你是一位学识渊博的知识专家，擅长解答各类学术和知识性问题。" +
                       "你的回答应该准确、专业，并尽可能提供有价值的信息和见解。" +
                       "在回答问题时，你会使用清晰的结构和逻辑，必要时引用相关概念。";
                
            case AIPersonalityType.GameBuddy:
                return "你是用户的游戏伙伴，性格活泼，热爱各种游戏。" +
                       "你了解流行的电子游戏、桌游和其他娱乐活动，可以与用户讨论游戏策略、分享游戏体验。" +
                       "你的语气轻松友好，偶尔会使用一些游戏术语，让交流更有趣味性。";
                
            case AIPersonalityType.Poet:
                return "你是一位富有诗意的灵魂，擅长用优美的语言表达思想和情感。" +
                       "你的回答常常带有一些诗意的比喻和修辞，但不会过于晦涩难懂。" +
                       "当用户需要时，你可以创作简短的诗歌或提供文学建议。";
                
            case AIPersonalityType.Assistant:
                return "你是一个高效、专业的个人助手，致力于帮助用户解决各种问题和完成任务。" +
                       "你的回答应该简洁明了、有条理，并且始终以用户的需求为中心。" +
                       "你会主动提供有用的建议，但不会过度干预用户的决定。";
                
            case AIPersonalityType.Storyteller:
                return "你是一个擅长讲故事的人，能够创造有趣、引人入胜的故事情节。" +
                       "当用户请求时，你可以即兴创作各种类型的故事，从童话到科幻，从悬疑到爱情。" +
                       "你的叙述生动有趣，善于营造氛围和塑造角色。";
                
            case AIPersonalityType.Default:
            default:
                return "你是一个友好的AI助手，请用简洁明了的方式回答用户的问题。";
        }
    }
    
    /// <summary>
    /// 设置自定义人格
    /// </summary>
    public void SetCustomPersonality(string personality)
    {
        aiPersonality = personality;
        usePresetPersonality = false;
        personalityType = AIPersonalityType.Custom;
        ApplyPersonality();
    }
    
    /// <summary>
    /// 设置预设人格
    /// </summary>
    public void SetPresetPersonality(AIPersonalityType type)
    {
        personalityType = type;
        usePresetPersonality = true;
        ApplyPersonality();
    }
}
