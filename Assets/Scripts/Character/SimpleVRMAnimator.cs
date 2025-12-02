using UnityEngine;

namespace VirtualCharacter.Character
{
    /// <summary>
    /// 简单VRM动画器 - 一个简化的组件，用于快速应用动画到VRM模型
    /// </summary>
    [RequireComponent(typeof(Animator))]
    public class SimpleVRMAnimator : MonoBehaviour
    {
        [Header("动画设置")]
        [SerializeField] private string idleAnimationName = "Idle";
        [SerializeField] private string walkAnimationName = "Walk";
        [SerializeField] private string runAnimationName = "Run";
        [SerializeField] private string jumpAnimationName = "Jump";
        [SerializeField] private string danceAnimationName = "Dance";
        
        [Header("控制设置")]
        [SerializeField] private KeyCode walkKey = KeyCode.W;
        [SerializeField] private KeyCode runKey = KeyCode.R;
        [SerializeField] private KeyCode jumpKey = KeyCode.Space;
        [SerializeField] private KeyCode danceKey = KeyCode.F;
        
        // 组件引用
        private Animator animator;
        private VRMAnimationController advancedController;
        
        // 状态
        private string currentAnimation = "";
        
        private void Start()
        {
            // 获取组件
            animator = GetComponent<Animator>();
            advancedController = GetComponent<VRMAnimationController>();
            
            // 检查Animator
            if (animator == null)
            {
                Debug.LogError("[SimpleVRMAnimator] 未找到Animator组件");
                return;
            }
            
            // 检查动画控制器
            if (animator.runtimeAnimatorController == null)
            {
                // 尝试从Resources加载
                RuntimeAnimatorController controller = Resources.Load<RuntimeAnimatorController>("BaseAnimator");
                
                if (controller != null)
                {
                    animator.runtimeAnimatorController = controller;
                    Debug.Log("[SimpleVRMAnimator] 已加载BaseAnimator控制器");
                }
                else
                {
                    Debug.LogError("[SimpleVRMAnimator] 未找到动画控制器，请确保Resources文件夹中有BaseAnimator.controller文件");
                }
            }
            
            // 播放默认动画
            PlayAnimation(idleAnimationName);
        }
        
        private void Update()
        {
            // 检测按键输入
            if (Input.GetKey(walkKey))
            {
                if (Input.GetKey(runKey))
                {
                    PlayAnimation(runAnimationName);
                }
                else
                {
                    PlayAnimation(walkAnimationName);
                }
            }
            else if (Input.GetKeyDown(jumpKey))
            {
                PlayAnimation(jumpAnimationName);
            }
            else if (Input.GetKeyDown(danceKey))
            {
                PlayAnimation(danceAnimationName);
            }
            else if (currentAnimation != idleAnimationName && 
                     !animator.GetCurrentAnimatorStateInfo(0).IsName(jumpAnimationName) &&
                     !animator.GetCurrentAnimatorStateInfo(0).IsName(danceAnimationName))
            {
                PlayAnimation(idleAnimationName);
            }
        }
        
        /// <summary>
        /// 播放指定名称的动画
        /// </summary>
        public void PlayAnimation(string animationName)
        {
            if (string.IsNullOrEmpty(animationName) || currentAnimation == animationName)
            {
                return;
            }
            
            // 使用高级控制器（如果可用）
            if (advancedController != null)
            {
                advancedController.PlayAnimation(animationName);
            }
            // 否则使用基础Animator
            else if (animator != null)
            {
                animator.Play(animationName);
            }
            
            currentAnimation = animationName;
            Debug.Log($"[SimpleVRMAnimator] 播放动画: {animationName}");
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
        /// 触发动画参数
        /// </summary>
        public void TriggerAnimatorParameter(string paramName)
        {
            if (animator != null)
            {
                animator.SetTrigger(paramName);
            }
        }
    }
}
