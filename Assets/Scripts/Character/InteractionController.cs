using UnityEngine;
using UnityEngine.EventSystems;
using VirtualCharacter.Core;

namespace VirtualCharacter.Character
{
    /// <summary>
    /// 交互控制器 - 处理用户与虚拟人物的触摸/点击交互
    /// 支持触摸头部、肩膀等不同部位触发不同反应
    /// </summary>
    public class InteractionController : MonoBehaviour, IPointerClickHandler, IPointerDownHandler, IPointerUpHandler
    {
        [Header("交互配置")]
        [SerializeField] private AnimationController _animationController;
        [SerializeField] private float _interactionCooldown = 1f; // 交互冷却时间

        private float _lastInteractionTime;
        private InteractionZone _lastTouchedZone;

        private void Awake()
        {
            if (_animationController == null)
            {
                _animationController = GetComponent<AnimationController>();
            }
        }

        /// <summary>
        /// 点击事件处理
        /// </summary>
        public void OnPointerClick(PointerEventData eventData)
        {
            if (Time.time - _lastInteractionTime < _interactionCooldown)
            {
                Debug.Log("[InteractionController] 交互冷却中");
                return;
            }

            InteractionZone zone = DetectInteractionZone(eventData.position);
            HandleInteraction(zone);

            _lastInteractionTime = Time.time;
            _lastTouchedZone = zone;
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            // 可用于实现长按效果
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            // 可用于实现拖拽效果
        }

        /// <summary>
        /// 检测交互区域
        /// </summary>
        private InteractionZone DetectInteractionZone(Vector2 screenPosition)
        {
            Ray ray = Camera.main.ScreenPointToRay(screenPosition);
            RaycastHit2D hit = Physics2D.Raycast(ray.origin, ray.direction);

            if (hit.collider != null)
            {
                // 根据碰撞体名称或标签判断区域
                string zoneName = hit.collider.name.ToLower();
                
                if (zoneName.Contains("head"))
                    return InteractionZone.Head;
                else if (zoneName.Contains("face"))
                    return InteractionZone.Face;
                else if (zoneName.Contains("shoulder"))
                    return InteractionZone.Shoulder;
                else if (zoneName.Contains("hand") || zoneName.Contains("arm"))
                    return InteractionZone.Hand;
                else if (zoneName.Contains("body"))
                    return InteractionZone.Body;
            }

            return InteractionZone.Unknown;
        }

        /// <summary>
        /// 处理交互行为
        /// </summary>
        private void HandleInteraction(InteractionZone zone)
        {
            switch (zone)
            {
                case InteractionZone.Head:
                    // 摸头 -> 害羞表情
                    _animationController?.PlayExpression(Expression.Shy);
                    EventManager.Instance.TriggerEvent("Character_Interaction", "摸了摸头，感觉有点害羞呢～");
                    break;

                case InteractionZone.Face:
                    // 戳脸 -> 皱眉
                    _animationController?.PlayExpression(Expression.Angry);
                    EventManager.Instance.TriggerEvent("Character_Interaction", "不要戳我的脸啦！");
                    break;

                case InteractionZone.Shoulder:
                    // 拍肩膀 -> 转头
                    _animationController?.PlayAction(CharacterAction.Nod);
                    EventManager.Instance.TriggerEvent("Character_Interaction", "怎么啦？");
                    break;

                case InteractionZone.Hand:
                    // 牵手 -> 比心
                    _animationController?.PlayAction(CharacterAction.Heart);
                    EventManager.Instance.TriggerEvent("Character_Interaction", "♥");
                    break;

                case InteractionZone.Body:
                    // 点击身体 -> 挥手
                    _animationController?.PlayAction(CharacterAction.Wave);
                    EventManager.Instance.TriggerEvent("Character_Interaction", "你好呀～");
                    break;

                default:
                    Debug.Log("[InteractionController] 未识别的交互区域");
                    break;
            }

            Debug.Log($"[InteractionController] 交互区域: {zone}");
        }

        /// <summary>
        /// 触发自定义交互
        /// </summary>
        public void TriggerCustomInteraction(string interactionName)
        {
            // TODO: 实现自定义交互逻辑
            EventManager.Instance.TriggerEvent("Character_Custom_Interaction", interactionName);
            Debug.Log($"[InteractionController] 自定义交互: {interactionName}");
        }
    }

    /// <summary>
    /// 交互区域枚举
    /// </summary>
    public enum InteractionZone
    {
        Unknown,
        Head,
        Face,
        Shoulder,
        Hand,
        Body
    }
}
