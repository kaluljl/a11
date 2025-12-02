using UnityEngine;
using System.Collections.Generic;
using VirtualCharacter.Core;

namespace VirtualCharacter.UI
{
    /// <summary>
    /// UI管理器 - 负责UI面板的显示、隐藏、层级管理
    /// </summary>
    public class UIManager : MonoBehaviour
    {
        private static UIManager _instance;
        public static UIManager Instance => _instance;

        [Header("UI面板容器")]
        [SerializeField] private Transform _uiRoot;
        [SerializeField] private Transform _normalLayer;
        [SerializeField] private Transform _popupLayer;
        [SerializeField] private Transform _systemLayer;

        private Dictionary<string, UIPanel> _activePanels = new Dictionary<string, UIPanel>();
        private Stack<UIPanel> _panelStack = new Stack<UIPanel>();

        private void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }

            _instance = this;
            DontDestroyOnLoad(gameObject);

            Initialize();
        }

        /// <summary>
        /// 初始化UI系统
        /// </summary>
        private void Initialize()
        {
            Debug.Log("[UIManager] UI系统初始化完成");
        }

        /// <summary>
        /// 显示UI面板
        /// </summary>
        /// <param name="panelName">面板名称</param>
        /// <param name="layer">UI层级</param>
        public T ShowPanel<T>(string panelName, UILayer layer = UILayer.Normal) where T : UIPanel
        {
            if (_activePanels.ContainsKey(panelName))
            {
                Debug.LogWarning($"[UIManager] 面板已存在: {panelName}");
                return _activePanels[panelName] as T;
            }

            // TODO: 从Resources或AssetBundle加载面板预制体
            // GameObject panelPrefab = Resources.Load<GameObject>($"UI/{panelName}");
            // GameObject panelObj = Instantiate(panelPrefab, GetLayerTransform(layer));
            // T panel = panelObj.GetComponent<T>();

            // 占位实现
            Debug.Log($"[UIManager] 显示面板: {panelName} (层级: {layer})");
            
            return null;
        }

        /// <summary>
        /// 隐藏UI面板
        /// </summary>
        public void HidePanel(string panelName)
        {
            if (_activePanels.TryGetValue(panelName, out UIPanel panel))
            {
                panel.Hide();
                _activePanels.Remove(panelName);
                
                if (_panelStack.Count > 0 && _panelStack.Peek() == panel)
                {
                    _panelStack.Pop();
                }

                Debug.Log($"[UIManager] 隐藏面板: {panelName}");
            }
        }

        /// <summary>
        /// 关闭所有面板
        /// </summary>
        public void HideAllPanels()
        {
            foreach (var panel in _activePanels.Values)
            {
                panel.Hide();
            }

            _activePanels.Clear();
            _panelStack.Clear();

            Debug.Log("[UIManager] 关闭所有面板");
        }

        /// <summary>
        /// 获取UI层级对应的Transform
        /// </summary>
        private Transform GetLayerTransform(UILayer layer)
        {
            return layer switch
            {
                UILayer.Normal => _normalLayer,
                UILayer.Popup => _popupLayer,
                UILayer.System => _systemLayer,
                _ => _normalLayer
            };
        }
    }

    /// <summary>
    /// UI层级枚举
    /// </summary>
    public enum UILayer
    {
        Normal,  // 普通层（主界面）
        Popup,   // 弹窗层
        System   // 系统层（提示、loading等）
    }

    /// <summary>
    /// UI面板基类
    /// </summary>
    public abstract class UIPanel : MonoBehaviour
    {
        /// <summary>
        /// 显示面板
        /// </summary>
        public virtual void Show()
        {
            gameObject.SetActive(true);
            OnShow();
        }

        /// <summary>
        /// 隐藏面板
        /// </summary>
        public virtual void Hide()
        {
            OnHide();
            gameObject.SetActive(false);
        }

        /// <summary>
        /// 面板显示时的回调
        /// </summary>
        protected virtual void OnShow() { }

        /// <summary>
        /// 面板隐藏时的回调
        /// </summary>
        protected virtual void OnHide() { }
    }
}
