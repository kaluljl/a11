using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 专业版动画菜单系统
/// 基于 IPointerEnterHandler 接口的悬停菜单实现
/// 使用 MenuHandler.cs 处理悬停逻辑
/// </summary>
public class SimpleAnimationMenu : MonoBehaviour
{
    [Header("UI面板引用")]
    public GameObject mainMenuPanel;           // 主菜单面板
    public GameObject actionMenuPanel;         // 动作菜单面板
    public GameObject characterMenuPanel;      // 人物设定面板
    
    [Header("主菜单按钮")]
    public Button actionSettingsButton;        // "动作设置"按钮（将自动添加MenuHandler）
    public Button characterSettingsButton;     // "人物身份设定"按钮（将自动添加MenuHandler）
    
    [Header("动作按钮")]
    public Button idleButton;
    public Button walkButton;
    public Button runButton;
    public Button jumpButton;
    public Button danceButton;
    
    [Header("目标模型")]
    public GameObject targetModel;
    
    [Header("菜单设置")]
    public bool autoHideAfterAction = true;    // 执行动作后自动隐藏菜单
    
    private VirtualCharacter.Character.SimpleAnimator animator;
    
    void Start()
    {
        Debug.Log("✨ 专业版菜单系统初始化");
        
        InitializeAnimator();
        InitializeMenus();
        SetupButtons();
        SetupMenuHandlers();
        
        Debug.Log("✅ 专业版菜单系统初始化完成");
    }
    
    void Update()
    {
        // 右键点击显示/隐藏主菜单
        if (Input.GetMouseButtonDown(1))
        {
            ToggleMainMenu();
        }
        
        // ESC键隐藏所有菜单
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            HideAllMenus();
        }
        
        // M键测试（可选）
        if (Input.GetKeyDown(KeyCode.M))
        {
            ShowMainMenu();
        }
    }
    
    /// <summary>
    /// 初始化动画控制器
    /// </summary>
    private void InitializeAnimator()
    {
        if (targetModel != null)
        {
            animator = targetModel.GetComponent<VirtualCharacter.Character.SimpleAnimator>();
        }
        
        if (animator == null)
        {
            animator = FindObjectOfType<VirtualCharacter.Character.SimpleAnimator>();
        }
        
        if (animator == null)
        {
            Debug.LogWarning("⚠️ 未找到SimpleAnimator组件");
        }
        else
        {
            Debug.Log($"✅ 找到动画控制器: {animator.gameObject.name}");
        }
    }
    
    /// <summary>
    /// 初始化菜单面板
    /// </summary>
    private void InitializeMenus()
    {
        // 初始隐藏所有菜单
        if (mainMenuPanel != null)
        {
            mainMenuPanel.SetActive(false);
        }
        
        if (actionMenuPanel != null)
        {
            actionMenuPanel.SetActive(false);
            
            // 禁用动作菜单面板的射线检测，防止遮挡
            DisableRaycastTarget(actionMenuPanel);
        }
        
        if (characterMenuPanel != null)
        {
            characterMenuPanel.SetActive(false);
            
            // 禁用人物设定菜单面板的射线检测
            DisableRaycastTarget(characterMenuPanel);
        }
        
        Debug.Log("🔒 所有菜单面板已初始隐藏");
    }
    
    /// <summary>
    /// 禁用Panel的Raycast Target，防止遮挡按钮
    /// </summary>
    private void DisableRaycastTarget(GameObject panel)
    {
        Image image = panel.GetComponent<Image>();
        if (image != null)
        {
            image.raycastTarget = false;
        }
    }
    
    /// <summary>
    /// 设置主菜单按钮的点击事件
    /// </summary>
    private void SetupMenuHandlers()
    {
        // 为"动作设置"按钮添加点击事件
        if (actionSettingsButton != null && actionMenuPanel != null)
        {
            // 强制设置按钮尺寸（修复0x0问题）
            SetButtonSize(actionSettingsButton, 120f, 30f);
            
            actionSettingsButton.onClick.AddListener(() => {
                Debug.Log("🖱️ 点击：动作设置");
                ShowActionMenu();
            });
            
            Debug.Log("✅ 为动作设置按钮添加点击事件");
        }
        
        // 为"人物身份设定"按钮添加点击事件
        if (characterSettingsButton != null && characterMenuPanel != null)
        {
            // 强制设置按钮尺寸（修复0x0问题）
            SetButtonSize(characterSettingsButton, 120f, 30f);
            
            characterSettingsButton.onClick.AddListener(() => {
                Debug.Log("🖱️ 点击：人物身份设定");
                ShowCharacterMenu();
            });
            
            Debug.Log("✅ 为人物身份设定按钮添加点击事件");
        }
    }
    
    /// <summary>
    /// 设置按钮尺寸（修复LayoutGroup导致的0尺寸问题）
    /// </summary>
    private void SetButtonSize(Button button, float width, float height)
    {
        RectTransform rect = button.GetComponent<RectTransform>();
        if (rect != null)
        {
            // 方法1: 使用SetSizeWithCurrentAnchors
            rect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, width);
            rect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, height);
            
            // 方法2: 添加LayoutElement组件强制尺寸
            LayoutElement layout = button.gameObject.GetComponent<LayoutElement>();
            if (layout == null)
            {
                layout = button.gameObject.AddComponent<LayoutElement>();
            }
            layout.preferredWidth = width;
            layout.preferredHeight = height;
            layout.minWidth = width;
            layout.minHeight = height;
            
            Debug.Log($"📐 设置按钮尺寸: {button.gameObject.name} = {width} x {height}");
        }
    }
    
    /// <summary>
    /// 显示动作菜单
    /// </summary>
    private void ShowActionMenu()
    {
        // 隐藏人物设定菜单
        if (characterMenuPanel != null)
        {
            characterMenuPanel.SetActive(false);
        }
        
        // 显示动作菜单
        if (actionMenuPanel != null)
        {
            actionMenuPanel.SetActive(true);
            Debug.Log("📋 显示动作菜单");
        }
    }
    
    /// <summary>
    /// 显示人物设定菜单
    /// </summary>
    private void ShowCharacterMenu()
    {
        // 隐藏动作菜单
        if (actionMenuPanel != null)
        {
            actionMenuPanel.SetActive(false);
        }
        
        // 显示人物设定菜单
        if (characterMenuPanel != null)
        {
            characterMenuPanel.SetActive(true);
            Debug.Log("📋 显示人物设定菜单");
        }
    }
    
    /// <summary>
    /// 设置按钮点击事件
    /// </summary>
    private void SetupButtons()
    {
        // 动作按钮
        if (idleButton != null && animator != null)
        {
            idleButton.onClick.AddListener(() => {
                animator.PlayIdle();
                Debug.Log("▶️ 播放：站立");
                if (autoHideAfterAction) HideAllMenus();
            });
        }
        
        if (walkButton != null && animator != null)
        {
            walkButton.onClick.AddListener(() => {
                animator.PlayWalk();
                Debug.Log("▶️ 播放：走路");
                if (autoHideAfterAction) HideAllMenus();
            });
        }
        
        if (runButton != null && animator != null)
        {
            runButton.onClick.AddListener(() => {
                animator.PlayRun();
                Debug.Log("▶️ 播放：跑步");
                if (autoHideAfterAction) HideAllMenus();
            });
        }
        
        if (jumpButton != null && animator != null)
        {
            jumpButton.onClick.AddListener(() => {
                animator.PlayJump();
                Debug.Log("▶️ 播放：跳跃");
                if (autoHideAfterAction) HideAllMenus();
            });
        }
        
        if (danceButton != null && animator != null)
        {
            danceButton.onClick.AddListener(() => {
                animator.PlayDance();
                Debug.Log("▶️ 播放：舞蹈");
                if (autoHideAfterAction) HideAllMenus();
            });
        }
        
        Debug.Log("✅ 所有按钮事件已设置");
    }
    
    /// <summary>
    /// 切换主菜单显示状态
    /// </summary>
    private void ToggleMainMenu()
    {
        if (mainMenuPanel != null)
        {
            if (mainMenuPanel.activeSelf)
            {
                HideAllMenus();
            }
            else
            {
                ShowMainMenu();
            }
        }
    }
    
    /// <summary>
    /// 显示主菜单
    /// </summary>
    private void ShowMainMenu()
    {
        if (mainMenuPanel == null) return;
        
        Debug.Log("📋 显示主菜单");
        
        // 隐藏所有子菜单
        HideAllSubMenus();
        
        // 显示主菜单
        mainMenuPanel.SetActive(true);
        
        // 菜单位置在Unity中手动设置，不再强制定位
    }
    
    /// <summary>
    /// 隐藏所有子菜单
    /// </summary>
    private void HideAllSubMenus()
    {
        if (actionMenuPanel != null)
        {
            actionMenuPanel.SetActive(false);
        }
        
        if (characterMenuPanel != null)
        {
            characterMenuPanel.SetActive(false);
        }
    }
    
    /// <summary>
    /// 隐藏所有菜单
    /// </summary>
    public void HideAllMenus()
    {
        if (mainMenuPanel != null)
        {
            mainMenuPanel.SetActive(false);
        }
        
        HideAllSubMenus();
        
        Debug.Log("🚫 隐藏所有菜单");
    }
    
    // 公共方法供外部调用
    public void ShowMenu() => ShowMainMenu();
    public void HideMenu() => HideAllMenus();
}
