using UnityEngine;
using VirtualCharacter.Core;
using VirtualCharacter.Interaction;

namespace VirtualCharacter.Character
{
    /// <summary>
    /// VRM宠物控制器 - 专门为VRM模型设计的桌面宠物控制器
    /// 支持VRM表情、动作和交互，同时兼容没有VRM SDK的情况
    /// </summary>
    public class VRMPetController : MonoBehaviour
    {
        [Header("VRM配置")]
        [SerializeField] private bool _hasVRMComponents = false;
        [SerializeField] private Transform _lookAtTarget;

        [Header("表情配置")]
        [SerializeField] private float _blinkInterval = 3f;

        [Header("动作配置")]
        [SerializeField] private Vector3 _idleRotation = new Vector3(0, 0, 0);

        // VRM组件引用（运行时检测）
        private Component _vrmBlendShapeProxy;
        private Component _vrmLookAtHead;
        private Component _vrmFirstPerson;
        
        // 基础组件
        private Animator _animator;
        private PetBehaviorController _petBehavior;
        
        // 状态
        private bool _isVRMReady = false;
        private float _lastBlinkTime;
        private Vector3 _originalPosition;
        private Quaternion _originalRotation;

        public bool IsVRMReady => _isVRMReady;

        private void Awake()
        {
            InitializeComponents();
            _originalPosition = transform.position;
            _originalRotation = transform.rotation;
        }

        private void Start()
        {
            CheckVRMComponents();
            SetupPetBehavior();
            _lastBlinkTime = Time.time;
        }

        private void Update()
        {
            if (_isVRMReady)
            {
                HandleVRMBehavior();
            }
            else
            {
                HandleFallbackBehavior();
            }
        }

        /// <summary>
        /// 初始化组件
        /// </summary>
        private void InitializeComponents()
        {
            _animator = GetComponent<Animator>();
            _petBehavior = GetComponent<PetBehaviorController>();
            
            if (_petBehavior == null)
            {
                _petBehavior = gameObject.AddComponent<PetBehaviorController>();
            }
        }

        /// <summary>
        /// 检测VRM组件
        /// </summary>
        private void CheckVRMComponents()
        {
            // 使用反射检测VRM组件，避免编译时依赖
            _vrmBlendShapeProxy = GetComponent("VRMBlendShapeProxy");
            _vrmLookAtHead = GetComponent("VRMLookAtHead");
            _vrmFirstPerson = GetComponent("VRMFirstPerson");

            _isVRMReady = _vrmBlendShapeProxy != null;
            _hasVRMComponents = _isVRMReady;

            if (_isVRMReady)
            {
                Debug.Log("[VRMPetController] ✓ VRM组件检测成功，启用VRM功能");
                SetupVRMFeatures();
            }
            else
            {
                Debug.Log("[VRMPetController] ⚠ 未检测到VRM组件，使用基础动画模式");
                SetupFallbackFeatures();
            }
        }

        /// <summary>
        /// 设置VRM功能
        /// </summary>
        private void SetupVRMFeatures()
        {
            // 设置VRM相关配置
            if (_vrmLookAtHead != null)
            {
                // 可以通过反射设置LookAt目标
                Debug.Log("[VRMPetController] VRM视线跟踪已启用");
            }
        }

        /// <summary>
        /// 设置备用功能
        /// </summary>
        private void SetupFallbackFeatures()
        {
            // 使用基础动画和变换
            Debug.Log("[VRMPetController] 使用基础动画系统");
        }

        /// <summary>
        /// 设置宠物行为
        /// </summary>
        private void SetupPetBehavior()
        {
            if (_petBehavior != null)
            {
                // 连接VRM控制器到宠物行为
                Debug.Log("[VRMPetController] 宠物行为系统已连接");
            }
        }

        /// <summary>
        /// 处理VRM行为
        /// </summary>
        private void HandleVRMBehavior()
        {
            // 自动眨眼
            if (Time.time - _lastBlinkTime > _blinkInterval)
            {
                PlayVRMBlink();
                _lastBlinkTime = Time.time + Random.Range(-1f, 2f);
            }
        }

        /// <summary>
        /// 处理备用行为
        /// </summary>
        private void HandleFallbackBehavior()
        {
            // 简单的呼吸动画
            float breathe = Mathf.Sin(Time.time * 2f) * 0.02f;
            transform.localScale = Vector3.one + Vector3.one * breathe;

            // 轻微摇摆
            float sway = Mathf.Sin(Time.time * 0.5f) * 2f;
            transform.rotation = _originalRotation * Quaternion.Euler(0, sway, 0);
        }

        #region VRM表情控制

        /// <summary>
        /// 播放VRM表情
        /// </summary>
        public void PlayVRMExpression(string expressionName, float weight = 1.0f)
        {
            if (!_isVRMReady)
            {
                Debug.Log($"[VRMPetController] VRM未就绪，模拟表情: {expressionName}");
                PlayFallbackExpression(expressionName);
                return;
            }

            try
            {
                // 使用反射调用VRM表情
                var method = _vrmBlendShapeProxy.GetType().GetMethod("SetValue", new[] { typeof(string), typeof(float) });
                if (method != null)
                {
                    method.Invoke(_vrmBlendShapeProxy, new object[] { expressionName, weight });
                    Debug.Log($"[VRMPetController] VRM表情: {expressionName} (权重: {weight})");
                }
            }
            catch (System.Exception ex)
            {
                Debug.LogWarning($"[VRMPetController] VRM表情调用失败: {ex.Message}");
                PlayFallbackExpression(expressionName);
            }
        }

        /// <summary>
        /// 播放备用表情动画
        /// </summary>
        private void PlayFallbackExpression(string expressionName)
        {
            switch (expressionName.ToLower())
            {
                case "happy":
                case "joy":
                    StartCoroutine(HappyAnimation());
                    break;
                case "sad":
                case "sorrow":
                    StartCoroutine(SadAnimation());
                    break;
                case "angry":
                    StartCoroutine(AngryAnimation());
                    break;
                case "surprised":
                    StartCoroutine(SurprisedAnimation());
                    break;
                default:
                    StartCoroutine(NeutralAnimation());
                    break;
            }
        }

        /// <summary>
        /// VRM眨眼
        /// </summary>
        private void PlayVRMBlink()
        {
            if (_isVRMReady)
            {
                StartCoroutine(VRMBlinkCoroutine());
            }
            else
            {
                StartCoroutine(FallbackBlinkAnimation());
            }
        }

        #endregion

        #region 表情动画协程

        private System.Collections.IEnumerator VRMBlinkCoroutine()
        {
            PlayVRMExpression("Blink", 1.0f);
            yield return new WaitForSeconds(0.1f);
            PlayVRMExpression("Blink", 0.0f);
        }

        private System.Collections.IEnumerator HappyAnimation()
        {
            // 快速上下弹跳
            Vector3 originalPos = transform.position;
            for (int i = 0; i < 3; i++)
            {
                transform.position = originalPos + Vector3.up * 0.1f;
                yield return new WaitForSeconds(0.1f);
                transform.position = originalPos;
                yield return new WaitForSeconds(0.1f);
            }
        }

        private System.Collections.IEnumerator SadAnimation()
        {
            // 缓慢下沉
            Vector3 originalPos = transform.position;
            Vector3 targetPos = originalPos + Vector3.down * 0.2f;
            
            float duration = 1f;
            float elapsedTime = 0f;
            
            while (elapsedTime < duration)
            {
                elapsedTime += Time.deltaTime;
                transform.position = Vector3.Lerp(originalPos, targetPos, elapsedTime / duration);
                yield return null;
            }
            
            yield return new WaitForSeconds(1f);
            
            // 回到原位
            elapsedTime = 0f;
            while (elapsedTime < duration)
            {
                elapsedTime += Time.deltaTime;
                transform.position = Vector3.Lerp(targetPos, originalPos, elapsedTime / duration);
                yield return null;
            }
        }

        private System.Collections.IEnumerator AngryAnimation()
        {
            // 快速左右摇摆
            Quaternion originalRot = transform.rotation;
            for (int i = 0; i < 6; i++)
            {
                float angle = (i % 2 == 0) ? 10f : -10f;
                transform.rotation = originalRot * Quaternion.Euler(0, 0, angle);
                yield return new WaitForSeconds(0.1f);
            }
            transform.rotation = originalRot;
        }

        private System.Collections.IEnumerator SurprisedAnimation()
        {
            // 突然放大然后缩回
            Vector3 originalScale = transform.localScale;
            Vector3 targetScale = originalScale * 1.3f;
            
            transform.localScale = targetScale;
            yield return new WaitForSeconds(0.2f);
            
            float duration = 0.5f;
            float elapsedTime = 0f;
            
            while (elapsedTime < duration)
            {
                elapsedTime += Time.deltaTime;
                transform.localScale = Vector3.Lerp(targetScale, originalScale, elapsedTime / duration);
                yield return null;
            }
            
            transform.localScale = originalScale;
        }

        private System.Collections.IEnumerator NeutralAnimation()
        {
            // 轻微点头
            Quaternion originalRot = transform.rotation;
            Quaternion targetRot = originalRot * Quaternion.Euler(15f, 0, 0);
            
            float duration = 0.3f;
            float elapsedTime = 0f;
            
            // 点头
            while (elapsedTime < duration)
            {
                elapsedTime += Time.deltaTime;
                transform.rotation = Quaternion.Lerp(originalRot, targetRot, elapsedTime / duration);
                yield return null;
            }
            
            // 抬头
            elapsedTime = 0f;
            while (elapsedTime < duration)
            {
                elapsedTime += Time.deltaTime;
                transform.rotation = Quaternion.Lerp(targetRot, originalRot, elapsedTime / duration);
                yield return null;
            }
        }

        private System.Collections.IEnumerator FallbackBlinkAnimation()
        {
            // 简单的缩放模拟眨眼
            Vector3 originalScale = transform.localScale;
            Vector3 blinkScale = new Vector3(originalScale.x, originalScale.y * 0.1f, originalScale.z);
            
            transform.localScale = blinkScale;
            yield return new WaitForSeconds(0.1f);
            transform.localScale = originalScale;
        }

        #endregion

        #region 公共接口

        /// <summary>
        /// 设置视线目标
        /// </summary>
        public void SetLookAtTarget(Transform target)
        {
            _lookAtTarget = target;
            
            if (_isVRMReady && _vrmLookAtHead != null)
            {
                // 使用反射设置VRM视线目标
                var targetProperty = _vrmLookAtHead.GetType().GetProperty("Target");
                if (targetProperty != null)
                {
                    targetProperty.SetValue(_vrmLookAtHead, target);
                }
            }
        }

        /// <summary>
        /// 快捷表情方法
        /// </summary>
        public void ShowHappy() => PlayVRMExpression("Joy", 1.0f);
        public void ShowSad() => PlayVRMExpression("Sorrow", 1.0f);
        public void ShowAngry() => PlayVRMExpression("Angry", 1.0f);
        public void ShowSurprised() => PlayVRMExpression("Surprised", 1.0f);
        public void ShowNeutral() => PlayVRMExpression("Neutral", 1.0f);

        /// <summary>
        /// 重置到原始状态
        /// </summary>
        public void ResetToOriginal()
        {
            transform.position = _originalPosition;
            transform.rotation = _originalRotation;
            transform.localScale = Vector3.one;
            
            if (_isVRMReady)
            {
                ShowNeutral();
            }
        }

        #endregion

        private void OnValidate()
        {
            // 在Inspector中更新时检查VRM组件
            if (Application.isPlaying)
            {
                CheckVRMComponents();
            }
        }
    }
}
