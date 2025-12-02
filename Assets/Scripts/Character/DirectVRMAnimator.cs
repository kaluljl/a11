using UnityEngine;

namespace VirtualCharacter.Character
{
    /// <summary>
    /// 直接VRM动画器 - 不依赖Animator Controller，直接播放动画剪辑
    /// </summary>
    [RequireComponent(typeof(Animator))]
    public class DirectVRMAnimator : MonoBehaviour
    {
        [Header("动画剪辑")]
        [SerializeField] private AnimationClip idleClip;
        [SerializeField] private AnimationClip walkClip;
        [SerializeField] private AnimationClip runClip;
        [SerializeField] private AnimationClip jumpClip;
        [SerializeField] private AnimationClip danceClip;
        
        [Header("控制设置")]
        [SerializeField] private KeyCode walkKey = KeyCode.W;
        [SerializeField] private KeyCode runKey = KeyCode.R;
        [SerializeField] private KeyCode jumpKey = KeyCode.Space;
        [SerializeField] private KeyCode danceKey = KeyCode.F;
        
        // 组件引用
        private Animator animator;
        private Animation legacyAnimation;
        
        // 状态
        private string currentAnimation = "";
        
        private void Start()
        {
            // 获取组件
            animator = GetComponent<Animator>();
            
            // 检查是否有Animation组件
            legacyAnimation = GetComponent<Animation>();
            if (legacyAnimation == null)
            {
                legacyAnimation = gameObject.AddComponent<Animation>();
            }
            
            // 添加动画剪辑到Animation组件
            AddClipToAnimation(idleClip, "Idle");
            AddClipToAnimation(walkClip, "Walk");
            AddClipToAnimation(runClip, "Run");
            AddClipToAnimation(jumpClip, "Jump");
            AddClipToAnimation(danceClip, "Dance");
            
            // 播放默认动画
            PlayAnimation("Idle");
        }
        
        private void Update()
        {
            // 检测按键输入
            if (Input.GetKey(walkKey))
            {
                if (Input.GetKey(runKey))
                {
                    PlayAnimation("Run");
                }
                else
                {
                    PlayAnimation("Walk");
                }
            }
            else if (Input.GetKeyDown(jumpKey))
            {
                PlayAnimation("Jump");
            }
            else if (Input.GetKeyDown(danceKey))
            {
                PlayAnimation("Dance");
            }
            else if (currentAnimation != "Idle" && 
                     !IsPlayingAnimation("Jump") && 
                     !IsPlayingAnimation("Dance"))
            {
                PlayAnimation("Idle");
            }
        }
        
        /// <summary>
        /// 添加动画剪辑到Animation组件
        /// </summary>
        private void AddClipToAnimation(AnimationClip clip, string name)
        {
            if (clip != null && legacyAnimation != null)
            {
                // 确保动画剪辑是Legacy类型
                if (!clip.legacy)
                {
                    Debug.LogWarning($"[DirectVRMAnimator] 动画剪辑 {name} 不是Legacy类型，无法直接播放");
                    return;
                }
                
                // 添加到Animation组件
                legacyAnimation.AddClip(clip, name);
                Debug.Log($"[DirectVRMAnimator] 已添加动画剪辑: {name}");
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
            
            // 使用Animation组件播放
            if (legacyAnimation != null && legacyAnimation.GetClip(animationName) != null)
            {
                legacyAnimation.Play(animationName);
                currentAnimation = animationName;
                Debug.Log($"[DirectVRMAnimator] 播放动画: {animationName}");
            }
            else
            {
                Debug.LogWarning($"[DirectVRMAnimator] 未找到动画剪辑: {animationName}");
            }
        }
        
        /// <summary>
        /// 检查是否正在播放指定动画
        /// </summary>
        private bool IsPlayingAnimation(string animationName)
        {
            if (legacyAnimation != null)
            {
                return legacyAnimation.IsPlaying(animationName);
            }
            return false;
        }
    }
}
