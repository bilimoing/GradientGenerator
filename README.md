# 泰拉瑞亚渐变文本生成工具

一个用于生成 Terraria / 泰拉瑞亚富文本颜色代码的小工具。输入普通文本、选择多个颜色色标后，即可生成形如 `[c/hex:字符]` 的渐变文本代码，方便复制到游戏或相关场景中使用。

## 功能特性

- Win11 风格桌面界面
- 支持多个颜色色标
- 支持拖动色标调整渐变位置
- 支持预设渐变模板
- 支持添加、删除、修改、清空、反转颜色
- 支持 RGB 与 HEX 手动输入
- 支持自定义颜色保存
- 支持一键复制输入与输出
- 标题栏提供 GitHub 仓库快捷入口

## 使用方式

1. 启动应用。
2. 在“输入文本”中输入要生成渐变的内容。
3. 点击“添加颜色”选择颜色。
4. 可继续添加多个颜色，形成渐变色标。
5. 在上方“颜色预览”中拖动圆点调整色标位置。
6. 点击“生成”。
7. 在“输出文本”中复制生成结果。

## 颜色选择

点击“添加颜色”或“修改”会打开内置颜色选择窗口：

- “基本颜色”可快速选择常用颜色。
- “自定义颜色”可保存当前颜色，方便重复使用。
- RGB 输入框可分别输入红、绿、蓝通道值。
- HEX 输入框可直接输入十六进制颜色值。
- 点击“添加到自定义颜色”会将当前颜色保存到自定义色槽。

## 模板说明

模板下拉框提供内置渐变方案，例如：

- Rainbow
- Heat Map
- Terminal
- Mantle
- Combi

选择模板后会自动替换当前色标列表。

## 输出格式

生成结果使用 Terraria 富文本颜色格式：

```text
[c/ff0000:示][c/ffaa00:例][c/ffff00:文][c/00ff00:本]
```

空白字符会被保留，不会包裹颜色标签。

## 构建方式

需要 Windows 与 .NET SDK。

```bash
dotnet build GradientGenerator.sln
```

运行 Debug 构建产物：

```text
GradientGenerator/bin/Debug/net10.0-windows/GradientGenerator.exe
```

## 项目结构

```text
GradientGenerator.sln
GradientGenerator/
  App.xaml
  MainWindow.xaml
  MainWindow.xaml.cs
  ColorPickerWindow.xaml
  ColorPickerWindow.xaml.cs
  Templates.cs
  GradientGenerator.csproj
  GradientGenerator.ico
```

## GitHub

仓库地址：<https://github.com/bilimoing/GradientGenerator>

## 作者

末泠
