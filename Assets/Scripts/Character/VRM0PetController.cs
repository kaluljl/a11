using UnityEngine;

namespace VirtualCharacter.Character
{
    /// <summary>
    /// VRM0宠物控制器 - 兼容VRM 0.x版本的桌面宠物控制器
    /// 使用运行时检测，避免编译时依赖
    /// </summary>
    public class VRM0PetController : MonoBehaviour
    {
        [Header("VRM状态")]
        [SerializeField] private bool _vrmDetected = false;
        [SerializeField] private string _vrmVersion = "未检测";

        [Header("表情配置")]
        [SerializeField] private float _expressionDuration = 2f;
        [SerializeField] private float _blinkInterval = 3f;

        [Header("动画配置")]
        [SerializeField] private bool _enableAutoAnimation = true;
        [SerializeField] private float _idleAnimationSpeed = 1f;

        // VRM组件缓存（运行时检测）
        private Component _vrmBlendShapeProxy;
        private Component _vrmLookAtHead;
        private Component _vrmFirstPerson;
        private Component _vrmMeta;
        private Animator _animator;

        // 状态
        private bool _isInitialized = false;
        private float _lastBlinkTime;
        private Vector3 _originalPosition;
        private Quaternion _originalRotation;
        private Vector3 _originalScale;

        // 表情状态
        private string _currentExpression = "neutral";
        private bool _isPlayingExpression = false;

        public bool IsVRMReady => _vrmDetected && _vrmBlendShapeProxy != null;
        public string CurrentExpression => _currentExpression;

        private void Awake()
        {
            // 保存原始变换
            _originalPosition = transform.position;
            _originalRotation = transform.rotation;
            _originalScale = transform.localScale;
        }

        private void Start()
        {
            InitializeVRM();
            _lastBlinkTime = Time.time;
        }

        private void Update()
        {
            if (!_isInitialized) return;

            if (_enableAutoAnimation)
            {
                HandleAutoAnimation();
            }

            HandleAutoBlink();
        }

        /// <summary>
        /// 初始化VRM组件
        /// </summary>
        private void InitializeVRM()
        {
            Debug.Log("[VRM0PetController] 开始初始化VRM组件...");

            // 检测VRM组件
            DetectVRMComponents();

            // 设置初始状态
            if (_vrmDetected)
            {
                SetupVRMFeatures();
                Debug.Log($"[VRM0PetController] ✅ VRM初始化成功 - 版本: {_vrmVersion}");
            }
            else
            {
                SetupFallbackFeatures();
                Debug.Log("[VRM0PetController] ⚠️ 未检测到VRM组件，使用备用模式");
            }

            _isInitialized = true;
        }

        /// <summary>
        /// 检测VRM组件
        /// </summary>
        private void DetectVRMComponents()
        {
            // 检测VRM 0.x组件
            _vrmBlendShapeProxy = GetVRMComponent("VRMBlendShapeProxy");
            _vrmLookAtHead = GetVRMComponent("VRMLookAtHead");
            _vrmFirstPerson = GetVRMComponent("VRMFirstPerson");
            _vrmMeta = GetVRMComponent("VRMMeta");

            // 检测Animator
            _animator = GetComponent<Animator>();

            // 判断VRM状态
            _vrmDetected = _vrmBlendShapeProxy != null || _vrmMeta != null;

            if (_vrmDetected)
            {
                _vrmVersion = "VRM 0.x";
                Debug.Log("[VRM0PetController] ✅ 检测到VRM 0.x组件");
                
                if (_vrmBlendShapeProxy != null)
                    Debug.Log("[VRM0PetController] ✅ VRMBlendShapeProxy 可用");
                if (_vrmLookAtHead != null)
                    Debug.Log("[VRM0PetController] ✅ VRMLookAtHead 可用");
                if (_animator != null)
                    Debug.Log("[VRM0PetController] ✅ Animator 可用");
            }
        }

        /// <summary>
        /// 获取VRM组件（使用反射）
        /// </summary>
        private Component GetVRMComponent(string componentName)
        {
            // 尝试多种可能的命名空间
            string[] namespaces = { "VRM", "UniVRM", "" };
            
            foreach (string ns in namespaces)
            {
                string fullTypeName = string.IsNullOrEmpty(ns) ? componentName : $"{ns}.{componentName}";
                
                Component comp = GetComponent(fullTypeName);
                if (comp != null)
                {
                    Debug.Log($"[VRM0PetController] 找到组件: {fullTypeName}");
                    return comp;
                }
            }

            return null;
        }

        /// <summary>
        /// 设置VRM功能
        /// </summary>
        private void SetupVRMFeatures()
        {
            // 设置默认表情
            SetVRMExpression("neutral", 1.0f);

            // 配置视线跟踪
            if (_vrmLookAtHead != null)
            {
                Debug.Log("[VRM0PetController] 视线跟踪已启用");
            }
        }

        /// <summary>
        /// 设置备用功能
        /// </summary>
        private void SetupFallbackFeatures()
        {
            Debug.Log("[VRM0PetController] 使用备用动画系统");
        }

        /// <summary>
        /// 处理自动动画
        /// </summary>
        private void HandleAutoAnimation()
        {
            if (_isPlayingExpression) return;

            // 简单的呼吸动画
            float breathe = Mathf.Sin(Time.time * _idleAnimationSpeed) * 0.02f;
            transform.localScale = _originalScale + Vector3.one * breathe;

            // 轻微摇摆
            float sway = Mathf.Sin(Time.time * _idleAnimationSpeed * 0.3f) * 2f;
            transform.rotation = _originalRotation * Quaternion.Euler(0, sway, 0);
        }

        /// <summary>
        /// 处理自动眨眼
        /// </summary>
        private void HandleAutoBlink()
        {
            if (Time.time - _lastBlinkTime > _blinkInterval)
            {
                PlayBlink();
                _lastBlinkTime = Time.time + Random.Range(-1f, 2f);
            }
        }

        #region 表情控制

        /// <summary>
        /// 播放VRM表情
        /// </summary>
        public void PlayExpression(string expressionName, float weight = 1.0f, float duration = 0f)
        {
            if (_isPlayingExpression) return;

            _currentExpression = expressionName;

            if (IsVRMReady)
            {
                if (duration > 0)
                {
                    StartCoroutine(PlayVRMExpressionCoroutine(expressionName, weight, duration));
                }
                else
                {
                    SetVRMExpression(expressionName, weight);
                }
            }
            else
            {
                // 备用表情动画
                PlayFallbackExpression(expressionName, duration);
            }

            Debug.Log($"[VRM0PetController] 播放表情: {expressionName}");
        }

        /// <summary>
        /// 设置VRM表情（即时）
        /// </summary>
        private void SetVRMExpression(string expressionName, float weight)
        {
            if (_vrmBlendShapeProxy == null) return;

            try
            {
                // 使用反射调用SetValue方法
                var setValueMethod = _vrmBlendShapeProxy.GetType().GetMethod("SetValue");
                if (setValueMethod != null)
                {
                    // 尝试不同的参数类型
                    var parameters = setValueMethod.GetParameters();
                    
                    if (parameters.Length >= 2)
                    {
                        // 根据参数类型调用
                        if (parameters[0].ParameterType == typeof(string))
                        {
                            setValueMethod.Invoke(_vrmBlendShapeProxy, new object[] { expressionName, weight });
                        }
                        else
                        {
                            // 可能需要BlendShapeKey类型
                            Debug.LogWarning($"[VRM0PetController] 需要特殊的参数类型: {parameters[0].ParameterType}");
                        }
                    }
                }
            }
            catch (System.Exception ex)
            {
                Debug.LogWarning($"[VRM0PetController] VRM表情设置失败: {ex.Message}");
            }
        }

        /// <summary>
        /// VRM表情协程
        /// </summary>
        private System.Collections.IEnumerator PlayVRMExpressionCoroutine(string expressionName, float targetWeight, float duration)
        {
            _isPlayingExpression = true;

            // 设置表情
            SetVRMExpression(expressionName, targetWeight);
            
            // 等待持续时间
            yield return new WaitForSeconds(duration);
            
            // 回到中性
            SetVRMExpression("neutral", 1.0f);
            
            _isPlayingExpression = false;
        }

        /// <summary>
        /// 备用表情动画
        /// </summary>
        private void PlayFallbackExpression(string expressionName, float duration)
        {
            switch (expressionName.ToLower())
            {
                case "happy":
                case "joy":
                    StartCoroutine(HappyAnimation(duration));
                    break;
                case "sad":
                case "sorrow":
                    StartCoroutine(SadAnimation(duration));
                    break;
                case "angry":
                    StartCoroutine(AngryAnimation(duration));
                    break;
                case "surprised":
                    StartCoroutine(SurprisedAnimation(duration));
                    break;
                default:
                    StartCoroutine(NeutralAnimation(duration));
                    break;
            }
        }

        /// <summary>
        /// 播放眨眼
        /// </summary>
        public void PlayBlink()
        {
            if (IsVRMReady)
            {
                StartCoroutine(VRMBlinkCoroutine());
            }
            else
            {
                StartCoroutine(FallbackBlinkAnimation());
            }
        }

        #endregion

        #region 动画协程

        private System.Collections.IEnumerator VRMBlinkCoroutine()
        {
            SetVRMExpression("Blink", 1.0f);
            yield return new WaitForSeconds(0.1f);
            SetVRMExpression("Blink", 0.0f);
        }

        private System.Collections.IEnumerator HappyAnimation(float duration)
        {
            _isPlayingExpression = true;
            
            // 快速弹跳
            Vector3 originalPos = transform.position;
            for (int i = 0; i < 3; i++)
            {
                transform.position = originalPos + Vector3.up * 0.1f;
                yield return new WaitForSeconds(0.1f);
                transform.position = originalPos;
                yield return new WaitForSeconds(0.1f);
            }
            
            if (duration > 0.6f)
                yield return new WaitForSeconds(duration - 0.6f);
                
            _isPlayingExpression = false;
        }

        private System.Collections.IEnumerator SadAnimation(float duration)
        {
            _isPlayingExpression = true;
            
            Vector3 originalPos = transform.position;
            Vector3 sadPos = originalPos + Vector3.down * 0.2f;
            
            // 缓慢下沉
            float moveTime = 0.5f;
            float elapsedTime = 0f;
            
            while (elapsedTime < moveTime)
            {
                elapsedTime += Time.deltaTime;
                transform.position = Vector3.Lerp(originalPos, sadPos, elapsedTime / moveTime);
                yield return null;
            }
            
            if (duration > moveTime)
                yield return new WaitForSeconds(duration - moveTime * 2);
            
            // 回到原位
            elapsedTime = 0f;
            while (elapsedTime < moveTime)
            {
                elapsedTime += Time.deltaTime;
                transform.position = Vector3.Lerp(sadPos, originalPos, elapsedTime / moveTime);
                yield return null;
            }
            
            transform.position = originalPos;
            _isPlayingExpression = false;
        }

        private System.Collections.IEnumerator AngryAnimation(float duration)
        {
            _isPlayingExpression = true;
            
            Quaternion originalRot = transform.rotation;
            
            // 快速摇摆
            for (int i = 0; i < 8; i++)
            {
                float angle = (i % 2 == 0) ? 15f : -15f;
                transform.rotation = originalRot * Quaternion.Euler(0, 0, angle);
                yield return new WaitForSeconds(0.1f);
            }
            
            transform.rotation = originalRot;
            
            if (duration > 0.8f)
                yield return new WaitForSeconds(duration - 0.8f);
                
            _isPlayingExpression = false;
        }

        private System.Collections.IEnumerator SurprisedAnimation(float duration)
        {
            _isPlayingExpression = true;
            
            Vector3 originalScale = transform.localScale;
            Vector3 surprisedScale = originalScale * 1.2f;
            
            // 突然放大
            transform.localScale = surprisedScale;
            yield return new WaitForSeconds(0.2f);
            
            // 缓慢恢复
            float recoverTime = 0.5f;
            float elapsedTime = 0f;
            
            while (elapsedTime < recoverTime)
            {
                elapsedTime += Time.deltaTime;
                transform.localScale = Vector3.Lerp(surprisedScale, originalScale, elapsedTime / recoverTime);
                yield return null;
            }
            
            transform.localScale = originalScale;
            
            if (duration > 0.7f)
                yield return new WaitForSeconds(duration - 0.7f);
                
            _isPlayingExpression = false;
        }

        private System.Collections.IEnumerator NeutralAnimation(float duration)
        {
            _isPlayingExpression = true;
            
            // 轻微点头
            Quaternion originalRot = transform.rotation;
            Quaternion nodRot = originalRot * Quaternion.Euler(10f, 0, 0);
            
            float nodTime = 0.3f;
            float elapsedTime = 0f;
            
            // 点头
            while (elapsedTime < nodTime)
            {
                elapsedTime += Time.deltaTime;
                transform.rotation = Quaternion.Lerp(originalRot, nodRot, elapsedTime / nodTime);
                yield return null;
            }
            
            // 抬头
            elapsedTime = 0f;
            while (elapsedTime < nodTime)
            {
                elapsedTime += Time.deltaTime;
                transform.rotation = Quaternion.Lerp(nodRot, originalRot, elapsedTime / nodTime);
                yield return null;
            }
            
            transform.rotation = originalRot;
            
            if (duration > 0.6f)
                yield return new WaitForSeconds(duration - 0.6f);
                
            _isPlayingExpression = false;
        }

        private System.Collections.IEnumerator FallbackBlinkAnimation()
        {
            Vector3 originalScale = transform.localScale;
            Vector3 blinkScale = new Vector3(originalScale.x, originalScale.y * 0.8f, originalScale.z);
            
            transform.localScale = blinkScale;
            yield return new WaitForSeconds(0.1f);
            transform.localScale = originalScale;
        }

        #endregion

        #region 公共接口

        /// <summary>
        /// 快捷表情方法
        /// </summary>
        public void ShowHappy() => PlayExpression("Joy", 1.0f, _expressionDuration);
        public void ShowSad() => PlayExpression("Sorrow", 1.0f, _expressionDuration);
        public void ShowAngry() => PlayExpression("Angry", 1.0f, _expressionDuration);
        public void ShowSurprised() => PlayExpression("Surprised", 1.0f, 1f);
        public void ShowNeutral() => PlayExpression("Neutral", 1.0f, 0f);

        /// <summary>
        /// 重置到原始状态
        /// </summary>
        public void ResetToOriginal()
        {
            StopAllCoroutines();
            _isPlayingExpression = false;
            
            transform.position = _originalPosition;
            transform.rotation = _originalRotation;
            transform.localScale = _originalScale;
            
            if (IsVRMReady)
            {
                SetVRMExpression("neutral", 1.0f);
            }
        }

        /// <summary>
        /// 设置自动动画
        /// </summary>
        public void SetAutoAnimation(bool enabled)
        {
            _enableAutoAnimation = enabled;
        }

        /// <summary>
        /// 获取VRM信息
        /// </summary>
        public string GetVRMInfo()
        {
            if (!_vrmDetected)
                return "未检测到VRM组件";
                
            string info = $"VRM版本: {_vrmVersion}\n";
            info += $"BlendShapeProxy: {(_vrmBlendShapeProxy != null ? "✅" : "❌")}\n";
            info += $"LookAtHead: {(_vrmLookAtHead != null ? "✅" : "❌")}\n";
            info += $"Animator: {(_animator != null ? "✅" : "❌")}";
            
            return info;
        }

        #endregion

        private void OnValidate()
        {
            if (Application.isPlaying && _isInitialized)
            {
                // 在Inspector中更新参数时重新检测
                DetectVRMComponents();
            }
        }
    }
}
