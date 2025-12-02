using UnityEngine;

namespace VirtualCharacter.Character
{
    /// <summary>
    /// 简单动画控制器 - 最简单的实现，只用于加载和使用BaseAnimator.controller
    /// </summary>
    [RequireComponent(typeof(Animator))]
    public class SimpleAnimator : MonoBehaviour
    {
        private Animator animator;
        
        private void Start()
        {
            // 获取Animator组件
            animator = GetComponent<Animator>();
            
            // 检查Animator Controller
            if (animator.runtimeAnimatorController == null)
            {
                // 尝试从Resources加载
                RuntimeAnimatorController controller = Resources.Load<RuntimeAnimatorController>("BaseAnimator");
                
                if (controller != null)
                {
                    animator.runtimeAnimatorController = controller;
                    Debug.Log("已加载BaseAnimator控制器");
                }
                else
                {
                    Debug.LogError("未找到BaseAnimator控制器，请确保Resources文件夹中有BaseAnimator.controller文件");
                }
            }
            
        }
        
        // 提供简单的动画播放方法
        public void PlayIdle() { if (animator) animator.Play("Idle"); }
        public void PlayWalk() { if (animator) animator.Play("Walk"); }
        public void PlayRun() { if (animator) animator.Play("Run"); }
        public void PlayJump() { if (animator) animator.Play("Jump"); }
        public void PlayDance() { if (animator) animator.Play("Dance"); }
        
        // 设置移动速度
        public void SetSpeed(float speed)
        {
            if (animator)
            {
                animator.SetFloat("Speed", speed);
            }
        }
        
        // 触发跳跃
        public void TriggerJump()
        {
            if (animator)
            {
                animator.SetTrigger("Jump");
            }
        }
        
        // 触发舞蹈
        public void TriggerDance()
        {
            if (animator)
            {
                animator.SetTrigger("Dance");
            }
        }
        
    }
}
