namespace VirtualCharacter.Config
{
    /// <summary>
    /// 事件名称常量 - 统一管理所有事件名称，避免硬编码字符串
    /// </summary>
    public static class EventNames
    {
        // 角色相关事件
        public const string CHARACTER_CREATED = "Character_Created";
        public const string CHARACTER_APPEARANCE_CHANGED = "Character_Appearance_Changed";
        public const string CHARACTER_PERSONALITY_CHANGED = "Character_Personality_Changed";
        public const string CHARACTER_LEVEL_UP = "Character_LevelUp";

        // AI相关事件
        public const string AI_THINKING = "AI_Thinking";
        public const string AI_RESPONSE_RECEIVED = "AI_Response_Received";
        public const string AI_ERROR = "AI_Error";

        // UI相关事件
        public const string UI_PANEL_OPENED = "UI_Panel_Opened";
        public const string UI_PANEL_CLOSED = "UI_Panel_Closed";

        // 系统事件
        public const string SYSTEM_INITIALIZED = "System_Initialized";
        public const string DATA_SAVED = "Data_Saved";
        public const string DATA_LOADED = "Data_Loaded";
    }
}
