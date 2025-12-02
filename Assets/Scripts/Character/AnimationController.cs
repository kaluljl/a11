using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using VirtualCharacter.Utils;

namespace VirtualCharacter.Character
{
    /// <summary>
    /// 动画控制器 - 负责虚拟人物的动画播放、表情控制、动作触发
    /// 支持2D帧动画和3D骨骼动画
    /// </summary>
    public class AnimationController : MonoBehaviour
    {
        [Header("动画配置")]
        [SerializeField] private Animator _animator;
        [SerializeField] private AnimationType _animationType = AnimationType.Animator3D;

        [Header("2D帧动画配置")]
        [SerializeField] private SpriteRenderer _spriteRenderer;
        [SerializeField] private float _frameRate = 24f;

        private Dictionary<string, AnimationClipData> _animationClips = new Dictionary<string, AnimationClipData>();
        private AnimationClipData _currentClip;
        private Coroutine _playCoroutine;
        private AnimationState _currentState = AnimationState.Idle;

        /// <summary>
        /// 当前动画状态
        /// </summary>
        public AnimationState CurrentState => _currentState;

        private void Awake()
        {
            Initialize();
        }

        /// <summary>
        /// 初始化动画系统
        /// </summary>
        private void Initialize()
        {
            if (_animationType == AnimationType.Animator3D && _animator == null)
            {
                _animator = GetComponent<Animator>();
            }

            if (_animationType == AnimationType.Sprite2D && _spriteRenderer == null)
            {
                _spriteRenderer = GetComponent<SpriteRenderer>();
            }

            LoadAnimations();
            Debug.Log("[AnimationController] 动画系统初始化完成");
        }

        /// <summary>
        /// 加载动画资源
        /// </summary>
        private void LoadAnimations()
        {
            // TODO: 从Resources或AssetBundle加载动画资源
            Debug.Log("[AnimationController] 加载动画资源");
        }

        /// <summary>
        /// 播放动画
        /// </summary>
        /// <param name="animationName">动画名称</param>
        /// <param name="loop">是否循环</param>
        public void PlayAnimation(string animationName, bool loop = false)
        {
            if (_animationType == AnimationType.Animator3D)
            {
                PlayAnimator3D(animationName);
            }
            else
            {
                PlaySprite2D(animationName, loop);
            }
        }

        /// <summary>
        /// 播放3D动画（Animator）
        /// </summary>
        private void PlayAnimator3D(string animationName)
        {
            if (_animator == null)
            {
                Debug.LogError("[AnimationController] Animator组件未找到");
                return;
            }

            _animator.Play(animationName);
            UpdateAnimationState(animationName);
        }

        /// <summary>
        /// 播放2D帧动画
        /// </summary>
        private void PlaySprite2D(string animationName, bool loop)
        {
            if (!_animationClips.TryGetValue(animationName, out AnimationClipData clip))
            {
                Debug.LogWarning($"[AnimationController] 动画不存在: {animationName}");
                return;
            }

            if (_playCoroutine != null)
            {
                StopCoroutine(_playCoroutine);
            }

            _currentClip = clip;
            _playCoroutine = StartCoroutine(PlayFrameAnimation(clip, loop));
            UpdateAnimationState(animationName);
        }

        /// <summary>
        /// 播放帧动画协程
        /// </summary>
        private IEnumerator PlayFrameAnimation(AnimationClipData clip, bool loop)
        {
            int frameIndex = 0;
            float frameTime = 1f / _frameRate;

            do
            {
                if (clip.Frames == null || clip.Frames.Length == 0)
                {
                    Debug.LogError("[AnimationController] 动画帧数据为空");
                    yield break;
                }

                _spriteRenderer.sprite = clip.Frames[frameIndex];
                frameIndex = (frameIndex + 1) % clip.Frames.Length;

                yield return new WaitForSeconds(frameTime);

            } while (loop || frameIndex > 0);
        }

        /// <summary>
        /// 播放表情动画
        /// </summary>
        public void PlayExpression(Expression expression)
        {
            string animationName = expression switch
            {
                Expression.Happy => "Expr_Happy",
                Expression.Sad => "Expr_Sad",
                Expression.Angry => "Expr_Angry",
                Expression.Surprised => "Expr_Surprised",
                Expression.Shy => "Expr_Shy",
                _ => "Expr_Neutral"
            };

            PlayAnimation(animationName);
            Debug.Log($"[AnimationController] 播放表情: {expression}");
        }

        /// <summary>
        /// 播放动作
        /// </summary>
        public void PlayAction(CharacterAction action)
        {
            string animationName = action switch
            {
                CharacterAction.Wave => "Action_Wave",
                CharacterAction.Nod => "Action_Nod",
                CharacterAction.Heart => "Action_Heart",
                CharacterAction.Jump => "Action_Jump",
                _ => "Action_Idle"
            };

            PlayAnimation(animationName);
            Debug.Log($"[AnimationController] 播放动作: {action}");
        }

        /// <summary>
        /// 停止当前动画
        /// </summary>
        public void StopAnimation()
        {
            if (_playCoroutine != null)
            {
                StopCoroutine(_playCoroutine);
                _playCoroutine = null;
            }

            _currentState = AnimationState.Idle;
        }

        /// <summary>
        /// 更新动画状态
        /// </summary>
        private void UpdateAnimationState(string animationName)
        {
            if (animationName.Contains("Idle"))
                _currentState = AnimationState.Idle;
            else if (animationName.Contains("Walk") || animationName.Contains("Move"))
                _currentState = AnimationState.Moving;
            else if (animationName.Contains("Talk") || animationName.Contains("Speak"))
                _currentState = AnimationState.Talking;
            else if (animationName.Contains("Action"))
                _currentState = AnimationState.Action;
        }
    }

    /// <summary>
    /// 动画类型
    /// </summary>
    public enum AnimationType
    {
        Animator3D,  // 3D骨骼动画
        Sprite2D     // 2D帧动画
    }

    /// <summary>
    /// 动画状态
    /// </summary>
    public enum AnimationState
    {
        Idle,
        Moving,
        Talking,
        Action
    }

    /// <summary>
    /// 表情枚举
    /// </summary>
    public enum Expression
    {
        Neutral,
        Happy,
        Sad,
        Angry,
        Surprised,
        Shy
    }

    /// <summary>
    /// 动作枚举
    /// </summary>
    public enum CharacterAction
    {
        Idle,
        Wave,
        Nod,
        Heart,
        Jump
    }

    /// <summary>
    /// 动画片段数据
    /// </summary>
    [System.Serializable]
    public class AnimationClipData
    {
        public string Name;
        public Sprite[] Frames;
    }
}
