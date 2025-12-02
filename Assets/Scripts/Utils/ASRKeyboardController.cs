using UnityEngine;

/// <summary>
/// ASR键盘控制器
/// 通过键盘按键控制语音识别
/// </summary>
public class ASRKeyboardController : MonoBehaviour
{
    [Header("控制设置")]
    [SerializeField] private KeyCode recordKey = KeyCode.Space; // 使用空格键进行语音识别
    
    [Header("组件引用")]
    [SerializeField] private XunfeiSpeechToText asrComponent;
    [SerializeField] private SimpleASRIntegration integration;
    
    private bool isRecording = false;

    private void Start()
    {
        // 自动查找ASR组件
        if (asrComponent == null)
        {
            asrComponent = FindObjectOfType<XunfeiSpeechToText>();
        }
        
        if (integration == null)
        {
            integration = FindObjectOfType<SimpleASRIntegration>();
        }
        
        Debug.Log($"ASR键盘控制器已启动！");
        Debug.Log($"按住 {recordKey} 键进行语音识别");
    }

    private void Update()
    {
        // 检查空格键按下
        if (Input.GetKeyDown(recordKey))
        {
            StartRecording();
        }
        
        // 检查空格键松开
        if (Input.GetKeyUp(recordKey))
        {
            StopRecording();
        }
    }

    private void StartRecording()
    {
        if (isRecording) return;
        
        isRecording = true;
        Debug.Log("开始语音录制...");
        
        // 通过ASR组件开始录音
        if (asrComponent != null)
        {
            asrComponent.StartRecord();
        }
        else if (integration != null)
        {
            integration.StartVoiceRecognition();
        }
    }

    private void StopRecording()
    {
        if (!isRecording) return;
        
        isRecording = false;
        Debug.Log("结束录制，开始识别...");
        
        // 通过ASR组件停止录音
        if (asrComponent != null)
        {
            asrComponent.StopRecord();
        }
        else if (integration != null)
        {
            integration.StopVoiceRecognition();
        }
    }

    // OnGUI方法已移除，不再显示屏幕UI提示
}
