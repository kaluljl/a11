using UnityEngine;
using UnityEngine.UI;
using System.Collections;

/// <summary>
/// 聊天气泡框组件
/// 用于显示AI语音输出的文字内容
/// </summary>
public class ChatBubble : MonoBehaviour
{
    [Header("UI组件引用")]
    public Text chatText;                    // 聊天文本
    public Image bubbleBackground;           // 气泡背景
    public CanvasGroup canvasGroup;          // 用于透明度控制
    
    [Header("气泡设置")]
    public float displayDuration = 3f;       // 显示持续时间
    public float fadeInDuration = 0.3f;      // 淡入时间
    public float fadeOutDuration = 0.5f;     // 淡出时间
    public Vector2 padding = new Vector2(20f, 10f); // 文本边距
    public float maxWidth = 300f;            // 最大宽度
    
    [Header("气泡样式")]
    public Color bubbleColor = new Color(0.2f, 0.2f, 0.2f, 0.9f); // 气泡颜色
    public Color textColor = Color.white;     // 文字颜色
    public int fontSize = 14;                 // 字体大小
    
    private Coroutine displayCoroutine;
    private RectTransform rectTransform;
    
    void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        InitializeComponents();
    }
    
    /// <summary>
    /// 初始化UI组件
    /// </summary>
    void InitializeComponents()
    {
        // 如果没有手动赋值，尝试自动获取组件
        if (canvasGroup == null)
            canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup == null)
            canvasGroup = gameObject.AddComponent<CanvasGroup>();
            
        if (bubbleBackground == null)
            bubbleBackground = GetComponent<Image>();
            
        if (chatText == null)
            chatText = GetComponentInChildren<Text>();
            
        // 设置初始样式
        if (bubbleBackground != null)
            bubbleBackground.color = bubbleColor;
            
        if (chatText != null)
        {
            chatText.color = textColor;
            chatText.fontSize = fontSize;
            chatText.alignment = TextAnchor.MiddleCenter;
        }
        
        // 初始隐藏（只设置透明度，不隐藏GameObject以避免协程问题）
        canvasGroup.alpha = 0f;
    }
    
    /// <summary>
    /// 显示聊天气泡（使用默认显示时长）
    /// </summary>
    /// <param name="message">要显示的消息</param>
    public void ShowMessage(string message)
    {
        ShowMessage(message, displayDuration);
    }
    
    /// <summary>
    /// 显示聊天气泡（指定显示时长）
    /// </summary>
    /// <param name="message">要显示的消息</param>
    /// <param name="duration">显示持续时间（秒）</param>
    public void ShowMessage(string message, float duration)
    {
        if (string.IsNullOrEmpty(message))
            return;
            
        // 停止之前的显示协程
        if (displayCoroutine != null)
        {
            StopCoroutine(displayCoroutine);
        }
        
        // 设置文本内容
        if (chatText != null)
        {
            chatText.text = message;
        }
        
        // 调整气泡大小
        AdjustBubbleSize();
        
        // 开始显示协程（使用指定的时长）
        displayCoroutine = StartCoroutine(DisplayBubbleCoroutine(duration));
        
        Debug.Log($"💬 显示聊天气泡: {message}，显示时长: {duration}秒");
    }
    
    /// <summary>
    /// 调整气泡大小以适应文本
    /// </summary>
    void AdjustBubbleSize()
    {
        if (chatText == null || rectTransform == null)
            return;
            
        // 计算文本所需的大小
        Vector2 textSize = chatText.preferredWidth > maxWidth ? 
            new Vector2(maxWidth, chatText.preferredHeight) : 
            new Vector2(chatText.preferredWidth, chatText.preferredHeight);
            
        // 设置文本的RectTransform
        RectTransform textRect = chatText.GetComponent<RectTransform>();
        if (textRect != null)
        {
            textRect.sizeDelta = textSize;
        }
        
        // 设置气泡大小（文本大小 + 边距）
        Vector2 bubbleSize = new Vector2(
            textSize.x + padding.x * 2,
            textSize.y + padding.y * 2
        );
        
        rectTransform.sizeDelta = bubbleSize;
        
        Debug.Log($"📐 气泡大小调整为: {bubbleSize}");
    }
    
    /// <summary>
    /// 显示气泡的协程（使用指定时长）
    /// </summary>
    /// <param name="duration">显示持续时间</param>
    IEnumerator DisplayBubbleCoroutine(float duration)
    {
        gameObject.SetActive(true);
        
        // 淡入动画
        yield return StartCoroutine(FadeIn());
        
        // 显示持续时间（使用传入的时长）
        yield return new WaitForSeconds(duration);
        
        // 淡出动画
        yield return StartCoroutine(FadeOut());
        
        // 隐藏气泡（只设置透明度，保持GameObject激活）
        canvasGroup.alpha = 0f;
        displayCoroutine = null;
    }
    
    /// <summary>
    /// 淡入动画
    /// </summary>
    IEnumerator FadeIn()
    {
        float elapsedTime = 0f;
        
        while (elapsedTime < fadeInDuration)
        {
            elapsedTime += Time.deltaTime;
            float alpha = Mathf.Clamp01(elapsedTime / fadeInDuration);
            canvasGroup.alpha = alpha;
            yield return null;
        }
        
        canvasGroup.alpha = 1f;
    }
    
    /// <summary>
    /// 淡出动画
    /// </summary>
    IEnumerator FadeOut()
    {
        float elapsedTime = 0f;
        
        while (elapsedTime < fadeOutDuration)
        {
            elapsedTime += Time.deltaTime;
            float alpha = Mathf.Clamp01(1f - (elapsedTime / fadeOutDuration));
            canvasGroup.alpha = alpha;
            yield return null;
        }
        
        canvasGroup.alpha = 0f;
    }
    
    /// <summary>
    /// 立即隐藏气泡
    /// </summary>
    public void HideImmediately()
    {
        if (displayCoroutine != null)
        {
            StopCoroutine(displayCoroutine);
            displayCoroutine = null;
        }
        
        canvasGroup.alpha = 0f;
        
        Debug.Log("💬 立即隐藏聊天气泡");
    }
    
    /// <summary>
    /// 显示思考状态
    /// </summary>
    public void ShowThinkingStatus()
    {
        ShowMessage("🤔 正在思考中...");
        Debug.Log("🤔 显示思考状态");
    }
    
    /// <summary>
    /// 显示思考状态（带动画点点点效果）
    /// </summary>
    public void ShowThinkingWithAnimation()
    {
        // 确保GameObject处于激活状态
        gameObject.SetActive(true);
        
        if (displayCoroutine != null)
        {
            StopCoroutine(displayCoroutine);
        }
        
        displayCoroutine = StartCoroutine(ThinkingAnimationCoroutine());
        Debug.Log("🤔 开始思考动画");
    }
    
    /// <summary>
    /// 思考动画协程（点点点效果）
    /// </summary>
    private IEnumerator ThinkingAnimationCoroutine()
    {
        gameObject.SetActive(true);
        
        string[] thinkingTexts = {
            "🤔 正在思考中",
            "🤔 正在思考中.",
            "🤔 正在思考中..",
            "🤔 正在思考中..."
        };
        
        int textIndex = 0;
        
        // 淡入
        yield return StartCoroutine(FadeIn());
        
        // 循环显示思考动画，直到被其他消息打断
        while (true)
        {
            if (chatText != null)
            {
                chatText.text = thinkingTexts[textIndex];
                AdjustBubbleSize();
            }
            
            textIndex = (textIndex + 1) % thinkingTexts.Length;
            yield return new WaitForSeconds(0.5f);
        }
    }
    
    /// <summary>
    /// 设置气泡位置
    /// </summary>
    /// <param name="position">世界坐标位置</param>
    public void SetPosition(Vector3 position)
    {
        transform.position = position;
    }
    
    /// <summary>
    /// 设置气泡位置（相对于角色）
    /// </summary>
    /// <param name="characterTransform">角色Transform</param>
    /// <param name="offset">偏移量</param>
    public void SetPositionRelativeToCharacter(Transform characterTransform, Vector3 offset)
    {
        if (characterTransform != null)
        {
            Vector3 worldPosition = characterTransform.position + offset;
            Vector3 screenPosition = Camera.main.WorldToScreenPoint(worldPosition);
            transform.position = screenPosition;
        }
    }
}