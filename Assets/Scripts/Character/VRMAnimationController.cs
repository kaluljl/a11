using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace VirtualCharacter.Character
{
    /// <summary>
    /// VRM动画控制器 - 用于将FBX动画应用到VRM模型上
    /// </summary>
    [RequireComponent(typeof(Animator))]
    public class VRMAnimationController : MonoBehaviour
    {
        [Header("动画配置")]
        [SerializeField] private RuntimeAnimatorController animatorController;
        [SerializeField] private Avatar humanoidAvatar;
        [SerializeField] private bool autoSetup = true;
        
        [Header("动画剪辑")]
        [SerializeField] private AnimationClip[] animationClips;
        [SerializeField] private string defaultAnimationName = "Idle";
        
        // 组件引用
        private Animator animator;
        private Dictionary<string, AnimationClip> animationDict = new Dictionary<string, AnimationClip>();
        
        // 状态
        private string currentAnimation = "";
        private bool isInitialized = false;
        
        private void Awake()
        {
            animator = GetComponent<Animator>();
        }
        
        private void Start()
        {
            if (autoSetup)
            {
                SetupAnimator();
            }
            
            // 初始化动画字典
            InitializeAnimationDictionary();
            
            // 播放默认动画
            if (!string.IsNullOrEmpty(defaultAnimationName))
            {
                PlayAnimation(defaultAnimationName);
            }
        }
        
        /// <summary>
        /// 设置动画控制器
        /// </summary>
        public void SetupAnimator()
        {
            if (animator == null)
            {
                Debug.LogError("[VRMAnimationController] 未找到Animator组件");
                return;
            }
            
            // 设置Avatar和Controller
            if (humanoidAvatar != null)
            {
                animator.avatar = humanoidAvatar;
            }
            
            if (animatorController != null)
            {
                animator.runtimeAnimatorController = animatorController;
            }
            
            // 确保Animator已启用
            animator.enabled = true;
            animator.applyRootMotion = false; // 通常VRM模型不需要根运动
            
            isInitialized = true;
            Debug.Log("[VRMAnimationController] 动画控制器设置完成");
        }
        
        /// <summary>
        /// 初始化动画字典
        /// </summary>
        private void InitializeAnimationDictionary()
        {
            animationDict.Clear();
            
            if (animationClips != null && animationClips.Length > 0)
            {
                foreach (var clip in animationClips)
                {
                    if (clip != null && !string.IsNullOrEmpty(clip.name))
                    {
                        animationDict[clip.name] = clip;
                    }
                }
                
                Debug.Log($"[VRMAnimationController] 已加载 {animationDict.Count} 个动画剪辑");
            }
            else
            {
                Debug.LogWarning("[VRMAnimationController] 未设置动画剪辑");
            }
        }
        
        /// <summary>
        /// 播放指定名称的动画
        /// </summary>
        public void PlayAnimation(string animationName)
        {
            if (!isInitialized)
            {
                Debug.LogWarning("[VRMAnimationController] 动画控制器未初始化");
                return;
            }
            
            if (string.IsNullOrEmpty(animationName))
            {
                Debug.LogWarning("[VRMAnimationController] 动画名称为空");
                return;
            }
            
            // 检查动画是否存在于字典中
            if (animationDict.ContainsKey(animationName))
            {
                // 使用Animator播放动画
                animator.Play(animationName);
                currentAnimation = animationName;
                Debug.Log($"[VRMAnimationController] 播放动画: {animationName}");
            }
            else
            {
                // 尝试直接通过Animator播放
                animator.Play(animationName);
                Debug.Log($"[VRMAnimationController] 尝试播放动画: {animationName}（未在字典中找到）");
            }
        }
        
        /// <summary>
        /// 播放指定名称的动画，带交叉淡入时间
        /// </summary>
        public void CrossFadeAnimation(string animationName, float transitionTime = 0.25f)
        {
            if (!isInitialized)
            {
                Debug.LogWarning("[VRMAnimationController] 动画控制器未初始化");
                return;
            }
            
            if (string.IsNullOrEmpty(animationName))
            {
                Debug.LogWarning("[VRMAnimationController] 动画名称为空");
                return;
            }
            
            // 使用CrossFade平滑过渡到新动画
            animator.CrossFade(animationName, transitionTime);
            currentAnimation = animationName;
            Debug.Log($"[VRMAnimationController] 交叉淡入动画: {animationName}, 过渡时间: {transitionTime}秒");
        }
        
        /// <summary>
        /// 设置动画参数
        /// </summary>
        public void SetAnimatorParameter(string paramName, float value)
        {
            if (animator != null)
            {
                animator.SetFloat(paramName, value);
            }
        }
        
        /// <summary>
        /// 设置动画参数
        /// </summary>
        public void SetAnimatorParameter(string paramName, bool value)
        {
            if (animator != null)
            {
                animator.SetBool(paramName, value);
            }
        }
        
        /// <summary>
        /// 设置动画参数
        /// </summary>
        public void SetAnimatorParameter(string paramName, int value)
        {
            if (animator != null)
            {
                animator.SetInteger(paramName, value);
            }
        }
        
        /// <summary>
        /// 触发动画参数
        /// </summary>
        public void TriggerAnimatorParameter(string paramName)
        {
            if (animator != null)
            {
                animator.SetTrigger(paramName);
            }
        }
        
        /// <summary>
        /// 添加动画剪辑
        /// </summary>
        public void AddAnimationClip(AnimationClip clip)
        {
            if (clip != null && !string.IsNullOrEmpty(clip.name))
            {
                // 添加到字典
                animationDict[clip.name] = clip;
                
                // 添加到数组
                List<AnimationClip> clipsList = new List<AnimationClip>(animationClips ?? new AnimationClip[0]);
                if (!clipsList.Contains(clip))
                {
                    clipsList.Add(clip);
                    animationClips = clipsList.ToArray();
                }
                
                Debug.Log($"[VRMAnimationController] 添加动画剪辑: {clip.name}");
            }
        }
        
        /// <summary>
        /// 获取当前动画名称
        /// </summary>
        public string GetCurrentAnimationName()
        {
            return currentAnimation;
        }
        
        /// <summary>
        /// 获取动画状态信息
        /// </summary>
        public AnimatorStateInfo GetCurrentAnimatorStateInfo()
        {
            return animator.GetCurrentAnimatorStateInfo(0);
        }
    }
}
