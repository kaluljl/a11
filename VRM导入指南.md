# VRM模型导入完整指南

## 第1步：安装VRM SDK

### 方法A：通过Package Manager（推荐）
1. **打开Package Manager**
   - Unity菜单：Window → Package Manager

2. **切换到Git URL模式**
   - 点击左上角 "+" 按钮
   - 选择 "Add package from git URL"

3. **输入VRM包地址**
   ```
   https://github.com/vrm-c/UniVRM.git?path=/Assets/VRM#v0.68.0
   ```
   或最新版本：
   ```
   https://github.com/vrm-c/UniVRM.git?path=/Assets/VRM
   ```

4. **点击Add等待安装**

### 方法B：手动下载（备选）
1. 访问：https://github.com/vrm-c/UniVRM/releases
2. 下载最新的 `UniVRM-0.xx.x_xxxx.unitypackage`
3. 双击导入到Unity项目

---

## 第2步：导入VRM模型文件

### 准备VRM文件
- 确保你有 `.vrm` 格式的模型文件
- 如果没有，可以从以下网站下载免费VRM：
  - VRoid Hub: https://hub.vroid.com/
  - Booth: https://booth.pm/
  - 或使用VRoid Studio创建

### 导入步骤
1. **拖拽VRM文件**
   - 将 `.vrm` 文件直接拖入Unity的Project窗口
   - 推荐放在 `Assets/Resources/Characters/` 文件夹

2. **Unity自动处理**
   - Unity会自动解析VRM文件
   - 生成对应的Prefab和材质
   - 可能需要等待几秒到几分钟

3. **检查导入结果**
   - 在Project窗口中应该看到：
     - VRM模型的Prefab
     - 相关的材质文件
     - 纹理贴图

---

## 第3步：配置VRM角色到场景

### 实例化到场景
1. **拖拽Prefab到场景**
   - 从Project窗口拖拽VRM Prefab到Hierarchy
   - 或拖拽到Scene视图中

2. **调整位置和大小**
   ```
   Position: (0, 0, 0)
   Rotation: (0, 0, 0)  
   Scale: (1, 1, 1) 或根据需要调整
   ```

3. **确保在相机视野内**
   - 选中Main Camera
   - 在Scene视图中调整相机角度
   - 确保VRM角色完全在视野范围内

---

## 第4步：VRM特殊配置

### 添加VRM组件（如果需要）
```csharp
// VRM角色通常自带这些组件：
- VRM Meta (角色信息)
- VRM Blend Shape Proxy (表情控制)
- VRM First Person (第一人称设置)
- VRM Look At Head (视线跟踪)
```

### 表情控制集成
VRM模型支持标准表情，可以与我们的AnimationController集成：

```csharp
// 在AnimationController中添加VRM表情控制
public void PlayVRMExpression(string expressionName)
{
    var blendShapeProxy = GetComponent<VRMBlendShapeProxy>();
    if (blendShapeProxy != null)
    {
        // 设置表情权重
        blendShapeProxy.SetValue(expressionName, 1.0f);
    }
}
```

---

## 第5步：测试配置

### 基础测试
1. **播放场景**
   - 点击Unity的播放按钮
   - 检查VRM角色是否正常显示

2. **相机设置验证**
   - 确认相机背景为黑色透明
   - VRM角色应该清晰可见

3. **打包测试**
   - Build项目
   - 运行.exe文件
   - 验证桌面宠物效果

---

## 第6步：优化设置

### 性能优化
```csharp
// 在VRM角色上添加LOD组件（可选）
// 根据距离调整模型细节级别
```

### 材质优化
- 检查VRM材质是否支持透明
- 如果需要，调整Shader设置
- 确保与ChromakeyTransparent兼容

---

## 常见问题解决

### Q1: VRM导入后模型不显示？
**解决方案：**
- 检查Scale是否过小或过大
- 确认Position在相机视野内
- 查看Console是否有错误信息

### Q2: VRM材质显示异常？
**解决方案：**
- 确保VRM SDK版本兼容
- 检查Unity渲染管线设置
- 重新导入VRM文件

### Q3: 表情动画不工作？
**解决方案：**
- 确认VRM文件包含BlendShape数据
- 检查VRMBlendShapeProxy组件
- 验证表情名称是否正确

---

## 集成到现有框架

### 修改CharacterManager
```csharp
// 添加VRM支持
public VRMBlendShapeProxy VRMBlendShapes { get; private set; }

void Start()
{
    VRMBlendShapes = GetComponent<VRMBlendShapeProxy>();
}
```

### 修改AnimationController
```csharp
// 支持VRM表情
public void PlayVRMExpression(BlendShapeKey key, float weight = 1.0f)
{
    if (VRMBlendShapes != null)
    {
        VRMBlendShapes.SetValue(key, weight);
    }
}
```

---

## 推荐VRM资源

### 免费VRM模型
1. **VRoid Hub** - 大量免费VRM角色
2. **Booth** - 部分免费，部分付费
3. **VRChat Avatar** - 可转换为VRM

### VRM创建工具
1. **VRoid Studio** - 免费VRM创建工具
2. **Blender VRM插件** - 专业建模

---

准备好了吗？现在可以开始导入你的VRM模型了！
