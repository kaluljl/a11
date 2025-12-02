using UnityEngine;
using VirtualCharacter.Character;
using VirtualCharacter.Interaction;

namespace VirtualCharacter.Utils
{
    /// <summary>
    /// 简化VRM设置 - 无编译错误的VRM桌面宠物配置
    /// </summary>
    public class SimpleVRMSetup : MonoBehaviour
    {
        [Header("自动配置")]
        [SerializeField] private bool _autoSetupOnStart = true;

        private void Start()
        {
            if (_autoSetupOnStart)
            {
                SetupVRMPet();
            }
        }

        /// <summary>
        /// 设置VRM宠物
        /// </summary>
        [ContextMenu("Setup VRM Pet")]
        public void SetupVRMPet()
        {
            Debug.Log("[SimpleVRMSetup] 开始设置VRM宠物...");

            // 1. 查找VRM角色
            GameObject vrmCharacter = FindVRMCharacter();
            if (vrmCharacter == null)
            {
                Debug.LogError("[SimpleVRMSetup] ❌ 未找到VRM角色！");
                return;
            }

            // 2. 配置VRM角色
            ConfigureVRMCharacter(vrmCharacter);

            // 3. 设置交互系统
            SetupInteractionSystem();

            // 4. 配置相机
            ConfigureCamera();

            Debug.Log("[SimpleVRMSetup] ✅ VRM宠物设置完成！");
        }

        /// <summary>
        /// 查找VRM角色
        /// </summary>
        private GameObject FindVRMCharacter()
        {
            // 查找场景中名为"我的角色"的对象
            GameObject character = GameObject.Find("我的角色");
            if (character != null)
            {
                Debug.Log($"[SimpleVRMSetup] ✅ 找到VRM角色: {character.name}");
                return character;
            }

            // 如果没找到，查找所有可能的VRM对象
            GameObject[] allObjects = FindObjectsOfType<GameObject>();
            foreach (GameObject obj in allObjects)
            {
                if (HasVRMComponents(obj))
                {
                    Debug.Log($"[SimpleVRMSetup] ✅ 找到VRM角色: {obj.name}");
                    return obj;
                }
            }

            return null;
        }

        /// <summary>
        /// 检查是否有VRM组件
        /// </summary>
        private bool HasVRMComponents(GameObject obj)
        {
            Component[] components = obj.GetComponents<Component>();
            foreach (Component comp in components)
            {
                if (comp != null && comp.GetType().Name.Contains("VRM"))
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// 配置VRM角色
        /// </summary>
        private void ConfigureVRMCharacter(GameObject vrmCharacter)
        {
            Debug.Log("[SimpleVRMSetup] 配置VRM角色...");

            // 调整位置和大小
            vrmCharacter.transform.position = new Vector3(0, 0, 2);
            vrmCharacter.transform.rotation = Quaternion.Euler(0, 0, 0); // 面向相机
            vrmCharacter.transform.localScale = new Vector3(0.8f, 0.8f, 0.8f);

            // 设置标签
            vrmCharacter.tag = "Pet";

            // 添加VRM0PetController
            VRM0PetController vrmController = vrmCharacter.GetComponent<VRM0PetController>();
            if (vrmController == null)
            {
                vrmController = vrmCharacter.AddComponent<VRM0PetController>();
                Debug.Log("[SimpleVRMSetup] ✅ VRM0PetController 已添加");
            }

            // 添加PetBehaviorController
            PetBehaviorController petBehavior = vrmCharacter.GetComponent<PetBehaviorController>();
            if (petBehavior == null)
            {
                petBehavior = vrmCharacter.AddComponent<PetBehaviorController>();
                Debug.Log("[SimpleVRMSetup] ✅ PetBehaviorController 已添加");
            }

            // 添加碰撞器
            Collider collider = vrmCharacter.GetComponent<Collider>();
            if (collider == null)
            {
                CapsuleCollider capsuleCollider = vrmCharacter.AddComponent<CapsuleCollider>();
                capsuleCollider.center = new Vector3(0, 1f, 0);
                capsuleCollider.height = 2f;
                capsuleCollider.radius = 0.3f;
                Debug.Log("[SimpleVRMSetup] ✅ CapsuleCollider 已添加");
            }

            Debug.Log("[SimpleVRMSetup] ✅ VRM角色配置完成");
        }

        /// <summary>
        /// 设置交互系统
        /// </summary>
        private void SetupInteractionSystem()
        {
            Debug.Log("[SimpleVRMSetup] 设置交互系统...");

            // 添加鼠标交互处理器
            MouseInteractionHandler mouseHandler = FindObjectOfType<MouseInteractionHandler>();
            if (mouseHandler == null)
            {
                GameObject handlerObj = new GameObject("MouseInteractionHandler");
                mouseHandler = handlerObj.AddComponent<MouseInteractionHandler>();
                Debug.Log("[SimpleVRMSetup] ✅ MouseInteractionHandler 已创建");
            }

            // 添加窗口设置
            WinSetting winSetting = FindObjectOfType<WinSetting>();
            if (winSetting == null)
            {
                GameObject winObj = GameObject.Find("GameManager");
                if (winObj == null)
                {
                    winObj = new GameObject("WindowManager");
                }
                winSetting = winObj.AddComponent<WinSetting>();
                Debug.Log("[SimpleVRMSetup] ✅ WinSetting 已创建");
            }

            Debug.Log("[SimpleVRMSetup] ✅ 交互系统设置完成");
        }

        /// <summary>
        /// 配置相机
        /// </summary>
        private void ConfigureCamera()
        {
            Camera mainCamera = Camera.main;
            if (mainCamera == null) return;

            Debug.Log("[SimpleVRMSetup] 配置相机...");

            // 设置相机位置
            mainCamera.transform.position = new Vector3(0, 1, -3);
            mainCamera.transform.rotation = Quaternion.identity;

            // 设置透明背景
            mainCamera.clearFlags = CameraClearFlags.SolidColor;
            mainCamera.backgroundColor = new Color(0, 0, 0, 0);

            Debug.Log("[SimpleVRMSetup] ✅ 相机配置完成");
        }

        /// <summary>
        /// 测试VRM功能
        /// </summary>
        [ContextMenu("Test VRM")]
        public void TestVRM()
        {
            GameObject vrmCharacter = FindVRMCharacter();
            if (vrmCharacter == null)
            {
                Debug.LogError("[SimpleVRMSetup] 未找到VRM角色");
                return;
            }

            VRM0PetController controller = vrmCharacter.GetComponent<VRM0PetController>();
            if (controller == null)
            {
                Debug.LogError("[SimpleVRMSetup] VRM控制器未找到");
                return;
            }

            Debug.Log("[SimpleVRMSetup] 开始测试VRM...");
            StartCoroutine(TestSequence(controller));
        }

        /// <summary>
        /// 测试序列
        /// </summary>
        private System.Collections.IEnumerator TestSequence(VRM0PetController controller)
        {
            Debug.Log("测试开心表情");
            controller.ShowHappy();
            yield return new WaitForSeconds(2f);

            Debug.Log("测试惊讶表情");
            controller.ShowSurprised();
            yield return new WaitForSeconds(2f);

            Debug.Log("测试眨眼");
            controller.PlayBlink();
            yield return new WaitForSeconds(1f);

            Debug.Log("回到中性");
            controller.ShowNeutral();

            Debug.Log("[SimpleVRMSetup] ✅ VRM测试完成！");
        }
    }
}
