using UnityEngine;
using VirtualCharacter.Utils;
using VirtualCharacter.Core;

namespace VirtualCharacter.Interaction
{
    /// <summary>
    /// 鼠标交互处理器 - 处理桌面宠物的鼠标交互
    /// 包括点击、拖拽、悬停等交互
    /// </summary>
    public class MouseInteractionHandler : MonoBehaviour
    {
        [Header("交互配置")]
        [SerializeField] private LayerMask _interactableLayer = -1;
        [SerializeField] private float _clickThreshold = 0.2f; // 点击时间阈值
        [SerializeField] private float _dragThreshold = 5f; // 拖拽距离阈值

        [Header("反馈配置")]
        [SerializeField] private bool _enableHoverEffect = true;
        [SerializeField] private bool _enableClickEffect = true;
        [SerializeField] private AudioClip _clickSound;

        private Camera _mainCamera;
        private WinSetting _winSetting;
        private bool _isDragging = false;
        private bool _isMouseDown = false;
        private float _mouseDownTime;
        private Vector3 _mouseDownPosition;
        private GameObject _hoveredObject;
        private GameObject _clickedObject;

        // 事件
        public System.Action<GameObject> OnObjectClicked;
        public System.Action<GameObject> OnObjectHoverEnter;
        public System.Action<GameObject> OnObjectHoverExit;
        public System.Action OnWindowDragStart;
        public System.Action OnWindowDragEnd;

        private void Awake()
        {
            _mainCamera = Camera.main;
            _winSetting = FindObjectOfType<WinSetting>();
        }

        private void Update()
        {
            HandleMouseInput();
            HandleHoverDetection();
        }

        /// <summary>
        /// 处理鼠标输入
        /// </summary>
        private void HandleMouseInput()
        {
            // 鼠标按下
            if (Input.GetMouseButtonDown(0))
            {
                OnMouseDown();
            }
            // 鼠标抬起
            else if (Input.GetMouseButtonUp(0))
            {
                OnMouseUp();
            }
            // 鼠标拖拽
            else if (_isMouseDown && Input.GetMouseButton(0))
            {
                OnMouseDrag();
            }
        }

        /// <summary>
        /// 鼠标按下处理
        /// </summary>
        private void OnMouseDown()
        {
            _isMouseDown = true;
            _mouseDownTime = Time.time;
            _mouseDownPosition = Input.mousePosition;
            _isDragging = false;

            // 检测点击的对象
            _clickedObject = GetObjectUnderMouse();
            
            Debug.Log($"[MouseInteraction] 鼠标按下: {_clickedObject?.name ?? "背景"}");
        }

        /// <summary>
        /// 鼠标拖拽处理
        /// </summary>
        private void OnMouseDrag()
        {
            if (!_isDragging)
            {
                float dragDistance = Vector3.Distance(Input.mousePosition, _mouseDownPosition);
                float holdTime = Time.time - _mouseDownTime;

                // 判断是否开始拖拽
                if (dragDistance > _dragThreshold || holdTime > _clickThreshold)
                {
                    StartDrag();
                }
            }

            if (_isDragging)
            {
                // 如果没有点击到特定对象，则拖拽整个窗口
                if (_clickedObject == null)
                {
                    DragWindow();
                }
                else
                {
                    DragObject(_clickedObject);
                }
            }
        }

        /// <summary>
        /// 鼠标抬起处理
        /// </summary>
        private void OnMouseUp()
        {
            if (_isDragging)
            {
                EndDrag();
            }
            else if (_isMouseDown)
            {
                // 执行点击
                HandleClick();
            }

            _isMouseDown = false;
            _isDragging = false;
            _clickedObject = null;
        }

        /// <summary>
        /// 开始拖拽
        /// </summary>
        private void StartDrag()
        {
            _isDragging = true;
            OnWindowDragStart?.Invoke();
            
            Debug.Log("[MouseInteraction] 开始拖拽");
        }

        /// <summary>
        /// 结束拖拽
        /// </summary>
        private void EndDrag()
        {
            _isDragging = false;
            OnWindowDragEnd?.Invoke();
            
            Debug.Log("[MouseInteraction] 结束拖拽");
        }

        /// <summary>
        /// 拖拽窗口
        /// </summary>
        private void DragWindow()
        {
            if (_winSetting != null)
            {
                _winSetting.Drag();
            }
        }

        /// <summary>
        /// 拖拽对象
        /// </summary>
        private void DragObject(GameObject obj)
        {
            // TODO: 实现对象拖拽逻辑
            Debug.Log($"[MouseInteraction] 拖拽对象: {obj.name}");
        }

        /// <summary>
        /// 处理点击
        /// </summary>
        private void HandleClick()
        {
            if (_clickedObject != null)
            {
                // 点击到了对象
                HandleObjectClick(_clickedObject);
            }
            else
            {
                // 点击到了背景
                HandleBackgroundClick();
            }
        }

        /// <summary>
        /// 处理对象点击
        /// </summary>
        private void HandleObjectClick(GameObject obj)
        {
            Debug.Log($"[MouseInteraction] 点击对象: {obj.name}");

            // 播放点击音效
            PlayClickSound();

            // 触发点击效果
            if (_enableClickEffect)
            {
                StartCoroutine(PlayClickEffect(obj));
            }

            // 触发事件
            OnObjectClicked?.Invoke(obj);

            // 发送事件到事件管理器
            EventManager.Instance?.TriggerEvent<GameObject>("OnObjectClicked", obj);
        }

        /// <summary>
        /// 处理背景点击
        /// </summary>
        private void HandleBackgroundClick()
        {
            Debug.Log("[MouseInteraction] 点击背景");
            
            // 发送背景点击事件
            EventManager.Instance?.TriggerEvent<object>("OnBackgroundClicked", null);
        }

        /// <summary>
        /// 处理悬停检测
        /// </summary>
        private void HandleHoverDetection()
        {
            if (!_enableHoverEffect || _isDragging) return;

            GameObject currentHovered = GetObjectUnderMouse();

            if (currentHovered != _hoveredObject)
            {
                // 离开之前的对象
                if (_hoveredObject != null)
                {
                    OnHoverExit(_hoveredObject);
                }

                // 进入新对象
                if (currentHovered != null)
                {
                    OnHoverEnter(currentHovered);
                }

                _hoveredObject = currentHovered;
            }
        }

        /// <summary>
        /// 悬停进入
        /// </summary>
        private void OnHoverEnter(GameObject obj)
        {
            Debug.Log($"[MouseInteraction] 悬停进入: {obj.name}");
            
            // 改变鼠标光标
            Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
            
            OnObjectHoverEnter?.Invoke(obj);
        }

        /// <summary>
        /// 悬停离开
        /// </summary>
        private void OnHoverExit(GameObject obj)
        {
            Debug.Log($"[MouseInteraction] 悬停离开: {obj.name}");
            
            OnObjectHoverExit?.Invoke(obj);
        }

        /// <summary>
        /// 获取鼠标下的对象
        /// </summary>
        private GameObject GetObjectUnderMouse()
        {
            if (_mainCamera == null) return null;

            Ray ray = _mainCamera.ScreenPointToRay(Input.mousePosition);
            
            if (Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, _interactableLayer))
            {
                return hit.collider.gameObject;
            }

            return null;
        }

        /// <summary>
        /// 播放点击音效
        /// </summary>
        private void PlayClickSound()
        {
            if (_clickSound != null)
            {
                AudioSource.PlayClipAtPoint(_clickSound, _mainCamera.transform.position);
            }
        }

        /// <summary>
        /// 播放点击效果
        /// </summary>
        private System.Collections.IEnumerator PlayClickEffect(GameObject obj)
        {
            Vector3 originalScale = obj.transform.localScale;
            Vector3 targetScale = originalScale * 1.1f;

            // 放大
            float elapsedTime = 0f;
            float duration = 0.1f;

            while (elapsedTime < duration)
            {
                elapsedTime += Time.deltaTime;
                float t = elapsedTime / duration;
                obj.transform.localScale = Vector3.Lerp(originalScale, targetScale, t);
                yield return null;
            }

            // 缩回
            elapsedTime = 0f;
            while (elapsedTime < duration)
            {
                elapsedTime += Time.deltaTime;
                float t = elapsedTime / duration;
                obj.transform.localScale = Vector3.Lerp(targetScale, originalScale, t);
                yield return null;
            }

            obj.transform.localScale = originalScale;
        }

        /// <summary>
        /// 设置交互层
        /// </summary>
        public void SetInteractableLayer(LayerMask layer)
        {
            _interactableLayer = layer;
        }

        /// <summary>
        /// 启用/禁用悬停效果
        /// </summary>
        public void SetHoverEffectEnabled(bool enabled)
        {
            _enableHoverEffect = enabled;
        }

        /// <summary>
        /// 启用/禁用点击效果
        /// </summary>
        public void SetClickEffectEnabled(bool enabled)
        {
            _enableClickEffect = enabled;
        }
    }
}
