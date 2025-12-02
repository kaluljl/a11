using System;
using System.Collections;
using System.Collections.Generic;
using System.Net.WebSockets;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Networking;

public class XunfeiTextToSpeech : MonoBehaviour
{
    #region 参数
    /// <summary>
    /// 语音合成的api地址
    /// </summary>
    [SerializeField] protected string m_PostURL = string.Empty;

    /// <summary>
    /// 计算方法调用的时间
    /// </summary>
    [SerializeField] protected System.Diagnostics.Stopwatch stopwatch = new System.Diagnostics.Stopwatch();

    /// <summary>
    /// 讯飞的AppID
    /// </summary>
    [Header("填写App ID")]
    [SerializeField] public string m_AppID = "讯飞的AppID";

    /// <summary>
    /// 讯飞的APISecret
    /// </summary>
    [Header("填写Secret Key")]
    [SerializeField] public string m_APISecret = "讯飞的APISecret";

    /// <summary>
    /// 讯飞的APIKey
    /// </summary>
    [Header("填写Api Key")]
    [SerializeField] public string m_APIKey = "讯飞的APIKey";

    /// <summary>
    /// Host请求地址
    /// </summary>
    [SerializeField] private string m_HostUrl = "tts-api.xfyun.cn";

    /// <summary>
    /// 音频编码，可选值：
    ///raw：未压缩的pcm
    ///lame：mp3(当aue= lame时需传参sfl = 1)
    ///speex-org-wb;7： 标准开源speex（for speex_wideband，即16k）数字代表指定压缩等级（默认等级为8）
    ///speex-org-nb;7： 标准开源speex（for speex_narrowband，即8k）数字代表指定压缩等级（默认等级为8）
    ///speex;7：压缩格式，压缩等级1 ~10，默认为7（8k讯飞定制speex）
    ///speex-wb;7：压缩格式，压缩等级1 ~10，默认为7（16k讯飞定制speex）
    /// </summary>
    [SerializeField] private string m_Aue = "raw";
    /// <summary>
    /// 发音人
    /// </summary>
    [Header("选择朗读的声音")]
    [SerializeField] private Speaker m_Vcn = Speaker.讯飞小露;

    /// <summary>
    /// 音量  可选值：[0-100]，默认为50
    /// </summary>
    [SerializeField] private int m_Volume = 50;

    /// <summary>
    /// 音调  可选值：[0-100]，默认为50
    /// </summary>
    [SerializeField] private int m_Pitch = 50;

    /// <summary>
    /// 语速   可选值：[0-100]，默认为50
    /// </summary>
    [SerializeField] private int m_Speed = 50;

    /// <summary>
    /// 获取用户输入内容
    /// </summary>
    [Header("UI配置")]
    [SerializeField]
    private InputField m_InputContent;

    /// <summary>
    /// 语音合成按钮
    /// </summary>
    [SerializeField]
    private Button m_SpeechSynthesisBtn;

    /// <summary>
    /// 播放声音
    /// </summary>
    [SerializeField] private AudioSource m_AudioSource;

    /// <summary>
    /// 声明一个WebSocket
    /// </summary>
    private ClientWebSocket m_WebSocket;
    /// <summary>
    /// 声明一个可以打断的操作
    /// </summary>
    private CancellationToken m_CancellationToken;
    #endregion

    #region 生命周期函数
    private void Awake()
    {
        m_PostURL = "wss://tts-api.xfyun.cn/v2/tts";
        //绑定语音合成按钮方法
        if (m_SpeechSynthesisBtn != null)
        {
            m_SpeechSynthesisBtn.onClick.AddListener(delegate
            {
                if (m_InputContent != null)
                {
                    SpeechSynthesis(m_InputContent.text, PlayVoice);
                }
            });
        }
    }
    #endregion

    #region 获取鉴权Url

    /// <summary>
    /// 获取鉴权url
    /// </summary>
    /// <returns></returns>
    private string GetUrl()
    {
        //获取时间戳
        string date = DateTime.Now.ToString("r");
        //拼接原始的signature
        string signature_origin = string.Format("host: " + m_HostUrl + "\ndate: " + date + "\nGET /v2/tts HTTP/1.1");
        //hmac-sha256算法-签名，并转换为base64编码
        string signature = Convert.ToBase64String(new HMACSHA256(Encoding.UTF8.GetBytes(m_APISecret)).ComputeHash(Encoding.UTF8.GetBytes(signature_origin)));
        //拼接原始的authorization
        string authorization_origin = string.Format("api_key=\"{0}\",algorithm=\"hmac-sha256\",headers=\"host date request-line\",signature=\"{1}\"", m_APIKey, signature);
        //转换为base64编码
        string authorization = Convert.ToBase64String(Encoding.UTF8.GetBytes(authorization_origin));
        //拼接鉴权的url
        string url = string.Format("{0}?authorization={1}&date={2}&host={3}", 
            m_PostURL, 
            UnityWebRequest.EscapeURL(authorization), 
            UnityWebRequest.EscapeURL(date), 
            UnityWebRequest.EscapeURL(m_HostUrl));

        Debug.Log($"生成的TTS URL: {url}");
        return url;
    }

    #endregion

    #region 语音合成


    /// <summary>
    /// 音频长度
    /// </summary>
    private int m_AudioLenth;
    /// <summary>
    /// 数据队列
    /// </summary>
    private Queue<float> m_AudioQueue = new Queue<float>();
    
    /// <summary>
    /// 音频数据接收完成标志
    /// </summary>
    private bool m_AudioReceiveComplete = false;

    /// <summary>
    /// 语音合成并返回合成文本
    /// </summary>
    /// <param name="_msg"> 需要合成的文本内容 </param>
    /// <param name="_callback"> 回调方法 </param>
    public void SpeechSynthesis(string _msg, Action<AudioClip, string> _callback)
    {
        int previewLen = _msg != null && _msg.Length > 50 ? 50 : (_msg?.Length ?? 0);
        string preview = _msg != null ? _msg.Substring(0, previewLen) : "null";
        Debug.Log($"[TTS] SpeechSynthesis被调用，文本长度: {_msg?.Length}, 内容预览: {preview}...");
        StartCoroutine(GetSpeech(_msg, _callback));
    }
    /// <summary>
    /// 播放音频
    /// </summary>
    /// <param name="_clip"> 音频片段 </param>
    /// <param name="_response"> 音频文本内容 </param>
    private void PlayVoice(AudioClip _clip, string _response)
    {
        Debug.Log($"开始播放音频，AudioSource状态: {m_AudioSource != null}");
        Debug.Log($"音频队列剩余样本数: {m_AudioQueue.Count}");
        
        if (m_AudioSource != null)
        {
            Debug.Log($"AudioClip状态: {_clip != null}, 时长: {(_clip != null ? _clip.length : 0)}秒");
            Debug.Log($"AudioSource.enabled: {m_AudioSource.enabled}");
            Debug.Log($"AudioSource.volume: {m_AudioSource.volume}");
            Debug.Log($"AudioSource.mute: {m_AudioSource.mute}");
            Debug.Log($"AudioListener存在: {FindObjectOfType<AudioListener>() != null}");
            
            // 确保AudioSource配置正确
            m_AudioSource.volume = 1.0f;
            m_AudioSource.mute = false;
            m_AudioSource.enabled = true;
            
            m_AudioSource.clip = _clip;
            m_AudioSource.Play();
            
            Debug.Log($"AudioSource.isPlaying: {m_AudioSource.isPlaying}");
            Debug.Log($"Unity主音量: {AudioListener.volume}");
        }
        else
        {
            Debug.LogError("AudioSource为空，无法播放音频！");
        }
    }

    /// <summary>
    /// 获取语音合成
    /// </summary>
    /// <param name="_text"></param>
    /// <param name="_callback"></param>
    /// <returns></returns>
    /// <summary>
    /// 获取实际播放状态
    /// </summary>
    /// <returns>如果没有数据或数据已播放完毕，返回true</returns>
    public bool IsPlaybackComplete()
    {
        // 只有当数据接收完成、队列为空、并且检测到连续的空数据帧时，才认为播放完成
        bool isComplete = m_AudioReceiveComplete && m_AudioQueue.Count == 0 && m_IsEmptyData;
        
        // 添加更多详细的日志
        if (isComplete)
        {
            Debug.Log($"[播放状态] 实际播放完成，已播放样本数: {m_PlayedSamples}, 接收完成: {m_AudioReceiveComplete}, 队列长度: {m_AudioQueue.Count}");
        }
        
        return isComplete;
    }
    
    /// <summary>
    /// 获取当前播放进度信息
    /// </summary>
    /// <returns>播放进度信息字符串</returns>
    public string GetPlaybackStatus()
    {
        return $"已播放样本数: {m_PlayedSamples}, 接收完成: {m_AudioReceiveComplete}, 队列长度: {m_AudioQueue.Count}, 空数据帧: {m_IsEmptyData}";
    }
    
    /// <summary>
    /// 获取实际音频时长（基于已播放的样本数）
    /// </summary>
    /// <returns>音频时长（秒）</returns>
    public float GetActualAudioDuration()
    {
        // 采样率是16000Hz，所以时长 = 样本数 / 16000
        return m_PlayedSamples / 16000f;
    }
    
    /// <summary>
    /// 获取队列中剩余音频时长的估算值
    /// </summary>
    /// <returns>估算时长（秒）</returns>
    public float GetQueueDuration()
    {
        // 队列长度 / 采样率 = 时长
        return m_AudioQueue.Count / 16000f;
    }
    
    /// <summary>
    /// 获取总接收的音频样本数
    /// </summary>
    /// <returns>总样本数</returns>
    public int GetTotalReceivedSamples()
    {
        return m_AudioLenth;
    }
    
    /// <summary>
    /// 检查数据是否接收完成
    /// </summary>
    /// <returns>是否接收完成</returns>
    public bool IsReceiveComplete()
    {
        return m_AudioReceiveComplete;
    }
    
    public IEnumerator GetSpeech(string _text, Action<AudioClip, string> _callback)
    {
        stopwatch.Restart();
        yield return null;

        // 重置计数器
        m_PlayedSamples = 0;
        m_IsEmptyData = false;
        
        if (m_WebSocket != null) { m_WebSocket.Abort(); }

        ConnectHost(_text);
        
        // 创建一个合理长度的AudioClip，不再使用固定60秒
        // 一般TTS回复不会超过30秒，设置为最大30秒，实际会根据数据动态播放
        AudioClip _audioClip = AudioClip.Create("audio", 16000 * 30, 1, 16000, true, OnAudioRead);

        Debug.Log($"等待音频数据，目标8000个样本或2秒超时");
        
        // 等待接收到足够的音频数据就开始播放（不用等待全部接收完）
        float waitTime = 0f;
        while (m_AudioQueue.Count < 8000 && waitTime < 2f && !m_AudioReceiveComplete)
        {
            yield return new WaitForSeconds(0.05f);
            waitTime += 0.05f;
            
            // 每0.5秒输出一次状态
            if (waitTime % 0.5f < 0.1f)
            {
                Debug.Log($"等待中... 队列长度: {m_AudioQueue.Count}, 等待时间: {waitTime}s, 接收完成: {m_AudioReceiveComplete}");
            }
        }

        Debug.Log($"退出等待循环！队列长度: {m_AudioQueue.Count}, 等待时间: {waitTime}s, 接收完成: {m_AudioReceiveComplete}");
        Debug.Log($"开始播放，当前队列长度: {m_AudioQueue.Count}");

        //回调（提前开始播放）
        _callback(_audioClip, _text);

        stopwatch.Stop();
        UnityEngine.Debug.Log("讯飞语音合成耗时：" + stopwatch.Elapsed.TotalSeconds);
    }
    // 记录实际播放的样本数
    private int m_PlayedSamples = 0;
    private bool m_IsEmptyData = false;
    private int m_EmptyFrameCount = 0; // 连续空帧计数
    private const int EMPTY_FRAME_THRESHOLD = 3; // 需要连续多少空帧才认为播放完成
    
    private void OnAudioRead(float[] data)
    {
        int emptyCount = 0;
        
        for (int i = 0; i < data.Length; i++)
        {
            if (m_AudioQueue.Count > 0)
            {
                data[i] = m_AudioQueue.Dequeue();
                m_PlayedSamples++;
            }
            else
            {
                data[i] = 0;
                emptyCount++;
            }
        }
        
        // 如果这一批数据全部为空，增加空帧计数
        if (emptyCount == data.Length)
        {
            m_EmptyFrameCount++;
            
            // 只有连续多个空帧才认为真正的空数据
            if (m_EmptyFrameCount >= EMPTY_FRAME_THRESHOLD)
            {
                m_IsEmptyData = true;
                Debug.Log($"[音频数据] 检测到连续{m_EmptyFrameCount}个空数据帧，已播放样本数: {m_PlayedSamples}");
            }
        }
        else
        {
            // 重置空帧计数
            m_EmptyFrameCount = 0;
            m_IsEmptyData = false;
        }
    }

    /// <summary>
    /// 连接服务器，合成语音
    /// </summary>
    private async void ConnectHost(string text)
    {
        try
        {
            Debug.Log("开始连接TTS WebSocket服务器...");
            
            // 清空之前的音频数据
            m_AudioQueue.Clear();
            m_AudioLenth = 0;
            m_AudioReceiveComplete = false;
            
            m_WebSocket = new ClientWebSocket();
            m_CancellationToken = new CancellationToken();
            Uri uri = new Uri(GetUrl());
            Debug.Log($"正在连接到: {uri}");
            await m_WebSocket.ConnectAsync(uri, m_CancellationToken);
            Debug.Log($"WebSocket连接状态: {m_WebSocket.State}");
            //编码转换
            text = Convert.ToBase64String(Encoding.UTF8.GetBytes(text));
            //发送的数据
            PostData _postData = new PostData()
            {
                common = new CommonTag(m_AppID),
                business = new BusinessTag(m_Aue, GetVoice(m_Vcn), m_Volume, m_Pitch, m_Speed),
                data = new DataTag(2, text)
            };
            //Json格式数据转换
            string _jsonData = JsonUtility.ToJson(_postData);
            Debug.Log($"发送TTS请求数据: {_jsonData}");
            //发送数据
            await m_WebSocket.SendAsync(new ArraySegment<byte>(Encoding.UTF8.GetBytes(_jsonData)), WebSocketMessageType.Binary, true, m_CancellationToken);
            Debug.Log("TTS请求已发送，等待响应...");
            StringBuilder sb = new StringBuilder();
            while (m_WebSocket.State == WebSocketState.Open)
            {
                var result = new byte[4096];
                await m_WebSocket.ReceiveAsync(new ArraySegment<byte>(result), m_CancellationToken);//接受数据
                List<byte> list = new List<byte>(result); while (list[list.Count - 1] == 0x00) list.RemoveAt(list.Count - 1);//去除空字节  
                var str = Encoding.UTF8.GetString(list.ToArray());
                sb.Append(str);
                if (str.EndsWith("}"))
                {
                    //获取返回的数据
                    string responseJson = sb.ToString();
                    Debug.Log($"收到TTS响应: {responseJson}");
                    ResponseData _responseData = JsonUtility.FromJson<ResponseData>(responseJson);
                    sb.Clear();
                    if (_responseData.code != 0)
                    {
                        //返回错误
                        Debug.LogError($"TTS服务器返回错误码: {_responseData.code}");
                        PrintErrorLog(_responseData.code);
                        m_WebSocket.Abort();
                        break;
                    }
                    //如果没数据，直接结束
                    if (_responseData.data == null)
                    {
                        Debug.LogError("返回的音频数据为空");
                        m_WebSocket.Abort();
                        break;
                    }
                    //拿到音频数据
                    float[] fs = BytesToFloat(Convert.FromBase64String(_responseData.data.audio));
                    Debug.Log($"收到音频数据: {fs.Length} 个样本");
                    
                    // 检查音频数据的范围
                    if (fs.Length > 0)
                    {
                        float min = fs[0], max = fs[0], sum = 0;
                        for (int i = 0; i < fs.Length; i++)
                        {
                            if (fs[i] < min) min = fs[i];
                            if (fs[i] > max) max = fs[i];
                            sum += Mathf.Abs(fs[i]);
                        }
                        float avg = sum / fs.Length;
                        Debug.Log($"音频数据范围: [{min:F4}, {max:F4}], 平均绝对值: {avg:F4}");
                    }
                    
                    foreach (float f in fs) m_AudioQueue.Enqueue(f);
                    m_AudioLenth += fs.Length;
                    Debug.Log($"音频队列总长度: {m_AudioQueue.Count}, 总样本数: {m_AudioLenth}");
                    if (_responseData.data.status == 2)
                    {
                        Debug.Log("TTS数据接收完成");
                        m_AudioReceiveComplete = true;
                        m_WebSocket.Abort();
                        break;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Debug.LogError("报错信息: " + ex.Message);
            m_WebSocket.Dispose();
        }
    }

    #endregion

    #region 工具方法
    /// <summary>
    /// 打印错误日志
    /// </summary>
    /// <param name="status"></param>
    private void PrintErrorLog(int status)
    {
        if (status == 10005)
        {
            Debug.LogError("appid授权失败");
            return;
        }
        if (status == 10006)
        {
            Debug.LogError("请求缺失必要参数");
            return;
        }
        if (status == 10007)
        {
            Debug.LogError("请求的参数值无效");
            return;
        }
        if (status == 10010)
        {
            Debug.LogError("引擎授权不足");
            return;
        }
        if (status == 10109)
        {
            Debug.LogError("请求文本长度非法");
            return;
        }
        if (status == 10019)
        {
            Debug.LogError("session超时");
            return;
        }
        if (status == 10101)
        {
            Debug.LogError("引擎会话已结束");
            return;
        }
        if (status == 10313)
        {
            Debug.LogError("appid不能为空");
            return;
        }
        if (status == 10317)
        {
            Debug.LogError("版本非法");
            return;
        }
        if (status == 11200)
        {
            Debug.LogError("没有权限");
            return;
        }
        if (status == 11201)
        {
            Debug.LogError("日流控超限");
            return;
        }
        if (status == 10160)
        {
            Debug.LogError("请求数据格式非法");
            return;
        }
        if (status == 10161)
        {
            Debug.LogError("base64解码失败");
            return;
        }
        if (status == 10163)
        {
            Debug.LogError("缺少必传参数，或者参数不合法，具体原因见详细的描述");
            return;
        }
        if (status == 10200)
        {
            Debug.LogError("读取数据超时");
            return;
        }
        if (status == 10222)
        {
            Debug.LogError("网络异常");
            return;
        }
    }

    /// <summary>
    /// byte[]数组转化为AudioClip可读取的float[]类型
    /// </summary>
    /// <param name="byteArray"></param>
    /// <returns></returns>
    public float[] BytesToFloat(byte[] byteArray)
    {
        float[] sounddata = new float[byteArray.Length / 2];
        for (int i = 0; i < sounddata.Length; i++)
        {
            sounddata[i] = BytesToFloat(byteArray[i * 2], byteArray[i * 2 + 1]);
        }
        return sounddata;
    }

    private float BytesToFloat(byte firstByte, byte secondByte)
    {
        //小端和大端顺序要调整
        short s;
        if (BitConverter.IsLittleEndian)
            s = (short)((secondByte << 8) | firstByte);
        else
            s = (short)((firstByte << 8) | secondByte);
        return s / 32768.0F;
    }

    #endregion

    #region 数据定义
    /// <summary>
    /// 发送的数据
    /// </summary>
    [Serializable]
    public class PostData
    {
        [SerializeField] public CommonTag common;
        [SerializeField] public BusinessTag business;
        [SerializeField] public DataTag data;
    }


    [Serializable]
    public class CommonTag
    {
        [SerializeField] public string app_id = string.Empty;
        public CommonTag(string app_id)
        {
            this.app_id = app_id;
        }
    }
    [Serializable]
    public class BusinessTag
    {
        [SerializeField] public string aue = string.Empty;
        [SerializeField] public string vcn = string.Empty;
        [SerializeField] public int volume = 50;
        [SerializeField] public int pitch = 50;
        [SerializeField] public int speed = 50;
        [SerializeField] public string tte = "UTF8";
        public BusinessTag(string aue, string vcn, int volume, int pitch, int speed)
        {
            this.aue = aue;
            this.vcn = vcn;
            this.volume = volume;
            this.pitch = pitch;
            this.speed = speed;
        }
    }

    [Serializable]
    public class DataTag
    {
        [SerializeField] public int status = 2;
        [SerializeField] public string text = string.Empty;
        public DataTag(int status, string text)
        {
            this.status = status;
            this.text = text;
        }
    }

    /// <summary>
    /// 接收的数据结构
    /// </summary>
    [Serializable]
    public class ResponseData
    {
        [SerializeField] public int code = 0;
        [SerializeField] public string message = string.Empty;
        [SerializeField] public string sid = string.Empty;
        [SerializeField] public ResponcsedataTag data;
    }
    [Serializable]
    public class ResponcsedataTag
    {
        [SerializeField] public string audio = string.Empty;
        [SerializeField] public string ced = string.Empty;
        [SerializeField] public int status = 2;
    }

    #endregion

    #region 设置项
    /// <summary>
    /// 讯飞平台的发音人列表  自定义特色发音人需自行开通和试用权限
    /// </summary>
    public enum Speaker
    {
        讯飞小燕,
        讯飞许久,
        讯飞小萍,
        讯飞小婧,
        讯飞许小宝,
        讯飞小露
    }
    /// <summary>
    /// 设置声音
    /// </summary>
    /// <param name="_speeker"></param>
    /// <returns></returns>
    private string GetVoice(Speaker _speeker)
    {
        if (_speeker == Speaker.讯飞小燕)
        {
            return "xiaoyan";
        }
        if (_speeker == Speaker.讯飞许久)
        {
            return "aisjiuxu";
        }
        if (_speeker == Speaker.讯飞小萍)
        {
            return "aisxping";
        }
        if (_speeker == Speaker.讯飞小婧)
        {
            return "aisjinger";
        }
        if (_speeker == Speaker.讯飞许小宝)
        {
            return "aisbabyxu";
        }
        if (_speeker == Speaker.讯飞小露)
        {
            return "x4_yezi";
        }
        return "xiaoyan";
    }

    /// <summary>
    /// 设置API信息
    /// </summary>
    public void SetAPIInfo(string appID, string apiKey, string apiSecret)
    {
        m_AppID = appID;
        m_APIKey = apiKey;
        m_APISecret = apiSecret;
    }

    /// <summary>
    /// 设置语音参数
    /// </summary>
    public void SetVoiceSettings(Speaker speaker, int volume, int pitch, int speed)
    {
        m_Vcn = speaker;
        m_Volume = Mathf.Clamp(volume, 0, 100);
        m_Pitch = Mathf.Clamp(pitch, 0, 100);
        m_Speed = Mathf.Clamp(speed, 0, 100);
    }

    /// <summary>
    /// 停止播放
    /// </summary>
    public void StopPlaying()
    {
        if (m_AudioSource != null && m_AudioSource.isPlaying)
        {
            m_AudioSource.Stop();
        }
        
        // 停止WebSocket连接
        if (m_WebSocket != null && m_WebSocket.State == WebSocketState.Open)
        {
            m_WebSocket.Abort();
        }
        
        // 清空音频队列
        m_AudioQueue.Clear();
        m_AudioLenth = 0;
    }
    #endregion
}
