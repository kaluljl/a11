using UnityEngine;
using UnityEditor;
using UnityEditor.Animations;
using System.IO;
using VirtualCharacter.Character;

namespace VirtualCharacter.Editor
{
    /// <summary>
    /// VRM动画设置工具 - 用于在编辑器中设置VRM模型的动画
    /// </summary>
    public class VRMAnimationSetup : EditorWindow
    {
        private GameObject vrmModel;
        private AnimatorController animatorController;
        private DefaultAsset fbxAnimationsFolder;
        private string[] animationNames = { "Idle", "Walk", "Run", "Jump", "Dance" };
        
        [MenuItem("Tools/VRM/Animation Setup")]
        public static void ShowWindow()
        {
            GetWindow<VRMAnimationSetup>("VRM动画设置");
        }
        
        private void OnGUI()
        {
            GUILayout.Label("VRM动画设置工具", EditorStyles.boldLabel);
            
            EditorGUILayout.Space();
            
            vrmModel = EditorGUILayout.ObjectField("VRM模型", vrmModel, typeof(GameObject), true) as GameObject;
            animatorController = EditorGUILayout.ObjectField("动画控制器", animatorController, typeof(AnimatorController), false) as AnimatorController;
            fbxAnimationsFolder = EditorGUILayout.ObjectField("FBX动画文件夹", fbxAnimationsFolder, typeof(DefaultAsset), false) as DefaultAsset;
            
            EditorGUILayout.Space();
            
            if (GUILayout.Button("创建基础动画控制器"))
            {
                CreateBaseAnimatorController();
            }
            
            if (GUILayout.Button("应用动画控制器到VRM模型"))
            {
                ApplyAnimatorToVRMModel();
            }
            
            if (GUILayout.Button("导入FBX动画"))
            {
                ImportFBXAnimations();
            }
            
            EditorGUILayout.Space();
            
            if (GUILayout.Button("设置Resources文件夹"))
            {
                CreateResourcesFolder();
            }
        }
        
        /// <summary>
        /// 创建基础动画控制器
        /// </summary>
        private void CreateBaseAnimatorController()
        {
            string path = EditorUtility.SaveFilePanelInProject("保存动画控制器", "BaseAnimator", "controller", "请选择保存动画控制器的位置");
            
            if (string.IsNullOrEmpty(path))
                return;
                
            // 创建动画控制器
            AnimatorController controller = AnimatorController.CreateAnimatorControllerAtPath(path);
            
            // 添加参数
            controller.AddParameter("Speed", AnimatorControllerParameterType.Float);
            controller.AddParameter("Jump", AnimatorControllerParameterType.Trigger);
            controller.AddParameter("Dance", AnimatorControllerParameterType.Trigger);
            
            // 获取基础层
            AnimatorControllerLayer layer = controller.layers[0];
            AnimatorStateMachine stateMachine = layer.stateMachine;
            
            // 创建状态
            AnimatorState idleState = stateMachine.AddState("Idle");
            AnimatorState walkState = stateMachine.AddState("Walk");
            AnimatorState runState = stateMachine.AddState("Run");
            AnimatorState jumpState = stateMachine.AddState("Jump");
            AnimatorState danceState = stateMachine.AddState("Dance");
            
            // 设置默认状态
            stateMachine.defaultState = idleState;
            
            // 添加过渡
            // Idle -> Walk
            AnimatorStateTransition idleToWalk = idleState.AddTransition(walkState);
            idleToWalk.AddCondition(AnimatorConditionMode.Greater, 0.1f, "Speed");
            idleToWalk.hasExitTime = false;
            idleToWalk.duration = 0.25f;
            
            // Walk -> Idle
            AnimatorStateTransition walkToIdle = walkState.AddTransition(idleState);
            walkToIdle.AddCondition(AnimatorConditionMode.Less, 0.1f, "Speed");
            walkToIdle.hasExitTime = false;
            walkToIdle.duration = 0.25f;
            
            // Walk -> Run
            AnimatorStateTransition walkToRun = walkState.AddTransition(runState);
            walkToRun.AddCondition(AnimatorConditionMode.Greater, 0.5f, "Speed");
            walkToRun.hasExitTime = false;
            walkToRun.duration = 0.25f;
            
            // Run -> Walk
            AnimatorStateTransition runToWalk = runState.AddTransition(walkState);
            runToWalk.AddCondition(AnimatorConditionMode.Less, 0.5f, "Speed");
            runToWalk.hasExitTime = false;
            runToWalk.duration = 0.25f;
            
            // Any -> Jump
            AnimatorStateTransition anyToJump = stateMachine.AddAnyStateTransition(jumpState);
            anyToJump.AddCondition(AnimatorConditionMode.Equals, 1f, "Jump");
            anyToJump.hasExitTime = false;
            anyToJump.duration = 0.25f;
            
            // Jump -> Idle
            AnimatorStateTransition jumpToIdle = jumpState.AddTransition(idleState);
            jumpToIdle.hasExitTime = true;
            jumpToIdle.exitTime = 0.8f;
            jumpToIdle.duration = 0.25f;
            
            // Any -> Dance
            AnimatorStateTransition anyToDance = stateMachine.AddAnyStateTransition(danceState);
            anyToDance.AddCondition(AnimatorConditionMode.Equals, 1f, "Dance");
            anyToDance.hasExitTime = false;
            anyToDance.duration = 0.25f;
            
            // Dance -> Idle
            AnimatorStateTransition danceToIdle = danceState.AddTransition(idleState);
            danceToIdle.hasExitTime = true;
            danceToIdle.exitTime = 0.9f;
            danceToIdle.duration = 0.25f;
            
            // 保存控制器
            animatorController = controller;
            
            // 复制到Resources文件夹
            CopyAnimatorToResources(controller);
            
            Debug.Log($"[VRMAnimationSetup] 创建基础动画控制器: {path}");
        }
        
        /// <summary>
        /// 应用动画控制器到VRM模型
        /// </summary>
        private void ApplyAnimatorToVRMModel()
        {
            if (vrmModel == null)
            {
                EditorUtility.DisplayDialog("错误", "请先选择VRM模型", "确定");
                return;
            }
            
            if (animatorController == null)
            {
                EditorUtility.DisplayDialog("错误", "请先创建或选择动画控制器", "确定");
                return;
            }
            
            // 获取或添加Animator组件
            Animator animator = vrmModel.GetComponent<Animator>();
            if (animator == null)
            {
                animator = vrmModel.AddComponent<Animator>();
            }
            
            // 设置动画控制器
            animator.runtimeAnimatorController = animatorController;
            
            // 获取或添加VRMAnimationController组件
            VRMAnimationController animController = vrmModel.GetComponent<VRMAnimationController>();
            if (animController == null)
            {
                animController = vrmModel.AddComponent<VRMAnimationController>();
            }
            
            // 设置动画控制器
            SerializedObject serializedObject = new SerializedObject(animController);
            serializedObject.FindProperty("animatorController").objectReferenceValue = animatorController;
            serializedObject.ApplyModifiedProperties();
            
            Debug.Log($"[VRMAnimationSetup] 已将动画控制器应用到VRM模型: {vrmModel.name}");
        }
        
        /// <summary>
        /// 导入FBX动画
        /// </summary>
        private void ImportFBXAnimations()
        {
            if (fbxAnimationsFolder == null)
            {
                EditorUtility.DisplayDialog("错误", "请先选择FBX动画文件夹", "确定");
                return;
            }
            
            string folderPath = AssetDatabase.GetAssetPath(fbxAnimationsFolder);
            
            if (string.IsNullOrEmpty(folderPath))
            {
                EditorUtility.DisplayDialog("错误", "无效的文件夹路径", "确定");
                return;
            }
            
            // 获取文件夹中的所有FBX文件
            string[] fbxFiles = Directory.GetFiles(folderPath, "*.fbx", SearchOption.AllDirectories);
            
            if (fbxFiles.Length == 0)
            {
                EditorUtility.DisplayDialog("提示", "未找到FBX文件", "确定");
                return;
            }
            
            // 创建Resources/Animations文件夹
            string resourcesPath = "Assets/Resources/Animations";
            if (!Directory.Exists(resourcesPath))
            {
                Directory.CreateDirectory(resourcesPath);
            }
            
            // 导入动画
            foreach (string fbxFile in fbxFiles)
            {
                // 获取FBX文件名
                string fileName = Path.GetFileNameWithoutExtension(fbxFile);
                
                // 导入设置
                ModelImporter importer = AssetImporter.GetAtPath(fbxFile) as ModelImporter;
                if (importer != null)
                {
                    // 设置为只导入动画
                    importer.importAnimation = true;
                    importer.animationType = ModelImporterAnimationType.Human;
                    importer.animationCompression = ModelImporterAnimationCompression.Optimal;
                    
                    // 使用兼容Unity 2021.3的API
                    importer.materialLocation = ModelImporterMaterialLocation.External;
                    importer.materialName = ModelImporterMaterialName.BasedOnModelNameAndMaterialName;
                    
                    // 禁用相机和灯光导入
                    importer.importCameras = false;
                    importer.importLights = false;
                    
                    // 应用设置
                    importer.SaveAndReimport();
                    
                    // 获取动画剪辑
                    Object[] assets = AssetDatabase.LoadAllAssetsAtPath(fbxFile);
                    foreach (Object asset in assets)
                    {
                        if (asset is AnimationClip clip)
                        {
                            // 复制到Resources文件夹
                            string destPath = $"{resourcesPath}/{clip.name}.anim";
                            AssetDatabase.CreateAsset(Object.Instantiate(clip), destPath);
                            Debug.Log($"[VRMAnimationSetup] 导入动画: {clip.name}");
                        }
                    }
                }
            }
            
            AssetDatabase.Refresh();
            Debug.Log($"[VRMAnimationSetup] 已导入 {fbxFiles.Length} 个FBX文件的动画");
        }
        
        /// <summary>
        /// 创建Resources文件夹
        /// </summary>
        private void CreateResourcesFolder()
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
            Debug.Log("[VRMAnimationSetup] 已创建Resources文件夹结构");
        }
        
        /// <summary>
        /// 复制动画控制器到Resources文件夹
        /// </summary>
        private void CopyAnimatorToResources(AnimatorController controller)
        {
            // 创建Resources文件夹
            string resourcesPath = "Assets/Resources";
            if (!Directory.Exists(resourcesPath))
            {
                Directory.CreateDirectory(resourcesPath);
            }
            
            // 复制动画控制器
            string sourcePath = AssetDatabase.GetAssetPath(controller);
            string destPath = $"{resourcesPath}/BaseAnimator.controller";
            
            AssetDatabase.CopyAsset(sourcePath, destPath);
            AssetDatabase.Refresh();
            
            Debug.Log($"[VRMAnimationSetup] 已复制动画控制器到Resources文件夹: {destPath}");
        }
    }
}
