using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;

namespace VirtualCharacter.Utils
{
    /// <summary>
    /// FBX动画导入工具 - 用于在运行时加载和管理FBX动画
    /// </summary>
    public class FBXAnimationImporter : MonoBehaviour
    {
        [Header("动画资源配置")]
        [SerializeField] private string animationsFolder = "Animations";
        [SerializeField] private bool loadOnStart = true;
        [SerializeField] private bool logDebugInfo = true;
        
        // 已加载的动画剪辑
        private Dictionary<string, AnimationClip> loadedAnimations = new Dictionary<string, AnimationClip>();
        
        // 单例实例
        private static FBXAnimationImporter _instance;
        public static FBXAnimationImporter Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = FindObjectOfType<FBXAnimationImporter>();
                    
                    if (_instance == null)
                    {
                        GameObject go = new GameObject("FBXAnimationImporter");
                        _instance = go.AddComponent<FBXAnimationImporter>();
                    }
                }
                
                return _instance;
            }
        }
        
        private void Awake()
        {
            if (_instance == null)
            {
                _instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else if (_instance != this)
            {
                Destroy(gameObject);
                return;
            }
        }
        
        private void Start()
        {
            if (loadOnStart)
            {
                LoadAllAnimations();
            }
        }
        
        /// <summary>
        /// 加载所有动画资源
        /// </summary>
        public void LoadAllAnimations()
        {
            loadedAnimations.Clear();
            
            // 从Resources文件夹加载所有动画剪辑
            AnimationClip[] clips = Resources.LoadAll<AnimationClip>(animationsFolder);
            
            foreach (var clip in clips)
            {
                if (clip != null)
                {
                    loadedAnimations[clip.name] = clip;
                    
                    if (logDebugInfo)
                    {
                        Debug.Log($"[FBXAnimationImporter] 加载动画: {clip.name}, 长度: {clip.length}秒");
                    }
                }
            }
            
            Debug.Log($"[FBXAnimationImporter] 已加载 {loadedAnimations.Count} 个动画剪辑");
        }
        
        /// <summary>
        /// 获取指定名称的动画剪辑
        /// </summary>
        public AnimationClip GetAnimation(string animationName)
        {
            if (string.IsNullOrEmpty(animationName))
            {
                Debug.LogWarning("[FBXAnimationImporter] 动画名称为空");
                return null;
            }
            
            if (loadedAnimations.ContainsKey(animationName))
            {
                return loadedAnimations[animationName];
            }
            else
            {
                // 尝试从Resources加载单个动画
                string path = Path.Combine(animationsFolder, animationName);
                AnimationClip clip = Resources.Load<AnimationClip>(path);
                
                if (clip != null)
                {
                    loadedAnimations[animationName] = clip;
                    return clip;
                }
                
                Debug.LogWarning($"[FBXAnimationImporter] 未找到动画: {animationName}");
                return null;
            }
        }
        
        /// <summary>
        /// 获取所有已加载的动画剪辑
        /// </summary>
        public AnimationClip[] GetAllAnimations()
        {
            AnimationClip[] result = new AnimationClip[loadedAnimations.Count];
            loadedAnimations.Values.CopyTo(result, 0);
            return result;
        }
        
        /// <summary>
        /// 获取所有已加载的动画名称
        /// </summary>
        public string[] GetAllAnimationNames()
        {
            string[] result = new string[loadedAnimations.Count];
            loadedAnimations.Keys.CopyTo(result, 0);
            return result;
        }
        
        /// <summary>
        /// 应用动画到指定的VRM模型
        /// </summary>
        public void ApplyAnimationToVRM(GameObject vrmModel, string animationName)
        {
            if (vrmModel == null)
            {
                Debug.LogError("[FBXAnimationImporter] VRM模型为空");
                return;
            }
            
            // 获取或添加动画控制器
            var animController = vrmModel.GetComponent<Character.VRMAnimationController>();
            if (animController == null)
            {
                animController = vrmModel.AddComponent<Character.VRMAnimationController>();
            }
            
            // 获取动画剪辑
            AnimationClip clip = GetAnimation(animationName);
            if (clip != null)
            {
                // 添加动画剪辑到控制器
                animController.AddAnimationClip(clip);
                
                // 播放动画
                animController.PlayAnimation(animationName);
                
                Debug.Log($"[FBXAnimationImporter] 已将动画 {animationName} 应用到模型 {vrmModel.name}");
            }
        }
        
        /// <summary>
        /// 创建动画控制器并应用到VRM模型
        /// </summary>
        public RuntimeAnimatorController CreateAnimatorController(string controllerName, AnimationClip[] clips)
        {
            // 注意：运行时创建AnimatorController需要使用AnimatorOverrideController
            // 这里我们假设已经有一个基础的AnimatorController作为模板
            
            // 从Resources加载基础控制器
            RuntimeAnimatorController baseController = Resources.Load<RuntimeAnimatorController>("BaseAnimator");
            
            if (baseController == null)
            {
                Debug.LogError("[FBXAnimationImporter] 未找到基础动画控制器模板");
                return null;
            }
            
            // 创建覆盖控制器
            AnimatorOverrideController overrideController = new AnimatorOverrideController(baseController);
            
            // 添加所有动画剪辑
            if (clips != null && clips.Length > 0)
            {
                // 获取原始剪辑
                var originalClips = new List<KeyValuePair<AnimationClip, AnimationClip>>();
                foreach (var clip in baseController.animationClips)
                {
                    originalClips.Add(new KeyValuePair<AnimationClip, AnimationClip>(clip, clip));
                }
                
                // 覆盖剪辑
                for (int i = 0; i < clips.Length && i < originalClips.Count; i++)
                {
                    var pair = originalClips[i];
                    originalClips[i] = new KeyValuePair<AnimationClip, AnimationClip>(pair.Key, clips[i]);
                }
                
                overrideController.ApplyOverrides(originalClips);
            }
            
            Debug.Log($"[FBXAnimationImporter] 创建动画控制器: {controllerName}");
            return overrideController;
        }
    }
}
