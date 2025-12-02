using UnityEngine;
using System;
using System.Collections.Generic;
using VirtualCharacter.Core;

namespace VirtualCharacter.Character
{
    /// <summary>
    /// 虚拟人物管理器 - 负责虚拟人物的创建、自定义、状态管理
    /// </summary>
    public class CharacterManager : MonoBehaviour
    {
        private static CharacterManager _instance;
        public static CharacterManager Instance => _instance;

        [Header("当前虚拟人物")]
        [SerializeField] private VirtualCharacterData _currentCharacter;

        /// <summary>
        /// 当前激活的虚拟人物数据
        /// </summary>
        public VirtualCharacterData CurrentCharacter => _currentCharacter;

        /// <summary>
        /// 人物数据变更事件
        /// </summary>
        public event Action<VirtualCharacterData> OnCharacterChanged;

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
        /// 初始化虚拟人物系统
        /// </summary>
        private void Initialize()
        {
            // 尝试加载上次保存的人物数据
            LoadCharacterData();

            Debug.Log("[CharacterManager] 虚拟人物系统初始化完成");
        }

        /// <summary>
        /// 创建新的虚拟人物
        /// </summary>
        public void CreateNewCharacter(VirtualCharacterData characterData)
        {
            try
            {
                _currentCharacter = characterData;
                OnCharacterChanged?.Invoke(_currentCharacter);
                
                SaveCharacterData();
                
                Debug.Log($"[CharacterManager] 创建新虚拟人物: {characterData.BasicInfo.Name}");
            }
            catch (Exception ex)
            {
                Debug.LogError($"[CharacterManager] 创建虚拟人物失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 更新虚拟人物形象
        /// </summary>
        public void UpdateAppearance(AppearanceData appearance)
        {
            if (_currentCharacter == null)
            {
                Debug.LogWarning("[CharacterManager] 当前无虚拟人物，无法更新形象");
                return;
            }

            _currentCharacter.Appearance = appearance;
            OnCharacterChanged?.Invoke(_currentCharacter);
            SaveCharacterData();

            Debug.Log("[CharacterManager] 虚拟人物形象已更新");
        }

        /// <summary>
        /// 更新虚拟人物人设
        /// </summary>
        public void UpdatePersonality(PersonalityData personality)
        {
            if (_currentCharacter == null)
            {
                Debug.LogWarning("[CharacterManager] 当前无虚拟人物，无法更新人设");
                return;
            }

            _currentCharacter.Personality = personality;
            OnCharacterChanged?.Invoke(_currentCharacter);
            SaveCharacterData();

            Debug.Log("[CharacterManager] 虚拟人物人设已更新");
        }

        /// <summary>
        /// 保存虚拟人物数据
        /// </summary>
        private void SaveCharacterData()
        {
            if (_currentCharacter != null)
            {
                DataManager.Instance.Save(_currentCharacter, "CurrentCharacter", encrypt: true);
            }
        }

        /// <summary>
        /// 加载虚拟人物数据
        /// </summary>
        private void LoadCharacterData()
        {
            _currentCharacter = DataManager.Instance.Load<VirtualCharacterData>("CurrentCharacter", decrypt: true);
            
            if (_currentCharacter == null)
            {
                Debug.Log("[CharacterManager] 未找到已保存的虚拟人物数据，将在用户创建时初始化");
            }
            else
            {
                Debug.Log($"[CharacterManager] 加载虚拟人物数据: {_currentCharacter.BasicInfo.Name}");
            }
        }
    }

    /// <summary>
    /// 虚拟人物数据结构
    /// </summary>
    [Serializable]
    public class VirtualCharacterData
    {
        public BasicInfo BasicInfo;
        public AppearanceData Appearance;
        public PersonalityData Personality;
        public GrowthData Growth;
    }

    /// <summary>
    /// 基础信息
    /// </summary>
    [Serializable]
    public class BasicInfo
    {
        public string Name;
        public Gender Gender;
        public int Age;
        public float Height;
        public BodyType BodyType;
    }

    /// <summary>
    /// 形象数据
    /// </summary>
    [Serializable]
    public class AppearanceData
    {
        public FaceData Face;
        public HairData Hair;
        public ClothingData Clothing;
        public List<AccessoryData> Accessories;
    }

    /// <summary>
    /// 面部特征数据
    /// </summary>
    [Serializable]
    public class FaceData
    {
        public FaceShape FaceShape;
        public EyeData Eyes;
        public NoseData Nose;
        public MouthData Mouth;
        public MakeupData Makeup;
    }

    /// <summary>
    /// 发型数据
    /// </summary>
    [Serializable]
    public class HairData
    {
        public string HairstyleID;
        public Color HairColor;
        public bool HasGradient;
        public Color GradientColor;
    }

    /// <summary>
    /// 服饰数据
    /// </summary>
    [Serializable]
    public class ClothingData
    {
        public string TopID;
        public string BottomID;
        public string OuterwearID;
        public ClothingStyle Style;
    }

    /// <summary>
    /// 饰品数据
    /// </summary>
    [Serializable]
    public class AccessoryData
    {
        public string AccessoryID;
        public AccessoryType Type;
    }

    /// <summary>
    /// 人设数据
    /// </summary>
    [Serializable]
    public class PersonalityData
    {
        public PersonalityType PersonalityType;
        public List<string> CustomTraits; // 最多3个自定义性格关键词
        public SpeechStyle SpeechStyle;
        public float SpeechSpeed; // 语速 0.5-2.0
        public List<string> SkillTags; // 最多3个技能标签
    }

    /// <summary>
    /// 成长数据
    /// </summary>
    [Serializable]
    public class GrowthData
    {
        public int FavorabilityLevel; // 好感度等级 1-20
        public int FavorabilityPoints; // 好感度点数
        public List<string> UnlockedItems; // 已解锁物品ID列表
        public List<DailyTaskProgress> DailyTasks; // 每日任务进度
    }

    /// <summary>
    /// 每日任务进度
    /// </summary>
    [Serializable]
    public class DailyTaskProgress
    {
        public string TaskID;
        public int CurrentProgress;
        public int TargetProgress;
        public bool IsCompleted;
    }

    // 枚举定义
    public enum Gender { Male, Female, Custom }
    public enum BodyType { Slim, Curvy, Tall, Athletic }
    public enum FaceShape { Oval, Round, Square, Heart }
    public enum ClothingStyle { Casual, Traditional, Business, Anime }
    public enum AccessoryType { Necklace, Earrings, Hat, Tattoo, SpecialEffect }
    public enum PersonalityType { Gentle, Lively, Mature, Cool, Playful }
    public enum SpeechStyle { Cute, Traditional, Humorous, Rational }

    /// <summary>
    /// 眼睛数据（占位结构）
    /// </summary>
    [Serializable]
    public class EyeData
    {
        public string EyeShapeID;
        public Color EyeColor;
    }

    /// <summary>
    /// 鼻子数据（占位结构）
    /// </summary>
    [Serializable]
    public class NoseData
    {
        public string NoseShapeID;
    }

    /// <summary>
    /// 嘴巴数据（占位结构）
    /// </summary>
    [Serializable]
    public class MouthData
    {
        public string MouthShapeID;
        public Color LipColor;
    }

    /// <summary>
    /// 美妆数据（占位结构）
    /// </summary>
    [Serializable]
    public class MakeupData
    {
        public bool HasLipstick;
        public Color LipstickColor;
        public bool HasEyeshadow;
        public Color EyeshadowColor;
        public bool HasBlush;
    }
}
