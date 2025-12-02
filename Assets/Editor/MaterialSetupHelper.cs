using UnityEngine;
using UnityEditor;
using System.IO;

/// <summary>
/// 材质球设置辅助工具
/// 菜单：Tools → Setup Transparent Material
/// </summary>
public class MaterialSetupHelper : Editor
{
    [MenuItem("Tools/Setup Transparent Material")]
    static void CreateTransparentMaterial()
    {
        // 确保Materials文件夹存在
        string folderPath = "Assets/Resources/Materials";
        if (!Directory.Exists(folderPath))
        {
            Directory.CreateDirectory(folderPath);
            AssetDatabase.Refresh();
        }

        // 创建材质球
        Material mat = new Material(Shader.Find("Custom/ChromakeyTransparent"));
        
        if (mat.shader == null)
        {
            Debug.LogError("Shader 'Custom/ChromakeyTransparent' 未找到！请确保Shader文件存在。");
            return;
        }

        // 配置材质属性
        mat.SetColor("_TransparentColourKey", new Color(0, 0, 0, 0));
        mat.SetFloat("_TransparencyTolerance", 0.01f);

        // 保存材质
        string assetPath = folderPath + "/TransparentMaterial.mat";
        AssetDatabase.CreateAsset(mat, assetPath);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        // 选中材质
        Selection.activeObject = mat;
        EditorGUIUtility.PingObject(mat);

        Debug.Log($"✓ 材质球创建成功: {assetPath}");
        Debug.Log("请手动将此材质挂载到Main Camera的TransparentWindow组件上");
    }

    [MenuItem("Tools/Auto Setup Camera")]
    static void AutoSetupCamera()
    {
        // 查找主相机
        Camera mainCamera = Camera.main;
        if (mainCamera == null)
        {
            Debug.LogError("未找到Main Camera！");
            return;
        }

        // 设置相机背景
        mainCamera.clearFlags = CameraClearFlags.SolidColor;
        mainCamera.backgroundColor = new Color(0, 0, 0, 0);

        // 添加TransparentWindow组件（如果没有）
        var transparentWindow = mainCamera.GetComponent<global::TransparentWindow>();
        if (transparentWindow == null)
        {
            transparentWindow = mainCamera.gameObject.AddComponent<global::TransparentWindow>();
            Debug.Log("✓ 已添加TransparentWindow组件到Main Camera");
        }

        // 加载材质并挂载
        Material mat = AssetDatabase.LoadAssetAtPath<Material>("Assets/Resources/Materials/TransparentMaterial.mat");
        if (mat != null)
        {
            SerializedObject so = new SerializedObject(transparentWindow);
            SerializedProperty materialProp = so.FindProperty("m_Material");
            materialProp.objectReferenceValue = mat;
            so.ApplyModifiedProperties();
            
            Debug.Log("✓ 材质球已自动挂载到TransparentWindow组件");
        }
        else
        {
            Debug.LogWarning("未找到TransparentMaterial.mat，请先运行 Tools → Setup Transparent Material");
        }

        Debug.Log("=== 相机配置完成 ===");
    }
}
