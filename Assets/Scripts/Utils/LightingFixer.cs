using UnityEngine;

/// <summary>
/// 修复场景光照问题
/// 右键点击脚本选择相应的修复选项
/// </summary>
public class LightingFixer : MonoBehaviour
{
    [Header("光照设置")]
    [SerializeField] private float directionalLightIntensity = 1.5f;
    [SerializeField] private Color directionalLightColor = Color.white;
    [SerializeField] private Vector3 lightRotation = new Vector3(50, -30, 0);
    
    [Header("环境光设置")]
    [SerializeField] private float ambientIntensity = 0.8f;
    [SerializeField] private Color ambientColor = new Color(0.7f, 0.7f, 0.7f);
    
    [ContextMenu("一键修复光照")]
    public void FixLighting()
    {
        Debug.Log("开始修复光照...");
        
        // 1. 检查并创建主光源
        Light directionalLight = FindObjectOfType<Light>();
        if (directionalLight == null || directionalLight.type != LightType.Directional)
        {
            GameObject lightObj = new GameObject("Directional Light");
            directionalLight = lightObj.AddComponent<Light>();
            directionalLight.type = LightType.Directional;
            Debug.Log("创建了新的方向光");
        }
        
        // 设置光源属性
        directionalLight.intensity = directionalLightIntensity;
        directionalLight.color = directionalLightColor;
        directionalLight.transform.rotation = Quaternion.Euler(lightRotation);
        Debug.Log($"设置方向光: 强度={directionalLightIntensity}, 颜色={directionalLightColor}");
        
        // 2. 设置环境光
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight = ambientColor;
        RenderSettings.ambientIntensity = ambientIntensity;
        Debug.Log($"设置环境光: 颜色={ambientColor}, 强度={ambientIntensity}");
        
        // 3. 检查相机背景
        Camera mainCamera = Camera.main;
        if (mainCamera != null)
        {
            if (mainCamera.clearFlags == CameraClearFlags.SolidColor)
            {
                // 如果是纯色背景，设置为浅色
                mainCamera.backgroundColor = new Color(0.5f, 0.5f, 0.5f);
                Debug.Log("设置相机背景为浅灰色");
            }
        }
        
        Debug.Log("✅ 光照修复完成！");
    }
    
    [ContextMenu("增强光照（更亮）")]
    public void EnhanceLighting()
    {
        Light directionalLight = FindObjectOfType<Light>();
        if (directionalLight != null)
        {
            directionalLight.intensity = 2.0f;
            Debug.Log("增强光照强度到 2.0");
        }
        
        RenderSettings.ambientIntensity = 1.2f;
        Debug.Log("增强环境光强度到 1.2");
    }
    
    [ContextMenu("检查场景光照状态")]
    public void CheckLightingStatus()
    {
        Debug.Log("=== 场景光照状态 ===");
        
        // 检查光源
        Light[] lights = FindObjectsOfType<Light>();
        Debug.Log($"场景中光源数量: {lights.Length}");
        foreach (var light in lights)
        {
            Debug.Log($"- {light.name}: 类型={light.type}, 强度={light.intensity}, 颜色={light.color}");
        }
        
        // 检查环境光
        Debug.Log($"环境光模式: {RenderSettings.ambientMode}");
        Debug.Log($"环境光颜色: {RenderSettings.ambientLight}");
        Debug.Log($"环境光强度: {RenderSettings.ambientIntensity}");
        
        // 检查相机
        Camera mainCamera = Camera.main;
        if (mainCamera != null)
        {
            Debug.Log($"相机清除模式: {mainCamera.clearFlags}");
            Debug.Log($"相机背景色: {mainCamera.backgroundColor}");
        }
    }
    
    [ContextMenu("修复VRM模型材质")]
    public void FixVRMMaterials()
    {
        // 查找所有SkinnedMeshRenderer（人物模型通常使用这个）
        SkinnedMeshRenderer[] renderers = FindObjectsOfType<SkinnedMeshRenderer>();
        
        int fixedCount = 0;
        foreach (var renderer in renderers)
        {
            foreach (var material in renderer.materials)
            {
                // 如果材质使用了VRM Shader，可能需要调整
                if (material.shader.name.Contains("VRM") || 
                    material.shader.name.Contains("MToon"))
                {
                    // 尝试增加材质亮度
                    if (material.HasProperty("_Color"))
                    {
                        Color color = material.GetColor("_Color");
                        color.r = Mathf.Min(color.r * 1.2f, 1f);
                        color.g = Mathf.Min(color.g * 1.2f, 1f);
                        color.b = Mathf.Min(color.b * 1.2f, 1f);
                        material.SetColor("_Color", color);
                    }
                    
                    // MToon特有属性
                    if (material.HasProperty("_LightColorAttenuation"))
                    {
                        material.SetFloat("_LightColorAttenuation", 0f);
                    }
                    
                    if (material.HasProperty("_IndirectLightIntensity"))
                    {
                        material.SetFloat("_IndirectLightIntensity", 0.5f);
                    }
                    
                    fixedCount++;
                }
            }
        }
        
        Debug.Log($"✅ 修复了 {fixedCount} 个VRM材质");
    }
}
