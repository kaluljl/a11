using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using VirtualCharacter.Character;
using VirtualCharacter.Utils;

namespace VirtualCharacter.Examples
{
    /// <summary>
    /// VRM动画示例 - 演示如何将FBX动画应用到VRM模型上
    /// </summary>
    public class VRMAnimationExample : MonoBehaviour
    {
        [Header("VRM模型配置")]
        [SerializeField] private GameObject vrmModel;
        [SerializeField] private bool loadVRMOnStart = false;
#pragma warning disable CS0414 // 变量已赋值但从未使用过它的值
        [SerializeField] private string vrmFilePath = "";
#pragma warning restore CS0414
        
        [Header("动画配置")]
        [SerializeField] private string[] animationNames = { "Idle", "Walk", "Run", "Jump", "Dance" };
        [SerializeField] private float crossFadeTime = 0.25f;
        
        [Header("UI组件")]
        [SerializeField] private Button[] animationButtons;
        [SerializeField] private Dropdown animationDropdown;
        [SerializeField] private Slider animationSpeedSlider;
        
        // 组件引用
        private VRMAnimationController animController;
        private Animator animator;
        
        private void Start()
        {
            // 初始化VRM模型
            InitializeVRMModel();
            
            // 设置UI控件
            SetupUI();
        }
        
        /// <summary>
        /// 初始化VRM模型
        /// </summary>
        private void InitializeVRMModel()
        {
            if (vrmModel == null && loadVRMOnStart)
            {
                // 这里可以添加运行时加载VRM模型的代码
                Debug.Log("[VRMAnimationExample] 尝试加载VRM模型");
                // TODO: 实现VRM模型加载
            }
            
            if (vrmModel != null)
            {
                // 获取或添加动画控制器
                animController = vrmModel.GetComponent<VRMAnimationController>();
                if (animController == null)
                {
                    animController = vrmModel.AddComponent<VRMAnimationController>();
                }
                
                // 获取Animator组件
                animator = vrmModel.GetComponent<Animator>();
                if (animator == null)
                {
                    animator = vrmModel.AddComponent<Animator>();
                }
                
                // 确保动画控制器已设置
                animController.SetupAnimator();
                
                Debug.Log("[VRMAnimationExample] VRM模型初始化完成");
            }
            else
            {
                Debug.LogWarning("[VRMAnimationExample] 未找到VRM模型，请在Inspector中指定");
            }
        }
        
        /// <summary>
        /// 设置UI控件
        /// </summary>
        private void SetupUI()
        {
            // 设置动画按钮
            if (animationButtons != null && animationButtons.Length > 0)
            {
                for (int i = 0; i < animationButtons.Length; i++)
                {
                    if (animationButtons[i] != null)
                    {
                        int index = i; // 捕获索引
                        animationButtons[i].onClick.AddListener(() => PlayAnimationByIndex(index));
                    }
                }
            }
            
            // 设置动画下拉菜单
            if (animationDropdown != null)
            {
                animationDropdown.ClearOptions();
                
                List<Dropdown.OptionData> options = new List<Dropdown.OptionData>();
                foreach (var name in animationNames)
                {
                    options.Add(new Dropdown.OptionData(name));
                }
                
                animationDropdown.AddOptions(options);
                animationDropdown.onValueChanged.AddListener(PlayAnimationByIndex);
            }
            
            // 设置动画速度滑块
            if (animationSpeedSlider != null)
            {
                animationSpeedSlider.value = 1.0f;
                animationSpeedSlider.onValueChanged.AddListener(SetAnimationSpeed);
            }
        }
        
        /// <summary>
        /// 通过索引播放动画
        /// </summary>
        public void PlayAnimationByIndex(int index)
        {
            if (index >= 0 && index < animationNames.Length)
            {
                PlayAnimation(animationNames[index]);
            }
        }
        
        /// <summary>
        /// 播放指定名称的动画
        /// </summary>
        public void PlayAnimation(string animationName)
        {
            if (animController != null)
            {
                animController.CrossFadeAnimation(animationName, crossFadeTime);
            }
            else
            {
                Debug.LogWarning("[VRMAnimationExample] 动画控制器未初始化");
            }
        }
        
        /// <summary>
        /// 设置动画播放速度
        /// </summary>
        public void SetAnimationSpeed(float speed)
        {
            if (animator != null)
            {
                animator.speed = speed;
                Debug.Log($"[VRMAnimationExample] 设置动画速度: {speed}");
            }
        }
        
        /// <summary>
        /// 加载FBX动画并应用到VRM模型
        /// </summary>
        public void LoadAndApplyAnimation(string animationName)
        {
            if (vrmModel == null)
            {
                Debug.LogError("[VRMAnimationExample] VRM模型未设置");
                return;
            }
            
            // 使用FBXAnimationImporter加载动画
            FBXAnimationImporter.Instance.ApplyAnimationToVRM(vrmModel, animationName);
        }
        
        /// <summary>
        /// 加载所有动画
        /// </summary>
        public void LoadAllAnimations()
        {
            if (vrmModel == null)
            {
                Debug.LogError("[VRMAnimationExample] VRM模型未设置");
                return;
            }
            
            // 加载所有动画
            FBXAnimationImporter.Instance.LoadAllAnimations();
            
            // 获取所有动画剪辑
            AnimationClip[] clips = FBXAnimationImporter.Instance.GetAllAnimations();
            
            // 添加到动画控制器
            if (animController != null && clips != null)
            {
                foreach (var clip in clips)
                {
                    animController.AddAnimationClip(clip);
                }
                
                Debug.Log($"[VRMAnimationExample] 已加载 {clips.Length} 个动画到VRM模型");
            }
        }
        
        /// <summary>
        /// 创建基础动画控制器
        /// </summary>
        public void CreateBaseAnimatorController()
        {
            // 这个方法通常在Editor中使用，用于创建基础的AnimatorController
            // 在运行时，我们使用AnimatorOverrideController来动态替换动画
            Debug.Log("[VRMAnimationExample] 创建基础动画控制器需要在Editor中完成");
        }
    }
}
