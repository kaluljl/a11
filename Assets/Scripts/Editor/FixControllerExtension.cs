using UnityEngine;
using UnityEditor;
using System.IO;

namespace VirtualCharacter.Editor
{
    /// <summary>
    /// 修复控制器扩展名 - 简单工具，用于将.controller.txt文件转换为.controller文件
    /// </summary>
    public class FixControllerExtension : EditorWindow
    {
        [MenuItem("Tools/VRM/Fix Controller Extension")]
        public static void ShowWindow()
        {
            GetWindow<FixControllerExtension>("修复控制器扩展名");
        }
        
        private void OnGUI()
        {
            GUILayout.Label("修复控制器扩展名", EditorStyles.boldLabel);
            
            EditorGUILayout.Space();
            
            if (GUILayout.Button("修复BaseAnimator.controller.txt"))
            {
                FixControllerFile();
            }
            
            EditorGUILayout.Space();
            
            EditorGUILayout.HelpBox(
                "这个工具会将BaseAnimator.controller.txt文件转换为BaseAnimator.controller文件。\n\n" +
                "如果你看到这个文件但在Unity中找不到它，可能是因为扩展名问题。",
                MessageType.Info);
        }
        
        /// <summary>
        /// 修复控制器文件
        /// </summary>
        private void FixControllerFile()
        {
            // 检查源文件
            string sourcePath = Path.Combine(Application.dataPath, "Resources/BaseAnimator.controller.txt");
            string targetPath = Path.Combine(Application.dataPath, "Resources/BaseAnimator.controller");
            
            if (!File.Exists(sourcePath))
            {
                // 检查是否在Assets根目录
                sourcePath = Path.Combine(Application.dataPath, "BaseAnimator.controller.txt");
                targetPath = Path.Combine(Application.dataPath, "BaseAnimator.controller");
                
                if (!File.Exists(sourcePath))
                {
                    EditorUtility.DisplayDialog("错误", "找不到BaseAnimator.controller.txt文件", "确定");
                    return;
                }
            }
            
            try
            {
                // 读取源文件内容
                string content = File.ReadAllText(sourcePath);
                
                // 写入目标文件
                File.WriteAllText(targetPath, content);
                
                // 刷新资源数据库
                AssetDatabase.Refresh();
                
                EditorUtility.DisplayDialog("成功", "已成功将.txt文件转换为.controller文件", "确定");
                
                // 选择新文件
                string assetPath = "Assets" + targetPath.Substring(Application.dataPath.Length);
                var asset = AssetDatabase.LoadAssetAtPath<UnityEngine.Object>(assetPath);
                if (asset != null)
                {
                    Selection.activeObject = asset;
                    EditorGUIUtility.PingObject(asset);
                }
            }
            catch (System.Exception ex)
            {
                EditorUtility.DisplayDialog("错误", $"转换文件时出错: {ex.Message}", "确定");
            }
        }
    }
}
