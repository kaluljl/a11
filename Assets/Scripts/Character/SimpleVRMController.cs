using UnityEngine;
using VirtualCharacter.Core;

namespace VirtualCharacter.Character
{
    /// <summary>
    /// 简化版VRM控制器 - 不依赖VRM SDK的基础版本
    /// 可以在没有VRM的情况下正常编译和运行
    /// </summary>
    public class SimpleVRMController : MonoBehaviour
    {
        [Header("基础配置")]
        [SerializeField] private float _expressionDuration = 2f;

        /// <summary>
        /// 播放表情（占位实现）
        /// </summary>
        public void PlayExpression(string expressionName, float weight = 1.0f, float duration = 0f)
        {
            Debug.Log($"[SimpleVRMController] 播放表情: {expressionName} (权重: {weight})");
            // TODO: 安装VRM SDK后可以实现真正的表情控制
        }

        /// <summary>
        /// 重置所有表情
        /// </summary>
        public void ResetAllExpressions()
        {
            Debug.Log("[SimpleVRMController] 重置所有表情");
        }

        /// <summary>
        /// 设置视线目标
        /// </summary>
        public void SetLookAtTarget(Transform target)
        {
            Debug.Log($"[SimpleVRMController] 设置视线目标: {target?.name ?? "null"}");
        }

        /// <summary>
        /// 快捷表情方法
        /// </summary>
        public void ShowHappy() => PlayExpression("happy", 1f, _expressionDuration);
        public void ShowSad() => PlayExpression("sad", 1f, _expressionDuration);
        public void ShowAngry() => PlayExpression("angry", 1f, _expressionDuration);
        public void ShowSurprised() => PlayExpression("surprised", 1f, 1f);
        public void ShowNeutral() => ResetAllExpressions();
    }
}
