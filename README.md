# 虚拟人物 AI APP - Unity版

## 项目概述

这是一款基于Unity引擎开发的虚拟人物互动AI应用，面向年轻用户（15-35岁），提供个性化的虚拟伙伴体验。用户可以自定义虚拟人物形象和人设，通过AI对话引擎进行自然交互，支持多场景互动与功能拓展。

## 技术栈

- **引擎**: Unity 2021.3 LTS 或更高版本
- **开发语言**: C#
- **AI集成**: 支持 ChatGPT / 百度智能云 / 科大讯飞
- **架构模式**: MVC + 事件驱动
- **数据存储**: JSON + AES加密
- **目标平台**: iOS 12.0+ / Android 8.0+

## 项目结构

```
Assets/
├── Scripts/
│   ├── Core/               # 核心系统
│   │   ├── GameManager.cs         # 游戏主管理器
│   │   ├── EventManager.cs        # 事件系统
│   │   ├── DataManager.cs         # 数据管理
│   │   └── ConfigManager.cs       # 配置管理
│   ├── Character/          # 虚拟人物模块
│   │   └── CharacterManager.cs    # 人物管理器
│   ├── AI/                 # AI交互模块
│   │   ├── AIManager.cs           # AI管理器
│   │   ├── IAIService.cs          # AI服务接口
│   │   └── Services/              # AI服务实现
│   │       ├── ChatGPTService.cs
│   │       ├── BaiduAIService.cs
│   │       ├── IFlytekService.cs
│   │       └── MockAIService.cs
│   ├── UI/                 # UI模块
│   │   └── UIManager.cs           # UI管理器
│   ├── Utils/              # 工具类
│   │   ├── Logger.cs              # 日志系统
│   │   ├── ObjectPool.cs          # 对象池
│   │   └── CoroutineRunner.cs     # 协程运行器
│   └── Config/             # 配置常量
│       └── EventNames.cs          # 事件名称常量
├── Resources/              # 资源文件
│   ├── Characters/         # 角色资源
│   ├── Animations/         # 动画资源
│   ├── Scenes/            # 场景背景
│   └── Audio/             # 音频资源
├── Prefabs/               # 预制体
└── StreamingAssets/       # 配置文件
    └── Config/
        └── AppConfig.json # 应用配置

```

## 核心功能模块

### 1. 虚拟人物自定义
- ✅ 形象自定义：性别、年龄、身高、体型、面部特征、服饰搭配
- ✅ 人设自定义：性格、语言风格、技能标签
- ✅ 数据持久化：自动保存与跨设备同步

### 2. AI 互动系统
- ✅ 对话交互：支持文字/语音输入，上下文理解，对话记忆
- ⏳ 动作互动：表情动作、触摸互动（待实现）
- ⏳ 场景互动：虚拟场景、场景互动（待实现）

### 3. 工具与拓展
- ⏳ 实用工具：闹钟、备忘录、翻译等（待实现）
- ⏳ 内容创作：截图、录屏、视频生成（待实现）
- ⏳ 成长体系：好感度系统、任务系统（待实现）

## 环境配置

### 开发环境要求
- Unity 2021.3 LTS 或更高版本
- .NET Standard 2.1
- Visual Studio 2022 或 JetBrains Rider

### 依赖安装
1. 打开Unity Hub
2. 导入项目文件夹
3. 等待Unity自动导入资源和编译脚本

### 配置AI服务
1. 打开 `Assets/StreamingAssets/Config/AppConfig.json`
2. 根据使用的AI服务配置相关参数
3. 在对应的AI服务类中添加API密钥（请使用环境变量或安全配置，不要硬编码）

## 运行项目

### 在Unity编辑器中运行
1. 打开项目
2. 创建主场景或打开已有场景
3. 确保场景中有 `GameManager` 对象
4. 点击播放按钮

### 构建到移动设备
1. File -> Build Settings
2. 选择目标平台（iOS / Android）
3. 配置 Player Settings
4. 点击 Build 或 Build And Run

## 编码规范

本项目遵循严格的编码规范，详见 `编码规范.md`：

### 命名规范
- 类/接口：PascalCase（如 `GameManager`）
- 方法/属性：PascalCase（如 `Initialize()`）
- 私有字段：camelCase + 下划线前缀（如 `_instance`）
- 常量：全大写 + 下划线（如 `MAX_RETRY_COUNT`）

### 架构原则
- 分层设计：UI层、逻辑层、数据层严格分离
- 接口解耦：核心模块通过接口通信
- 单一职责：每个类只负责一个功能模块
- 设计模式：单例、策略、观察者等

### 性能要求
- 目标帧率：≥30fps（移动端）
- 内存占用：≤500MB（运行时）
- 安装包：≤200MB（基础版）

## 开发指南

### 添加新的AI服务
1. 在 `Assets/Scripts/AI/Services/` 创建新服务类
2. 实现 `IAIService` 接口
3. 在 `AIManager.cs` 的 `InitializeAIService()` 中注册

### 添加新的UI面板
1. 在 `Assets/Resources/UI/` 创建UI预制体
2. 创建对应的UI脚本，继承 `UIPanel`
3. 通过 `UIManager.ShowPanel<T>()` 调用

### 添加新的事件
1. 在 `EventNames.cs` 中定义事件名称常量
2. 使用 `EventManager.Instance.TriggerEvent()` 触发
3. 使用 `EventManager.Instance.AddListener()` 监听

## 测试

### 单元测试
- TODO: 添加单元测试框架

### 性能测试
- 使用Unity Profiler监控性能
- 检查内存占用和帧率

## 版本规划

### V1.0（当前版本 - 核心功能版）
- ✅ 核心架构搭建
- ✅ 虚拟人物数据结构
- ✅ AI对话系统框架
- ⏳ 基础UI界面
- ⏳ 形象自定义界面

### V1.1（功能拓展版）
- 人设自定义完善
- 场景切换系统
- 工具辅助功能
- 好感度体系

### V1.2（内容生态版）
- 内容创作与分享
- 自定义动作上传
- 高级服饰解锁
- AI对话优化

## 安全与隐私

- **数据加密**：用户数据使用AES加密存储
- **隐私保护**：支持一键清除对话记忆
- **内容审核**：AI对话内容实时过滤违规信息
- **API安全**：所有API密钥从环境变量或安全配置读取，禁止硬编码

## 贡献指南

1. Fork 项目
2. 创建特性分支 (`git checkout -b feature/AmazingFeature`)
3. 提交更改 (`git commit -m 'Add some AmazingFeature'`)
4. 推送到分支 (`git push origin feature/AmazingFeature`)
5. 提交 Pull Request

## 许可证

本项目采用 MIT 许可证 - 详见 [LICENSE](LICENSE) 文件

## 联系方式

- 项目负责人：[Your Name]
- Email：[your.email@example.com]

## 致谢

感谢所有为本项目做出贡献的开发者！
