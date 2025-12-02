using UnityEngine;
using UnityEditor;
using System.IO;

namespace VirtualCharacter.Editor
{
    /// <summary>
    /// VRM动画辅助工具 - 用于修复常见问题和设置正确的文件结构
    /// </summary>
    public class VRMAnimationHelper : EditorWindow
    {
        [MenuItem("Tools/VRM/Animation Helper")]
        public static void ShowWindow()
        {
            GetWindow<VRMAnimationHelper>("VRM动画辅助工具");
        }
        
        private void OnGUI()
        {
            GUILayout.Label("VRM动画辅助工具", EditorStyles.boldLabel);
            
            EditorGUILayout.Space();
            
            if (GUILayout.Button("创建必要的文件夹结构"))
            {
                CreateFolderStructure();
            }
            
            if (GUILayout.Button("修复BaseAnimator.controller"))
            {
                FixBaseAnimatorController();
            }
            
            if (GUILayout.Button("修复编译错误"))
            {
                FixCompilationErrors();
            }
            
            EditorGUILayout.Space();
            
            EditorGUILayout.HelpBox(
                "如果出现编译错误，请尝试以下步骤：\n" +
                "1. 点击'修复编译错误'按钮\n" +
                "2. 确保Resources文件夹中有BaseAnimator.controller文件\n" +
                "3. 重新打开Unity编辑器", 
                MessageType.Info);
        }
        
        /// <summary>
        /// 创建必要的文件夹结构
        /// </summary>
        private void CreateFolderStructure()
        {
            // 创建Resources文件夹
            string resourcesPath = "Assets/Resources";
            if (!Directory.Exists(resourcesPath))
            {
                Directory.CreateDirectory(resourcesPath);
            }
            
            // 创建Animations文件夹
            string animationsPath = $"{resourcesPath}/Animations";
            if (!Directory.Exists(animationsPath))
            {
                Directory.CreateDirectory(animationsPath);
            }
            
            AssetDatabase.Refresh();
            Debug.Log("[VRMAnimationHelper] 已创建必要的文件夹结构");
        }
        
        /// <summary>
        /// 修复BaseAnimator.controller
        /// </summary>
        private void FixBaseAnimatorController()
        {
            // 检查是否存在txt文件
            string txtPath = "Assets/Resources/BaseAnimator.controller.txt";
            string controllerPath = "Assets/Resources/BaseAnimator.controller";
            
            if (File.Exists(txtPath))
            {
                // 如果存在txt文件，复制内容并创建controller文件
                string content = File.ReadAllText(txtPath);
                File.WriteAllText(controllerPath, content);
                
                AssetDatabase.Refresh();
                Debug.Log("[VRMAnimationHelper] 已从txt文件创建BaseAnimator.controller");
            }
            else if (!File.Exists(controllerPath))
            {
                // 如果不存在controller文件，创建一个空的
                Debug.LogWarning("[VRMAnimationHelper] 未找到BaseAnimator.controller.txt，请手动创建动画控制器");
                
                // 打开创建动画控制器的窗口
                EditorApplication.ExecuteMenuItem("Window/Animation/Animator");
            }
            else
            {
                Debug.Log("[VRMAnimationHelper] BaseAnimator.controller已存在");
            }
        }
        
        /// <summary>
        /// 修复编译错误
        /// </summary>
        private void FixCompilationErrors()
        {
            // 检查编辑器脚本
            string editorScriptPath = "Assets/Scripts/Editor/VRMAnimationSetup.cs";
            
            if (File.Exists(editorScriptPath))
            {
                string content = File.ReadAllText(editorScriptPath);
                
                // 修复importMaterials错误
                if (content.Contains("importer.importMaterials = false;"))
                {
                    content = content.Replace(
                        "importer.importMaterials = false;",
                        "// 使用兼容Unity 2021.3的API\n" +
                        "                    importer.materialLocation = ModelImporterMaterialLocation.External;\n" +
                        "                    importer.materialName = ModelImporterMaterialName.BasedOnModelNameAndMaterialName;"
                    );
                    
                    File.WriteAllText(editorScriptPath, content);
                    Debug.Log("[VRMAnimationHelper] 已修复VRMAnimationSetup.cs中的importMaterials错误");
                }
            }
            
            AssetDatabase.Refresh();
        }
    }
}
