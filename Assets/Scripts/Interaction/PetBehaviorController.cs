using UnityEngine;
using VirtualCharacter.Core;
using VirtualCharacter.Character;

namespace VirtualCharacter.Interaction
{
    /// <summary>
    /// 宠物行为控制器 - 控制桌面宠物的各种行为和反应
    /// </summary>
    public class PetBehaviorController : MonoBehaviour
    {
        [Header("行为配置")]
        [SerializeField] private float _idleTime = 5f; // 空闲时间
        [SerializeField] private float _randomActionInterval = 10f; // 随机动作间隔
        [SerializeField] private bool _enableRandomBehavior = true;

        [Header("动画配置")]
        [SerializeField] private string[] _idleAnimations = { "Idle1", "Idle2", "Blink" };
        [SerializeField] private string[] _happyAnimations = { "Happy", "Jump", "Dance" };
        [SerializeField] private string[] _interactAnimations = { "Wave", "Nod", "Curious" };

        private MouseInteractionHandler _mouseHandler;
        private AnimationController _animationController;
        private SimpleVRMController _vrmController;
        private float _lastInteractionTime;
        private float _lastRandomActionTime;
        private bool _isPerformingAction = false;

        // 当前状态
        public enum PetState
        {
            Idle,       // 空闲
            Happy,      // 开心
            Curious,    // 好奇
            Sleeping,   // 睡觉
            Playing     // 玩耍
        }

        [SerializeField] private PetState _currentState = PetState.Idle;
        public PetState CurrentState => _currentState;

        private void Awake()
        {
            InitializeComponents();
        }

        private void Start()
        {
            SetupEventListeners();
            _lastInteractionTime = Time.time;
            _lastRandomActionTime = Time.time;
        }

        private void Update()
        {
            UpdateBehavior();
        }

        /// <summary>
        /// 初始化组件
        /// </summary>
        private void InitializeComponents()
        {
            _mouseHandler = FindObjectOfType<MouseInteractionHandler>();
            _animationController = GetComponent<AnimationController>();
            _vrmController = GetComponent<SimpleVRMController>();

            if (_mouseHandler == null)
            {
                Debug.LogWarning("[PetBehavior] 未找到MouseInteractionHandler组件");
            }
        }

        /// <summary>
        /// 设置事件监听
        /// </summary>
        private void SetupEventListeners()
        {
            if (_mouseHandler != null)
            {
                _mouseHandler.OnObjectClicked += OnPetClicked;
                _mouseHandler.OnObjectHoverEnter += OnPetHoverEnter;
                _mouseHandler.OnObjectHoverExit += OnPetHoverExit;
            }

            // 监听全局事件
            EventManager.Instance?.AddListener<GameObject>("OnObjectClicked", OnObjectClickedEvent);
            EventManager.Instance?.AddListener<object>("OnBackgroundClicked", OnBackgroundClickedEvent);
        }

        /// <summary>
        /// 更新行为逻辑
        /// </summary>
        private void UpdateBehavior()
        {
            if (_isPerformingAction) return;

            float timeSinceLastInteraction = Time.time - _lastInteractionTime;
            float timeSinceLastRandomAction = Time.time - _lastRandomActionTime;

            // 检查是否需要执行随机行为
            if (_enableRandomBehavior && timeSinceLastRandomAction > _randomActionInterval)
            {
                PerformRandomAction();
                _lastRandomActionTime = Time.time;
            }

            // 检查是否进入空闲状态
            if (timeSinceLastInteraction > _idleTime && _currentState != PetState.Idle)
            {
                SetState(PetState.Idle);
            }
        }

        /// <summary>
        /// 宠物被点击
        /// </summary>
        private void OnPetClicked(GameObject clickedObject)
        {
            if (clickedObject == gameObject)
            {
                HandlePetClick();
            }
        }

        /// <summary>
        /// 处理宠物点击
        /// </summary>
        private void HandlePetClick()
        {
            _lastInteractionTime = Time.time;
            
            Debug.Log("[PetBehavior] 宠物被点击了！");

            // 随机选择一个开心的反应
            PerformHappyReaction();

            // 设置状态为开心
            SetState(PetState.Happy);

            // 触发开心表情
            _vrmController?.ShowHappy();
        }

        /// <summary>
        /// 鼠标悬停进入
        /// </summary>
        private void OnPetHoverEnter(GameObject hoveredObject)
        {
            if (hoveredObject == gameObject)
            {
                Debug.Log("[PetBehavior] 鼠标悬停在宠物上");
                SetState(PetState.Curious);
                _vrmController?.ShowSurprised();
            }
        }

        /// <summary>
        /// 鼠标悬停离开
        /// </summary>
        private void OnPetHoverExit(GameObject hoveredObject)
        {
            if (hoveredObject == gameObject)
            {
                Debug.Log("[PetBehavior] 鼠标离开宠物");
                
                // 延迟返回空闲状态
                Invoke(nameof(ReturnToIdle), 1f);
            }
        }

        /// <summary>
        /// 对象被点击事件
        /// </summary>
        private void OnObjectClickedEvent(GameObject clickedObj)
        {
            if (clickedObj != gameObject)
            {
                // 其他对象被点击，宠物表现出好奇
                SetState(PetState.Curious);
                LookAtObject(clickedObj);
            }
        }

        /// <summary>
        /// 背景被点击事件
        /// </summary>
        private void OnBackgroundClickedEvent(object data)
        {
            Debug.Log("[PetBehavior] 背景被点击，宠物随机反应");
            PerformRandomReaction();
        }

        /// <summary>
        /// 执行开心反应
        /// </summary>
        private void PerformHappyReaction()
        {
            if (_happyAnimations.Length > 0)
            {
                string randomAnim = _happyAnimations[Random.Range(0, _happyAnimations.Length)];
                PlayAnimation(randomAnim);
            }

            // 添加一些随机的开心行为
            int randomReaction = Random.Range(0, 3);
            switch (randomReaction)
            {
                case 0:
                    StartCoroutine(JumpAnimation());
                    break;
                case 1:
                    StartCoroutine(SpinAnimation());
                    break;
                case 2:
                    StartCoroutine(BounceAnimation());
                    break;
            }
        }

        /// <summary>
        /// 执行随机动作
        /// </summary>
        private void PerformRandomAction()
        {
            if (_isPerformingAction) return;

            int randomAction = Random.Range(0, 5);
            
            switch (randomAction)
            {
                case 0:
                    // 随机眨眼或小动作
                    PlayIdleAnimation();
                    break;
                case 1:
                    // 看向随机方向
                    LookAtRandomDirection();
                    break;
                case 2:
                    // 轻微移动
                    StartCoroutine(RandomMovement());
                    break;
                case 3:
                    // 随机表情
                    ShowRandomExpression();
                    break;
                case 4:
                    // 伸懒腰动作
                    StartCoroutine(StretchAnimation());
                    break;
            }

            Debug.Log($"[PetBehavior] 执行随机动作: {randomAction}");
        }

        /// <summary>
        /// 执行随机反应
        /// </summary>
        private void PerformRandomReaction()
        {
            if (_interactAnimations.Length > 0)
            {
                string randomAnim = _interactAnimations[Random.Range(0, _interactAnimations.Length)];
                PlayAnimation(randomAnim);
            }
        }

        /// <summary>
        /// 播放空闲动画
        /// </summary>
        private void PlayIdleAnimation()
        {
            if (_idleAnimations.Length > 0)
            {
                string randomIdle = _idleAnimations[Random.Range(0, _idleAnimations.Length)];
                PlayAnimation(randomIdle);
            }
        }

        /// <summary>
        /// 播放动画
        /// </summary>
        private void PlayAnimation(string animationName)
        {
            _animationController?.PlayAnimation(animationName);
        }

        /// <summary>
        /// 看向对象
        /// </summary>
        private void LookAtObject(GameObject target)
        {
            if (target != null)
            {
                StartCoroutine(LookAtTarget(target.transform.position));
            }
        }

        /// <summary>
        /// 看向随机方向
        /// </summary>
        private void LookAtRandomDirection()
        {
            Vector3 randomDirection = new Vector3(
                Random.Range(-5f, 5f),
                Random.Range(-2f, 2f),
                Random.Range(-5f, 5f)
            );
            
            Vector3 targetPosition = transform.position + randomDirection;
            StartCoroutine(LookAtTarget(targetPosition));
        }

        /// <summary>
        /// 显示随机表情
        /// </summary>
        private void ShowRandomExpression()
        {
            if (_vrmController == null) return;

            int randomExpression = Random.Range(0, 4);
            switch (randomExpression)
            {
                case 0: _vrmController.ShowHappy(); break;
                case 1: _vrmController.ShowSurprised(); break;
                case 2: _vrmController.ShowNeutral(); break;
                case 3: /* 保持当前表情 */ break;
            }
        }

        /// <summary>
        /// 设置宠物状态
        /// </summary>
        public void SetState(PetState newState)
        {
            if (_currentState == newState) return;

            PetState oldState = _currentState;
            _currentState = newState;

            Debug.Log($"[PetBehavior] 状态变化: {oldState} → {newState}");

            // 根据状态播放相应动画
            OnStateChanged(oldState, newState);
        }

        /// <summary>
        /// 状态改变处理
        /// </summary>
        private void OnStateChanged(PetState oldState, PetState newState)
        {
            switch (newState)
            {
                case PetState.Idle:
                    PlayIdleAnimation();
                    _vrmController?.ShowNeutral();
                    break;
                case PetState.Happy:
                    _vrmController?.ShowHappy();
                    break;
                case PetState.Curious:
                    _vrmController?.ShowSurprised();
                    break;
            }
        }

        /// <summary>
        /// 返回空闲状态
        /// </summary>
        private void ReturnToIdle()
        {
            if (_currentState != PetState.Happy) // 如果不是在开心状态，才返回空闲
            {
                SetState(PetState.Idle);
            }
        }

        #region 动画协程

        /// <summary>
        /// 跳跃动画
        /// </summary>
        private System.Collections.IEnumerator JumpAnimation()
        {
            _isPerformingAction = true;
            Vector3 originalPos = transform.position;
            Vector3 jumpPos = originalPos + Vector3.up * 0.5f;

            // 上升
            float duration = 0.3f;
            float elapsedTime = 0f;

            while (elapsedTime < duration)
            {
                elapsedTime += Time.deltaTime;
                float t = elapsedTime / duration;
                transform.position = Vector3.Lerp(originalPos, jumpPos, t);
                yield return null;
            }

            // 下降
            elapsedTime = 0f;
            while (elapsedTime < duration)
            {
                elapsedTime += Time.deltaTime;
                float t = elapsedTime / duration;
                transform.position = Vector3.Lerp(jumpPos, originalPos, t);
                yield return null;
            }

            transform.position = originalPos;
            _isPerformingAction = false;
        }

        /// <summary>
        /// 旋转动画
        /// </summary>
        private System.Collections.IEnumerator SpinAnimation()
        {
            _isPerformingAction = true;
            float duration = 1f;
            float elapsedTime = 0f;
            Vector3 originalRotation = transform.eulerAngles;

            while (elapsedTime < duration)
            {
                elapsedTime += Time.deltaTime;
                float rotationY = (elapsedTime / duration) * 360f;
                transform.eulerAngles = originalRotation + new Vector3(0, rotationY, 0);
                yield return null;
            }

            transform.eulerAngles = originalRotation;
            _isPerformingAction = false;
        }

        /// <summary>
        /// 弹跳动画
        /// </summary>
        private System.Collections.IEnumerator BounceAnimation()
        {
            _isPerformingAction = true;
            Vector3 originalScale = transform.localScale;
            Vector3 bounceScale = originalScale * 1.2f;

            for (int i = 0; i < 3; i++)
            {
                // 放大
                float duration = 0.1f;
                float elapsedTime = 0f;

                while (elapsedTime < duration)
                {
                    elapsedTime += Time.deltaTime;
                    float t = elapsedTime / duration;
                    transform.localScale = Vector3.Lerp(originalScale, bounceScale, t);
                    yield return null;
                }

                // 缩小
                elapsedTime = 0f;
                while (elapsedTime < duration)
                {
                    elapsedTime += Time.deltaTime;
                    float t = elapsedTime / duration;
                    transform.localScale = Vector3.Lerp(bounceScale, originalScale, t);
                    yield return null;
                }

                yield return new WaitForSeconds(0.1f);
            }

            transform.localScale = originalScale;
            _isPerformingAction = false;
        }

        /// <summary>
        /// 看向目标
        /// </summary>
        private System.Collections.IEnumerator LookAtTarget(Vector3 targetPosition)
        {
            _isPerformingAction = true;
            Vector3 direction = (targetPosition - transform.position).normalized;
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            Quaternion originalRotation = transform.rotation;

            float duration = 0.5f;
            float elapsedTime = 0f;

            while (elapsedTime < duration)
            {
                elapsedTime += Time.deltaTime;
                float t = elapsedTime / duration;
                transform.rotation = Quaternion.Lerp(originalRotation, targetRotation, t);
                yield return null;
            }

            yield return new WaitForSeconds(1f);

            // 回到原来的朝向
            elapsedTime = 0f;
            while (elapsedTime < duration)
            {
                elapsedTime += Time.deltaTime;
                float t = elapsedTime / duration;
                transform.rotation = Quaternion.Lerp(targetRotation, originalRotation, t);
                yield return null;
            }

            transform.rotation = originalRotation;
            _isPerformingAction = false;
        }

        /// <summary>
        /// 随机移动
        /// </summary>
        private System.Collections.IEnumerator RandomMovement()
        {
            _isPerformingAction = true;
            Vector3 originalPos = transform.position;
            Vector3 randomOffset = new Vector3(
                Random.Range(-0.5f, 0.5f),
                0,
                Random.Range(-0.5f, 0.5f)
            );
            Vector3 targetPos = originalPos + randomOffset;

            float duration = 1f;
            float elapsedTime = 0f;

            // 移动到目标位置
            while (elapsedTime < duration)
            {
                elapsedTime += Time.deltaTime;
                float t = elapsedTime / duration;
                transform.position = Vector3.Lerp(originalPos, targetPos, t);
                yield return null;
            }

            yield return new WaitForSeconds(0.5f);

            // 回到原位置
            elapsedTime = 0f;
            while (elapsedTime < duration)
            {
                elapsedTime += Time.deltaTime;
                float t = elapsedTime / duration;
                transform.position = Vector3.Lerp(targetPos, originalPos, t);
                yield return null;
            }

            transform.position = originalPos;
            _isPerformingAction = false;
        }

        /// <summary>
        /// 伸懒腰动画
        /// </summary>
        private System.Collections.IEnumerator StretchAnimation()
        {
            _isPerformingAction = true;
            Vector3 originalScale = transform.localScale;
            Vector3 stretchScale = new Vector3(originalScale.x * 1.1f, originalScale.y * 1.3f, originalScale.z);

            float duration = 0.8f;
            float elapsedTime = 0f;

            // 伸展
            while (elapsedTime < duration)
            {
                elapsedTime += Time.deltaTime;
                float t = elapsedTime / duration;
                transform.localScale = Vector3.Lerp(originalScale, stretchScale, t);
                yield return null;
            }

            yield return new WaitForSeconds(0.3f);

            // 恢复
            elapsedTime = 0f;
            while (elapsedTime < duration * 0.5f)
            {
                elapsedTime += Time.deltaTime;
                float t = elapsedTime / (duration * 0.5f);
                transform.localScale = Vector3.Lerp(stretchScale, originalScale, t);
                yield return null;
            }

            transform.localScale = originalScale;
            _isPerformingAction = false;
        }

        #endregion

        private void OnDestroy()
        {
            // 清理事件监听
            if (_mouseHandler != null)
            {
                _mouseHandler.OnObjectClicked -= OnPetClicked;
                _mouseHandler.OnObjectHoverEnter -= OnPetHoverEnter;
                _mouseHandler.OnObjectHoverExit -= OnPetHoverExit;
            }

            EventManager.Instance?.RemoveListener<GameObject>("OnObjectClicked", OnObjectClickedEvent);
            EventManager.Instance?.RemoveListener<object>("OnBackgroundClicked", OnBackgroundClickedEvent);
        }
    }
}
