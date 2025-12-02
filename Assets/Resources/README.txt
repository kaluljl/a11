# VRM动画系统使用说明

## 文件结构
- Assets/Resources/BaseAnimator.controller.txt - 基础动画控制器模板（需要重命名为.controller）
- Assets/Resources/Animations/ - 存放FBX动画的文件夹

## 设置步骤
1. 将BaseAnimator.controller.txt重命名为BaseAnimator.controller
2. 将FBX动画文件放入Animations文件夹
3. 使用Tools > VRM > Animation Setup菜单进行配置

## 注意事项
- 如果编辑器脚本报错，请检查Unity版本兼容性
- 确保VRM模型有正确设置的Avatar
- 动画参数名称需要与Animator Controller中定义的参数名称一致

## 运行时使用
```csharp
// 获取或添加动画控制器
var animController = vrmModel.GetComponent<VRMAnimationController>();
if (animController == null)
{
    animController = vrmModel.AddComponent<VRMAnimationController>();
}

// 播放动画
animController.PlayAnimation("Idle");
```
