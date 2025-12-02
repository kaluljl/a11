using UnityEngine;
using System;
using System.IO;
using System.Text;
using System.Collections;
using System.Reflection;
using UnityEngine.Networking;

/// <summary>
/// 豆包AI图片分析器 - 将截图发送给豆包AI进行分析
/// </summary>
public class DoubaoImageAnalyzer : MonoBehaviour
{
    [Header("豆包AI配置")]
    [Tooltip("豆包API端点")]
    public string apiEndpoint = "https://ark.cn-beijing.volces.com/api/v3/chat/completions";
    
    [Tooltip("豆包API密钥")]
    public string apiKey = "c1e33764-8e5f-48d6-9f8e-86547720c953";
    
    [Tooltip("豆包模型名称")]
    public string modelName = "doubao-seed-1-6-251015";
    
    [Tooltip("默认分析提示")]
    public string defaultPrompt = "我给你发了一个图片请分析图片具体内容";
    
    [Header("分析配置")]
    [Tooltip("是否显示详细日志")]
    public bool enableDebugLog = true;
    
    [Tooltip("分析完成后自动发送给DeepSeek进行语音合成")]
    public bool autoSendToDeepSeek = true;
    
    // 事件
    public static event System.Action<string> OnAnalysisComplete;
    public static event System.Action<string> OnAnalysisError;
    
    void Start()
    {
        // 监听截图完成事件
        if (FindObjectOfType<WindowsAPICapture>() != null)
        {
            UnityEngine.Debug.Log("[豆包AI] 图片分析器已启动，等待截图...");
        }
    }
    
    /// <summary>
    /// 分析指定路径的图片
    /// </summary>
    public void AnalyzeImage(string imagePath, string prompt = null)
    {
        if (string.IsNullOrEmpty(imagePath) || !File.Exists(imagePath))
        {
            UnityEngine.Debug.LogError("[豆包AI] 图片文件不存在: " + imagePath);
            OnAnalysisError?.Invoke("图片文件不存在");
            return;
        }
        
        if (string.IsNullOrEmpty(prompt))
        {
            prompt = defaultPrompt;
        }
        
        UnityEngine.Debug.Log($"[豆包AI] 开始分析图片: {imagePath}");
        StartCoroutine(UploadAndAnalyzeImage(imagePath, prompt));
    }
    
    /// <summary>
    /// 直接分析本地图片（转为base64）
    /// </summary>
    private IEnumerator UploadAndAnalyzeImage(string imagePath, string prompt)
    {
        string dataUrl = null;
        
        try
        {
            // 读取图片并转为base64
            byte[] imageBytes = File.ReadAllBytes(imagePath);
            string base64Image = Convert.ToBase64String(imageBytes);
            dataUrl = $"data:image/png;base64,{base64Image}";
            
            UnityEngine.Debug.Log("[豆包AI] 图片已转换为base64格式");
        }
        catch (Exception ex)
        {
            UnityEngine.Debug.LogError($"[豆包AI] 图片处理失败: {ex.Message}");
            OnAnalysisError?.Invoke($"图片处理失败: {ex.Message}");
            yield break;
        }
        
        // 发送给豆包AI分析
        yield return StartCoroutine(SendToDoubaoAI(dataUrl, prompt));
    }
    
    
    /// <summary>
    /// 发送图片URL给豆包AI分析
    /// </summary>
    private IEnumerator SendToDoubaoAI(string imageUrl, string prompt)
    {
        UnityWebRequest request = null;
        
        try
        {
            // 手动构建JSON（避免JsonUtility的复杂嵌套问题）
            string jsonData = $@"{{
                ""model"": ""{modelName}"",
                ""max_completion_tokens"": 65535,
                ""reasoning_effort"": ""medium"",
                ""messages"": [
                    {{
                        ""role"": ""user"",
                        ""content"": [
                            {{
                                ""type"": ""image_url"",
                                ""image_url"": {{
                                    ""url"": ""{imageUrl}""
                                }}
                            }},
                            {{
                                ""type"": ""text"",
                                ""text"": ""{prompt.Replace("\"", "\\\"")}""
                            }}
                        ]
                    }}
                ]
            }}";
            
            if (enableDebugLog)
            {
                UnityEngine.Debug.Log($"[豆包AI] 发送JSON: {jsonData}");
            }
            
            byte[] bodyRaw = Encoding.UTF8.GetBytes(jsonData);
            
            // 创建请求
            request = new UnityWebRequest(apiEndpoint, "POST");
            request.uploadHandler = new UploadHandlerRaw(bodyRaw);
            request.downloadHandler = new DownloadHandlerBuffer();
            request.SetRequestHeader("Content-Type", "application/json");
            request.SetRequestHeader("Authorization", $"Bearer {apiKey}");
            
            UnityEngine.Debug.Log("[豆包AI] 正在发送图片给豆包AI分析...");
        }
        catch (Exception ex)
        {
            UnityEngine.Debug.LogError($"[豆包AI] 请求构建失败: {ex.Message}");
            OnAnalysisError?.Invoke($"请求构建失败: {ex.Message}");
            yield break;
        }
        
        // 发送请求
        yield return request.SendWebRequest();
        
        // 处理响应
        try
        {
            if (request.result == UnityWebRequest.Result.Success)
            {
                string responseText = request.downloadHandler.text;
                UnityEngine.Debug.Log($"[豆包AI] 原始响应: {responseText}");
                
                try
                {
                    var response = JsonUtility.FromJson<DoubaoResponse>(responseText);
                    
                    if (response.choices != null && response.choices.Length > 0)
                    {
                        string analysis = response.choices[0].message.content;
                        UnityEngine.Debug.Log($"[豆包AI] 分析完成: {analysis}");
                        OnAnalysisComplete?.Invoke(analysis);
                        
                        // 如果启用了自动发送，则发送给DeepSeek进行语音合成
                        if (autoSendToDeepSeek)
                        {
                            SendToDeepSeekForTTS(analysis);
                        }
                    }
                    else
                    {
                        UnityEngine.Debug.LogError("[豆包AI] 响应格式错误");
                        OnAnalysisError?.Invoke("响应格式错误");
                    }
                }
                catch (Exception parseEx)
                {
                    UnityEngine.Debug.LogError($"[豆包AI] JSON解析失败: {parseEx.Message}");
                    OnAnalysisError?.Invoke($"JSON解析失败: {parseEx.Message}");
                }
            }
            else
            {
                UnityEngine.Debug.LogError($"[豆包AI] 请求失败: {request.error}");
                OnAnalysisError?.Invoke($"请求失败: {request.error}");
            }
        }
        catch (Exception ex)
        {
            UnityEngine.Debug.LogError($"[豆包AI] 响应处理异常: {ex.Message}");
            OnAnalysisError?.Invoke($"响应处理异常: {ex.Message}");
        }
        finally
        {
            request?.Dispose();
        }
    }
    
    /// <summary>
    /// 分析最新的截图
    /// </summary>
    public void AnalyzeLatestScreenshot(string prompt = null)
    {
        string screenshotFolder = Path.Combine(Application.dataPath, "..", "Screenshots");
        if (!Directory.Exists(screenshotFolder))
        {
            OnAnalysisError?.Invoke("截图文件夹不存在");
            return;
        }
        
        // 查找最新的截图文件
        string[] pngFiles = Directory.GetFiles(screenshotFolder, "*.png");
        if (pngFiles.Length == 0)
        {
            OnAnalysisError?.Invoke("没有找到截图文件");
            return;
        }
        
        // 按修改时间排序，获取最新的
        Array.Sort(pngFiles, (x, y) => File.GetLastWriteTime(y).CompareTo(File.GetLastWriteTime(x)));
        string latestScreenshot = pngFiles[0];
        
        UnityEngine.Debug.Log($"[豆包AI] 找到最新截图: {Path.GetFileName(latestScreenshot)}");
        AnalyzeImage(latestScreenshot, prompt);
    }
    
    /// <summary>
    /// 发送豆包分析结果给DeepSeek进行语音合成
    /// </summary>
    private void SendToDeepSeekForTTS(string doubaoAnalysis)
    {
        try
        {
            // 添加提示词
            string messageWithPrompt = $"我给你发了一个图片 {doubaoAnalysis}";
            
            UnityEngine.Debug.Log($"[豆包AI] 发送给DeepSeek: {messageWithPrompt}");
            
            // 查找VoiceToDeepSeekIntegration组件
            VoiceToDeepSeekIntegration deepSeekIntegration = FindObjectOfType<VoiceToDeepSeekIntegration>();
            if (deepSeekIntegration != null)
            {
                // 直接调用DeepSeek处理方法
                deepSeekIntegration.SendMessageToDeepSeek(messageWithPrompt);
                UnityEngine.Debug.Log("[豆包AI] 已发送给DeepSeek进行语音合成");
            }
            else
            {
                UnityEngine.Debug.LogWarning("[豆包AI] 未找到VoiceToDeepSeekIntegration组件");
                
                // 尝试查找其他可能的DeepSeek组件
                var deepSeekComponents = FindObjectsOfType<MonoBehaviour>();
                foreach (var component in deepSeekComponents)
                {
                    if (component.GetType().Name.Contains("DeepSeek") || component.GetType().Name.Contains("TTS"))
                    {
                        UnityEngine.Debug.Log($"[豆包AI] 找到相关组件: {component.GetType().Name}");
                        
                        // 尝试通过反射调用方法
                        var method = component.GetType().GetMethod("SendMessageToDeepSeek") ?? 
                                   component.GetType().GetMethod("SendMessage") ??
                                   component.GetType().GetMethod("HandleUserInput");
                        
                        if (method != null)
                        {
                            method.Invoke(component, new object[] { messageWithPrompt });
                            UnityEngine.Debug.Log($"[豆包AI] 通过{component.GetType().Name}发送成功");
                            break;
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            UnityEngine.Debug.LogError($"[豆包AI] 发送给DeepSeek失败: {ex.Message}");
        }
    }
}

// 简化的响应数据结构
[Serializable]
public class DoubaoResponse
{
    public DoubaoChoice[] choices;
}

[Serializable]
public class DoubaoChoice
{
    public DoubaoResponseMessage message;
}

[Serializable]
public class DoubaoResponseMessage
{
    public string content;
}

