using UnityEngine;
using VirtualCharacter.Interaction;
using VirtualCharacter.Utils;

namespace VirtualCharacter.Utils
{
    /// <summary>
    /// 交互系统设置脚本 - 自动配置交互相关组件
    /// 挂载到GameManager或任意GameObject上
    /// </summary>
    public class InteractionSetup : MonoBehaviour
    {
        [Header("自动设置")]
        [SerializeField] private bool _autoSetupOnStart = true;
        [SerializeField] private bool _addMouseHandler = true;
        [SerializeField] private bool _addPetBehavior = true;

        [Header("交互配置")]
        [SerializeField] private LayerMask _interactableLayer = -1;
        [SerializeField] private AudioClip _clickSound;

        private void Start()
        {
            if (_autoSetupOnStart)
            {
                SetupInteractionSystem();
            }
        }

        /// <summary>
        /// 设置交互系统
        /// </summary>
        [ContextMenu("Setup Interaction System")]
        public void SetupInteractionSystem()
        {
            Debug.Log("[InteractionSetup] 开始设置交互系统...");

            SetupMouseHandler();
            SetupPetBehavior();
            SetupTestObject();

            Debug.Log("[InteractionSetup] 交互系统设置完成！");
        }

        /// <summary>
        /// 设置鼠标处理器
        /// </summary>
        private void SetupMouseHandler()
        {
            if (!_addMouseHandler) return;

            // 检查是否已存在MouseInteractionHandler
            MouseInteractionHandler existingHandler = FindObjectOfType<MouseInteractionHandler>();
            if (existingHandler == null)
            {
                // 创建MouseHandler对象
                GameObject mouseHandlerObj = new GameObject("MouseInteractionHandler");
                MouseInteractionHandler mouseHandler = mouseHandlerObj.AddComponent<MouseInteractionHandler>();

                // 配置参数
                mouseHandler.SetInteractableLayer(_interactableLayer);

                Debug.Log("[InteractionSetup] ✓ MouseInteractionHandler 已创建");
            }
            else
            {
                Debug.Log("[InteractionSetup] ✓ MouseInteractionHandler 已存在");
            }
        }

        /// <summary>
        /// 设置宠物行为
        /// </summary>
        private void SetupPetBehavior()
        {
            if (!_addPetBehavior) return;

            // 查找测试立方体或其他可交互对象
            GameObject testCube = GameObject.Find("TestCube");
            if (testCube == null)
            {
                // 如果没有找到TestCube，查找其他可能的宠物对象
                testCube = GameObject.FindWithTag("Pet");
            }

            if (testCube != null)
            {
                // 添加PetBehaviorController（如果还没有）
                PetBehaviorController petBehavior = testCube.GetComponent<PetBehaviorController>();
                if (petBehavior == null)
                {
                    petBehavior = testCube.AddComponent<PetBehaviorController>();
                    Debug.Log("[InteractionSetup] ✓ PetBehaviorController 已添加到 " + testCube.name);
                }

                // 添加SimpleVRMController（如果还没有）
                var vrmController = testCube.GetComponent<VirtualCharacter.Character.SimpleVRMController>();
                if (vrmController == null)
                {
                    vrmController = testCube.AddComponent<VirtualCharacter.Character.SimpleVRMController>();
                    Debug.Log("[InteractionSetup] ✓ SimpleVRMController 已添加到 " + testCube.name);
                }

                // 确保对象有Collider用于交互检测
                Collider collider = testCube.GetComponent<Collider>();
                if (collider == null)
                {
                    collider = testCube.AddComponent<BoxCollider>();
                    Debug.Log("[InteractionSetup] ✓ BoxCollider 已添加到 " + testCube.name);
                }
            }
            else
            {
                Debug.LogWarning("[InteractionSetup] 未找到宠物对象，请确保场景中有名为'TestCube'的对象或带'Pet'标签的对象");
            }
        }

        /// <summary>
        /// 设置测试对象
        /// </summary>
        private void SetupTestObject()
        {
            GameObject testCube = GameObject.Find("TestCube");
            if (testCube != null)
            {
                // 设置标签
                if (testCube.tag == "Untagged")
                {
                    testCube.tag = "Pet";
                }

                // 确保在正确的层级
                if (_interactableLayer != -1)
                {
                    int layer = GetFirstLayerFromMask(_interactableLayer);
                    if (layer >= 0)
                    {
                        testCube.layer = layer;
                        Debug.Log($"[InteractionSetup] ✓ TestCube 设置到层级 {layer}");
                    }
                }

                Debug.Log("[InteractionSetup] ✓ 测试对象配置完成");
            }
        }

        /// <summary>
        /// 从LayerMask获取第一个层级
        /// </summary>
        private int GetFirstLayerFromMask(LayerMask mask)
        {
            for (int i = 0; i < 32; i++)
            {
                if ((mask & (1 << i)) != 0)
                {
                    return i;
                }
            }
            return -1;
        }

        /// <summary>
        /// 手动创建测试宠物
        /// </summary>
        [ContextMenu("Create Test Pet")]
        public void CreateTestPet()
        {
            // 创建测试立方体（如果不存在）
            GameObject testCube = GameObject.Find("TestCube");
            if (testCube == null)
            {
                testCube = GameObject.CreatePrimitive(PrimitiveType.Cube);
                testCube.name = "TestCube";
                testCube.transform.position = Vector3.zero;

                // 创建材质
                Material cubeMaterial = new Material(Shader.Find("Standard"));
                cubeMaterial.color = Color.cyan;
                testCube.GetComponent<Renderer>().material = cubeMaterial;

                Debug.Log("[InteractionSetup] ✓ 测试宠物立方体已创建");
            }

            // 添加必要组件
            SetupPetBehavior();
        }

        /// <summary>
        /// 测试交互功能
        /// </summary>
        [ContextMenu("Test Interaction")]
        public void TestInteraction()
        {
            Debug.Log("=== 交互系统测试 ===");
            
            MouseInteractionHandler mouseHandler = FindObjectOfType<MouseInteractionHandler>();
            Debug.Log($"MouseInteractionHandler: {(mouseHandler != null ? "✓" : "✗")}");

            PetBehaviorController[] petBehaviors = FindObjectsOfType<PetBehaviorController>();
            Debug.Log($"PetBehaviorController 数量: {petBehaviors.Length}");

            GameObject testCube = GameObject.Find("TestCube");
            Debug.Log($"TestCube: {(testCube != null ? "✓" : "✗")}");

            if (testCube != null)
            {
                Collider collider = testCube.GetComponent<Collider>();
                Debug.Log($"TestCube Collider: {(collider != null ? "✓" : "✗")}");
            }

            Debug.Log("==================");
        }
    }
}
