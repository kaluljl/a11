using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 菜单按钮修复工具 - 自动修复按钮的Raycast Target设置
/// 确保点击区域与视觉显示完全匹配
/// </summary>
public class MenuButtonFixer : MonoBehaviour
{
    [Header("目标菜单")]
    public GameObject mainMenuPanel;
    public GameObject actionMenuPanel;
    public GameObject characterMenuPanel;
    
    [Header("修复选项")]
    public bool autoFixOnStart = true;
    public bool showDetailedLog = true;
    
    void Start()
    {
        if (autoFixOnStart)
        {
            FixAllMenuButtons();
        }
    }
    
    /// <summary>
    /// 修复所有菜单中的按钮配置
    /// </summary>
    [ContextMenu("修复所有菜单按钮")]
    public void FixAllMenuButtons()
    {
        Debug.Log("🔧 开始修复菜单按钮配置...");
        
        int fixedCount = 0;
        
        if (mainMenuPanel != null)
        {
            fixedCount += FixButtonsInPanel(mainMenuPanel, "主菜单");
        }
        
        if (actionMenuPanel != null)
        {
            fixedCount += FixButtonsInPanel(actionMenuPanel, "动作菜单");
        }
        
        if (characterMenuPanel != null)
        {
            fixedCount += FixButtonsInPanel(characterMenuPanel, "人物设定菜单");
        }
        
        Debug.Log($"✅ 修复完成！共修复 {fixedCount} 个按钮");
    }
    
    /// <summary>
    /// 修复面板中的所有按钮
    /// </summary>
    private int FixButtonsInPanel(GameObject panel, string panelName)
    {
        int count = 0;
        
        // 1. 禁用Panel自身的Raycast Target
        DisableRaycastOnPanel(panel, panelName);
        
        // 2. 修复所有按钮
        Button[] buttons = panel.GetComponentsInChildren<Button>(true);
        
        foreach (Button button in buttons)
        {
            if (FixButton(button))
            {
                count++;
            }
        }
        
        if (showDetailedLog)
        {
            Debug.Log($"📋 {panelName}: 修复了 {count} 个按钮");
        }
        
        return count;
    }
    
    /// <summary>
    /// 禁用Panel的Raycast Target
    /// </summary>
    private void DisableRaycastOnPanel(GameObject panel, string panelName)
    {
        Image panelImage = panel.GetComponent<Image>();
        if (panelImage != null && panelImage.raycastTarget)
        {
            panelImage.raycastTarget = false;
            
            if (showDetailedLog)
            {
                Debug.Log($"🛡️ {panelName} Panel: 已禁用 Raycast Target");
            }
        }
    }
    
    /// <summary>
    /// 修复单个按钮的配置
    /// </summary>
    private bool FixButton(Button button)
    {
        bool hasChanges = false;
        string buttonName = button.gameObject.name;
        
        // 1. 确保按钮主Image启用Raycast Target
        Image buttonImage = button.GetComponent<Image>();
        if (buttonImage != null)
        {
            if (!buttonImage.raycastTarget)
            {
                buttonImage.raycastTarget = true;
                hasChanges = true;
                
                if (showDetailedLog)
                {
                    Debug.Log($"✅ {buttonName}: 启用按钮Image的Raycast Target");
                }
            }
        }
        else
        {
            Debug.LogWarning($"⚠️ {buttonName}: 缺少Image组件！");
        }
        
        // 2. 禁用所有子对象的Raycast Target
        foreach (Transform child in button.transform)
        {
            // 检查Text组件
            Text text = child.GetComponent<Text>();
            if (text != null && text.raycastTarget)
            {
                text.raycastTarget = false;
                hasChanges = true;
                
                if (showDetailedLog)
                {
                    Debug.Log($"🔽 {buttonName}/{child.name}: 禁用Text的Raycast Target");
                }
            }
            
            // 检查Image组件
            Image childImage = child.GetComponent<Image>();
            if (childImage != null && childImage.raycastTarget)
            {
                childImage.raycastTarget = false;
                hasChanges = true;
                
                if (showDetailedLog)
                {
                    Debug.Log($"🔽 {buttonName}/{child.name}: 禁用子Image的Raycast Target");
                }
            }
            
            // 递归检查更深层的子对象
            DisableRaycastInChildren(child, buttonName);
        }
        
        // 3. 检查RectTransform尺寸
        CheckRectTransformSize(button);
        
        return hasChanges;
    }
    
    /// <summary>
    /// 递归禁用所有子对象的Raycast Target
    /// </summary>
    private void DisableRaycastInChildren(Transform parent, string buttonName)
    {
        foreach (Transform child in parent)
        {
            Text text = child.GetComponent<Text>();
            if (text != null && text.raycastTarget)
            {
                text.raycastTarget = false;
                
                if (showDetailedLog)
                {
                    Debug.Log($"🔽 {buttonName}/{child.name}: 禁用深层Text的Raycast Target");
                }
            }
            
            Image image = child.GetComponent<Image>();
            if (image != null && image.raycastTarget)
            {
                image.raycastTarget = false;
                
                if (showDetailedLog)
                {
                    Debug.Log($"🔽 {buttonName}/{child.name}: 禁用深层Image的Raycast Target");
                }
            }
            
            DisableRaycastInChildren(child, buttonName);
        }
    }
    
    /// <summary>
    /// 检查并报告RectTransform尺寸
    /// </summary>
    private void CheckRectTransformSize(Button button)
    {
        RectTransform rect = button.GetComponent<RectTransform>();
        if (rect != null)
        {
            float width = rect.rect.width;
            float height = rect.rect.height;
            
            if (width < 10 || height < 10)
            {
                Debug.LogWarning($"⚠️ {button.gameObject.name}: 尺寸过小 ({width:F1} x {height:F1})，可能导致难以点击");
            }
            else if (showDetailedLog)
            {
                Debug.Log($"📐 {button.gameObject.name}: 尺寸 {width:F1} x {height:F1}");
            }
        }
    }
    
    /// <summary>
    /// 显示所有按钮的详细信息
    /// </summary>
    [ContextMenu("显示按钮详细信息")]
    public void ShowButtonDetails()
    {
        Debug.Log("=== 按钮详细信息 ===");
        
        ShowPanelDetails(mainMenuPanel, "主菜单");
        ShowPanelDetails(actionMenuPanel, "动作菜单");
        ShowPanelDetails(characterMenuPanel, "人物设定菜单");
    }
    
    private void ShowPanelDetails(GameObject panel, string panelName)
    {
        if (panel == null) return;
        
        Debug.Log($"\n📋 === {panelName} ===");
        
        Button[] buttons = panel.GetComponentsInChildren<Button>(true);
        
        foreach (Button button in buttons)
        {
            RectTransform rect = button.GetComponent<RectTransform>();
            Image img = button.GetComponent<Image>();
            
            Debug.Log($"🔘 {button.gameObject.name}:");
            Debug.Log($"   尺寸: {rect.rect.width:F1} x {rect.rect.height:F1}");
            Debug.Log($"   位置: {rect.anchoredPosition}");
            Debug.Log($"   Image Raycast: {(img != null ? img.raycastTarget.ToString() : "无Image")}");
            
            // 检查子对象
            foreach (Transform child in button.transform)
            {
                Text text = child.GetComponent<Text>();
                if (text != null)
                {
                    Debug.Log($"   └─ Text '{child.name}': Raycast={text.raycastTarget}");
                }
                
                Image childImg = child.GetComponent<Image>();
                if (childImg != null)
                {
                    Debug.Log($"   └─ Image '{child.name}': Raycast={childImg.raycastTarget}");
                }
            }
        }
    }
}
