using UnityEngine;

/// <summary>
/// 清理场景中的测试组件
/// 右键点击脚本，选择"清理所有测试组件"
/// </summary>
public class CleanupTestComponents : MonoBehaviour
{
    [ContextMenu("清理所有测试组件")]
    public void CleanupAllTestComponents()
    {
        int removedCount = 0;
        
        // 查找并删除所有测试相关的组件
        var testComponents = new System.Type[]
        {
            // 已删除的测试脚本类型可以注释掉
            // typeof(DirectTTSTest),
            // typeof(AudioSystemTester),
            // typeof(QuickTestSetup),
            // typeof(TestSceneSetup),
            // typeof(TTSDebugger),
            // typeof(AudioDiagnostic),
            // typeof(AudioDiagnostics),
        };
        
        foreach (var componentType in testComponents)
        {
            var components = FindObjectsOfType(componentType) as Component[];
            if (components != null)
            {
                foreach (var component in components)
                {
                    Debug.Log($"删除测试组件: {componentType.Name} 从 {component.gameObject.name}");
                    DestroyImmediate(component);
                    removedCount++;
                }
            }
        }
        
        Debug.Log($"清理完成！共删除 {removedCount} 个测试组件");
    }
    
    [ContextMenu("列出所有可能的测试GameObject")]
    public void ListTestGameObjects()
    {
        Debug.Log("=== 场景中可能的测试GameObject ===");
        
        var allObjects = FindObjectsOfType<GameObject>();
        foreach (var obj in allObjects)
        {
            string name = obj.name.ToLower();
            if (name.Contains("test") || 
                name.Contains("debug") || 
                name.Contains("diagnostic") ||
                name.Contains("temp") ||
                name.Contains("demo"))
            {
                Debug.Log($"可能的测试对象: {obj.name} (路径: {GetGameObjectPath(obj)})");
            }
        }
    }
    
    private string GetGameObjectPath(GameObject obj)
    {
        string path = obj.name;
        Transform parent = obj.transform.parent;
        
        while (parent != null)
        {
            path = parent.name + "/" + path;
            parent = parent.parent;
        }
        
        return path;
    }
}
