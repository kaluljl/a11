using UnityEngine;
using UnityEditor;
using UnityEngine.UI;

/// <summary>
/// ASR语音识别配置编辑器
/// 提供可视化配置界面
/// </summary>
[CustomEditor(typeof(ASRSetupHelper))]
public class ASRSetupEditor : Editor
{
    private SerializedProperty appIDProp;
    private SerializedProperty apiKeyProp;
    private SerializedProperty apiSecretProp;
    private SerializedProperty autoCreateUIProp;
    private SerializedProperty targetCanvasProp;
    
    private bool showAPISettings = true;
    private bool showUISettings = true;
    private bool showQuickActions = true;

    private void OnEnable()
    {
        appIDProp = serializedObject.FindProperty("appID");
        apiKeyProp = serializedObject.FindProperty("apiKey");
        apiSecretProp = serializedObject.FindProperty("apiSecret");
        autoCreateUIProp = serializedObject.FindProperty("autoCreateUI");
        targetCanvasProp = serializedObject.FindProperty("targetCanvas");
    }

    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        ASRSetupHelper helper = (ASRSetupHelper)target;

        // 标题
        EditorGUILayout.Space();
        GUIStyle titleStyle = new GUIStyle(EditorStyles.boldLabel);
        titleStyle.fontSize = 16;
        titleStyle.alignment = TextAnchor.MiddleCenter;
        EditorGUILayout.LabelField("ASR语音识别配置助手", titleStyle);
        EditorGUILayout.Space();

        // API设置区域
        showAPISettings = EditorGUILayout.Foldout(showAPISettings, "科大讯飞API配置", true);
        if (showAPISettings)
        {
            EditorGUILayout.BeginVertical("box");
            
            EditorGUILayout.HelpBox("请在科大讯飞平台获取以下信息：\n1. 注册账户并创建语音识别应用\n2. 获取AppID、APIKey、APISecret\n3. 领取免费服务量或购买付费服务", MessageType.Info);
            
            EditorGUILayout.PropertyField(appIDProp, new GUIContent("App ID", "讯飞平台的应用ID"));
            EditorGUILayout.PropertyField(apiKeyProp, new GUIContent("API Key", "讯飞平台的API密钥"));
            EditorGUILayout.PropertyField(apiSecretProp, new GUIContent("API Secret", "讯飞平台的API密钥"));
            
            // 验证API配置
            if (string.IsNullOrEmpty(appIDProp.stringValue) || appIDProp.stringValue.Contains("请填写"))
            {
                EditorGUILayout.HelpBox("请填写正确的AppID", MessageType.Warning);
            }
            if (string.IsNullOrEmpty(apiKeyProp.stringValue) || apiKeyProp.stringValue.Contains("请填写"))
            {
                EditorGUILayout.HelpBox("请填写正确的APIKey", MessageType.Warning);
            }
            if (string.IsNullOrEmpty(apiSecretProp.stringValue) || apiSecretProp.stringValue.Contains("请填写"))
            {
                EditorGUILayout.HelpBox("请填写正确的APISecret", MessageType.Warning);
            }
            
            EditorGUILayout.EndVertical();
        }

        EditorGUILayout.Space();

        // UI设置区域
        showUISettings = EditorGUILayout.Foldout(showUISettings, "UI界面配置", true);
        if (showUISettings)
        {
            EditorGUILayout.BeginVertical("box");
            
            EditorGUILayout.PropertyField(autoCreateUIProp, new GUIContent("自动创建UI", "是否自动创建录音按钮和提示文本"));
            
            if (autoCreateUIProp.boolValue)
            {
                EditorGUILayout.PropertyField(targetCanvasProp, new GUIContent("目标Canvas", "UI将创建在此Canvas下，留空则自动查找或创建"));
                EditorGUILayout.HelpBox("将自动创建录音按钮和提示文本", MessageType.Info);
            }
            else
            {
                EditorGUILayout.HelpBox("需要手动指定UI组件或使用现有UI", MessageType.Info);
            }
            
            EditorGUILayout.EndVertical();
        }

        EditorGUILayout.Space();

        // 快速操作区域
        showQuickActions = EditorGUILayout.Foldout(showQuickActions, "快速操作", true);
        if (showQuickActions)
        {
            EditorGUILayout.BeginVertical("box");
            
            // 配置ASR按钮
            GUI.backgroundColor = Color.green;
            if (GUILayout.Button("配置ASR语音识别", GUILayout.Height(30)))
            {
                if (ValidateAPISettings())
                {
                    helper.SetupASR();
                    EditorUtility.DisplayDialog("配置完成", "ASR语音识别配置完成！\n请检查场景中的ASRManager对象。", "确定");
                }
                else
                {
                    EditorUtility.DisplayDialog("配置失败", "请先填写正确的API配置信息！", "确定");
                }
            }
            GUI.backgroundColor = Color.white;
            
            EditorGUILayout.Space();
            
            // 创建测试UI按钮
            GUI.backgroundColor = Color.cyan;
            if (GUILayout.Button("创建简单测试UI", GUILayout.Height(25)))
            {
                helper.CreateSimpleTestUI();
                EditorUtility.DisplayDialog("创建完成", "简单测试UI创建完成！", "确定");
            }
            GUI.backgroundColor = Color.white;
            
            EditorGUILayout.Space();
            
            // 查找现有组件按钮
            if (GUILayout.Button("查找现有ASR组件", GUILayout.Height(25)))
            {
                FindExistingASRComponents();
            }
            
            EditorGUILayout.EndVertical();
        }

        EditorGUILayout.Space();

        // 帮助信息
        EditorGUILayout.BeginVertical("box");
        EditorGUILayout.LabelField("使用说明", EditorStyles.boldLabel);
        EditorGUILayout.LabelField("1. 填写科大讯飞API配置信息", EditorStyles.miniLabel);
        EditorGUILayout.LabelField("2. 点击'配置ASR语音识别'按钮", EditorStyles.miniLabel);
        EditorGUILayout.LabelField("3. 运行场景，按住录音按钮测试", EditorStyles.miniLabel);
        EditorGUILayout.LabelField("4. 确保麦克风权限已开启", EditorStyles.miniLabel);
        
        if (GUILayout.Button("打开使用说明文档"))
        {
            string docPath = Application.dataPath + "/../ASR语音识别使用说明.txt";
            if (System.IO.File.Exists(docPath))
            {
                Application.OpenURL("file://" + docPath);
            }
            else
            {
                EditorUtility.DisplayDialog("文档未找到", "使用说明文档不存在，请检查项目根目录。", "确定");
            }
        }
        EditorGUILayout.EndVertical();

        serializedObject.ApplyModifiedProperties();
    }

    private bool ValidateAPISettings()
    {
        return !string.IsNullOrEmpty(appIDProp.stringValue) && 
               !appIDProp.stringValue.Contains("请填写") &&
               !string.IsNullOrEmpty(apiKeyProp.stringValue) && 
               !apiKeyProp.stringValue.Contains("请填写") &&
               !string.IsNullOrEmpty(apiSecretProp.stringValue) && 
               !apiSecretProp.stringValue.Contains("请填写");
    }

    private void FindExistingASRComponents()
    {
        XunfeiSpeechToText[] asrComponents = FindObjectsOfType<XunfeiSpeechToText>();
        
        if (asrComponents.Length > 0)
        {
            string message = $"找到 {asrComponents.Length} 个ASR组件：\n";
            for (int i = 0; i < asrComponents.Length; i++)
            {
                message += $"- {asrComponents[i].gameObject.name}\n";
            }
            
            EditorUtility.DisplayDialog("查找结果", message, "确定");
            
            // 选中第一个找到的组件
            Selection.activeGameObject = asrComponents[0].gameObject;
        }
        else
        {
            EditorUtility.DisplayDialog("查找结果", "场景中没有找到ASR组件。", "确定");
        }
    }

    [MenuItem("Tools/ASR语音识别/创建ASR配置助手")]
    public static void CreateASRSetupHelper()
    {
        GameObject setupHelper = new GameObject("ASRSetupHelper");
        setupHelper.AddComponent<ASRSetupHelper>();
        Selection.activeGameObject = setupHelper;
        
        EditorUtility.DisplayDialog("创建完成", "ASR配置助手已创建！\n请在Inspector中配置API信息。", "确定");
    }

    [MenuItem("Tools/ASR语音识别/打开使用说明")]
    public static void OpenUsageDocument()
    {
        string docPath = Application.dataPath + "/../ASR语音识别使用说明.txt";
        if (System.IO.File.Exists(docPath))
        {
            Application.OpenURL("file://" + docPath);
        }
        else
        {
            EditorUtility.DisplayDialog("文档未找到", "使用说明文档不存在，请检查项目根目录。", "确定");
        }
    }
}
