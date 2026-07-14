# Unity IMGUI 知识文档

> 整理自基础控件知识点练习题代码，并补充额外知识点与注意事项。

---

## 目录

1. [GUI 概述：工作原理和主要作用](#1-gui-概述工作原理和主要作用)
2. [文本和按钮控件](#2-文本和按钮控件)
3. [多选框和单选框](#3-多选框和单选框)
4. [输入框和拖动条](#4-输入框和拖动条)
5. [图片绘制和框](#5-图片绘制和框)
6. [补充知识：面板管理](#6-补充知识面板管理)
7. [补充知识：GUIStyle 详解](#7-补充知识guistyle-详解)
8. [补充知识：GUIContent 详解](#8-补充知识guicontent-详解)
9. [常见问题与注意事项](#9-常见问题与注意事项)

---

## 1. GUI 概述：工作原理和主要作用

### 1.1 什么是 IMGUI

**全称**：即时模式游戏用户交互界面（Immediate Mode GUI）

在 Unity 中一般简称为 **GUI**，它是一个**代码驱动的 UI 系统**。与 UGUI（基于 GameObject 的可视化 UI 系统）不同，IMGUI 完全通过代码来绘制和控制界面。

### 1.2 GUI 的主要作用

| 用途 | 说明 |
|------|------|
| 程序调试工具 | 创建游戏内调试面板、数据显示窗口 |
| 自定义检视面板 | 为脚本组件创建自定义 Inspector 面板 |
| 编辑器扩展 | 创建新的编辑器窗口和工具以扩展 Unity 本身 |

> **重要提示**：不要用 IMGUI 为玩家制作正式的 UI 功能。应该使用 UGUI（Canvas 系统）来制作玩家界面。IMGUI 主要用于开发阶段的调试和编辑器工具。

### 1.3 GUI 的工作原理

在继承 `MonoBehaviour` 的脚本中，通过 `OnGUI()` 函数调用 `GUI` 类提供的静态方法来绘制界面：

```csharp
private void OnGUI()
{
    // 在其中书写 GUI 相关代码即可显示 GUI 内容
}
```

### 1.4 OnGUI 的执行时机

| 要点 | 说明 |
|------|------|
| 执行频率 | **每帧执行**，专门用于绘制 GUI 界面 |
| 生命周期位置 | `LateUpdate` 之后，`OnDisable` 之前 |
| 适用范围 | 只要是继承 `MonoBehaviour` 的脚本，都可以在 `OnGUI` 中绘制 GUI |

> **注意**：由于 OnGUI 每帧执行，应尽量避免在其中进行复杂的计算逻辑，只保留与界面绘制和交互直接相关的代码。

### 1.5 补充：OnGUI 与 Event 系统

`OnGUI` 中每帧都会调用一次，Unity 会自动处理 Event 队列中的所有事件（鼠标、键盘等）。可以通过 `Event.current` 获取当前事件：

```csharp
private void OnGUI()
{
    Event e = Event.current;
    if (e.isKey && e.keyCode == KeyCode.Escape)
    {
        Debug.Log("ESC 被按下");
    }
}
```

---

## 2. 文本和按钮控件

### 2.1 GUI 控件绘制的共同点

所有 GUI 控件的绘制函数都是 `GUI` 公共类中提供的**静态函数**，直接调用即可。它们的参数都大同小异：

| 参数类型 | 说明 | 对应类型 |
|----------|------|----------|
| 位置信息 | 控件的 x, y 位置和 w, h 尺寸 | `Rect` |
| 显示文本 | 控件上显示的文字 | `string` |
| 图片信息 | 控件上显示的图片 | `Texture` |
| 综合信息 | 同时包含文本、图片、Tooltip | `GUIContent` |
| 自定义样式 | 控制控件外观 | `GUIStyle` |

> 每一种控件都有多种重载，是各个参数的排列组合。**必备的参数是位置信息和显示信息**。

### 2.2 文本控件 Label

```csharp
// 基本使用 - 纯文本
GUI.Label(new Rect(0, 0, 100, 20), "唐老狮欢迎你", style);

// 显示图片
GUI.Label(rect, tex);

// 综合使用 - GUIContent
GUI.Label(rect1, content);
```

**补充知识**：Label 控件只是显示内容，不响应任何交互。如果需要可交互的文本，可以考虑使用 `GUI.SelectionGrid` 或配合按钮使用。

### 2.3 按钮控件

#### 普通按钮 Button

```csharp
// 在按钮范围内按下鼠标再抬起鼠标，才算一次点击，才会返回 true
if (GUI.Button(btnRect, btnContent, btnStyle))
{
    Debug.Log("按钮被点击");
}
```

#### 长按按钮 RepeatButton

```csharp
// 只要在按钮范围内按住鼠标，就会一直返回 true
if (GUI.RepeatButton(btnRect, btnContent))
{
    Debug.Log("长按按钮被点击");
}
```

### 2.4 补充：Tooltip 系统

可以通过 `GUI.tooltip` 获取当前鼠标悬停控件的 tooltip 信息：

```csharp
// 创建带 tooltip 的 GUIContent
GUIContent content = new GUIContent("按钮文字", "这是鼠标悬停时显示的提示信息");
GUI.Button(rect, content);

// 获取当前 tooltip
Debug.Log(GUI.tooltip);
```

### 2.5 补充：常用按钮交互注意事项

| 场景 | 建议 |
|------|------|
| 单次触发（如菜单选择） | 使用 `GUI.Button` |
| 持续变化（如 +/- 数值调节） | 使用 `GUI.RepeatButton` |
| 开关状态 | 使用 `GUI.Toggle`（见第3节） |

---

## 3. 多选框和单选框

### 3.1 多选框 Toggle

```csharp
private bool isSel;

// 普通样式
isSel = GUI.Toggle(new Rect(0, 0, 100, 30), isSel, "效果开关");
```

`Toggle` 返回当前是否被选中的 `bool` 值，需要用一个 `bool` 变量来保存状态。

### 3.2 自定义样式时的显示问题

使用自定义 `GUIStyle` 时，如果发现 Toggle 的勾选框没有正常显示，通常需要调整以下两个样式属性：

| 属性 | 说明 |
|------|------|
| `fixedWidth` / `fixedHeight` | 修改控件的固定宽高 |
| `padding` | 修改从 GUIStyle 边缘到内容起始处的空间 |

```csharp
// 在 Inspector 中设置或代码中设置
style.fixedWidth = 100;
style.fixedHeight = 30;
style.padding = new RectOffset(25, 0, 0, 0);  // 左25像素留白给勾选框
```

### 3.3 单选框（Radio Button）

Unity IMGUI **没有原生的单选框控件**。单选框是基于 `Toggle` 的实现，核心思路是：**通过一个 int 标识来决定当前选中哪一项**。

```csharp
private int nowSelIndex = 1;

if (GUI.Toggle(new Rect(0, 100, 100, 30), nowSelIndex == 1, "选项一"))
{
    nowSelIndex = 1;
}
if (GUI.Toggle(new Rect(0, 140, 100, 30), nowSelIndex == 2, "选项二"))
{
    nowSelIndex = 2;
}
if (GUI.Toggle(new Rect(0, 180, 100, 30), nowSelIndex == 3, "选项三"))
{
    nowSelIndex = 3;
}
```

### 3.4 补充：使用 Toolbar 实现单选

Unity IMGUI 提供了原生单选工具栏：

```csharp
private int selected = 0;
private string[] options = { "选项一", "选项二", "选项三" };

selected = GUI.Toolbar(new Rect(0, 0, 300, 30), selected, options);
```

### 3.5 补充：Toggle 组管理技巧

如果有多个 Toggle 需要统一管理，建议封装为方法：

```csharp
private bool[] toggles = new bool[5];

private void OnGUI()
{
    GUI.BeginGroup(new Rect(10, 10, 200, 300));
    for (int i = 0; i < toggles.Length; i++)
    {
        toggles[i] = GUI.Toggle(
            new Rect(0, i * 30, 200, 25),
            toggles[i],
            $"选项 {i + 1}"
        );
    }
    GUI.EndGroup();
}
```

---

## 4. 输入框和拖动条

### 4.1 输入框 TextField

```csharp
private string inputStr = "";

// 参数：位置, 当前文本, 最大字符长度
inputStr = GUI.TextField(new Rect(0, 0, 100, 30), inputStr, 5);
```

### 4.2 密码输入框 PasswordField

```csharp
private string inputPW = "";

// 第三个参数是密码掩码字符
inputPW = GUI.PasswordField(new Rect(0, 50, 100, 30), inputPW, '★');
```

### 4.3 水平拖动条 HorizontalSlider

```csharp
private float nowValue = 0.5f;

// 参数：位置, 当前值, 最小值(left), 最大值(right)
nowValue = GUI.HorizontalSlider(
    new Rect(0, 100, 100, 50), nowValue, 0, 1
);
```

### 4.4 竖直拖动条 VerticalSlider

```csharp
nowValue = GUI.VerticalSlider(
    new Rect(0, 150, 50, 100), nowValue, 0, 1
);
```

### 4.5 补充：数值显示与滑块联动

通常拖动条需要配合文本显示当前数值：

```csharp
private float volume = 0.5f;

private void OnGUI()
{
    // 滑块
    volume = GUI.HorizontalSlider(
        new Rect(10, 30, 150, 20), volume, 0, 1
    );
    // 数值显示
    GUI.Label(new Rect(165, 30, 50, 20), volume.ToString("F2"));
    // 标签
    GUI.Label(new Rect(10, 10, 60, 20), "音量");
}
```

### 4.6 补充：TextArea 多行文本

除了单行 `TextField`，还支持多行文本区域：

```csharp
private string multiLine = "多行文本内容...";

multiLine = GUI.TextArea(new Rect(0, 0, 200, 100), multiLine, 500);
```

---

## 5. 图片绘制和框

### 5.1 图片绘制 DrawTexture

```csharp
GUI.DrawTexture(texPos, tex, mode, alpha, wh);
```

#### ScaleMode 缩放模式

| 模式 | 说明 |
|------|------|
| `StretchToFill` | 始终填充满传入的 Rect 范围（默认，可能变形） |
| `ScaleToFit` | 自动根据宽高比计算，不会拉变形，图片完全显示 |
| `ScaleAndCrop` | 根据宽高比计算并进行裁剪，保证填满且不变形 |

#### Alpha 透明通道

`alpha` 参数用于控制图片是否开启透明通道（`true` 表示透明部分正常透明）。

#### imageAspect 自定义宽高比

`wh` 参数用于自定义宽高比。如果不填或为 `0`，就使用图片的原始宽高比。

### 5.2 框绘制 Box

```csharp
// 绘制一个带边框的矩形区域
GUI.Box(texPos, "标题");
```

Box 常用于：
- 作为面板的**背景区域**
- 为控件提供**视觉分组**

### 5.3 补充：GUI 颜色控制

可以使用 `GUI.color` 来控制后续控件的颜色：

```csharp
// 保存原始颜色
Color oldColor = GUI.color;

// 设置新颜色
GUI.color = Color.red;
GUI.Box(rect1, "红色框");

// 半透明效果
GUI.color = new Color(1, 1, 1, 0.5f);
GUI.DrawTexture(rect2, texture);

// 恢复原始颜色
GUI.color = oldColor;
```

### 5.4 补充：GUI 区域裁剪 BeginGroup

```csharp
// 创建一个组，其内部所有绘制坐标都相对于组的左上角
GUI.BeginGroup(new Rect(50, 50, 300, 200));
// 这里的坐标是相对于组的
GUI.Box(new Rect(0, 0, 300, 200), "面板");
GUI.Label(new Rect(10, 10, 100, 20), "组内文本");
GUI.EndGroup();
```

---

## 6. 补充知识：面板管理

### 6.1 面板显隐的三种方法

从课程实战代码中总结的三种面板管理方式：

| 方法 | 说明 | 适用场景 |
|------|------|----------|
| 同一 OnGUI 中控制 | 通过 `bool` 标识在同一函数中控制哪些控件显示 | 简单界面，控件较少 |
| 控制脚本 enable | 挂载在同一个对象上，通过 `enabled` 控制脚本是否执行 | 中等复杂度 |
| 控制对象 active | 挂载在不同对象上，通过 `SetActive()` 控制对象显隐 | 多面板大型界面 |

### 6.2 面板间通信的标准模式

使用**静态变量和静态方法**实现面板间互调：

```csharp
public class MyPanel : MonoBehaviour
{
    private static MyPanel instance;

    public static void ShowMe()
    {
        if (instance != null)
        {
            instance.gameObject.SetActive(true);
        }
    }

    public static void HideMe()
    {
        if (instance != null)
        {
            instance.gameObject.SetActive(false);
        }
    }

    private void Awake()
    {
        instance = this;
        // 注意：如果一开始需要隐藏，Awake 中调用 HideMe()
        // 要确保对象初始是激活的，否则 Awake 不会执行
    }
}
```

> **关键点**：使用这种模式时，对象一开始**不能失活**，否则 `Awake` 不会执行，`instance` 无法初始化。

---

## 7. 补充知识：GUIStyle 详解

### 7.1 什么是 GUIStyle

`GUIStyle` 是控制 IMGUI 控件外观的类，可以自定义字体、颜色、背景、边距、对齐等属性。

### 7.2 常用属性

| 属性 | 说明 |
|------|------|
| `font` | 字体 |
| `fontSize` | 字体大小 |
| `normal.textColor` | 正常状态下的文字颜色 |
| `hover.textColor` | 悬停状态下的文字颜色 |
| `active.textColor` | 按下状态下的文字颜色 |
| `normal.background` | 正常状态下的背景图 |
| `alignment` | 文本对齐方式（UpperLeft, MiddleCenter 等） |
| `fixedWidth` / `fixedHeight` | 固定宽高 |
| `padding` | 内边距（内容到边缘的空间） |
| `margin` | 外边距 |
| `stretchWidth` / `stretchHeight` | 是否拉伸填充 |
| `wordWrap` | 是否自动换行 |
| `richText` | 是否支持富文本标记 |

### 7.3 代码中创建 GUIStyle

```csharp
private GUIStyle myStyle;

private void OnGUI()
{
    if (myStyle == null)
    {
        myStyle = new GUIStyle(GUI.skin.button);  // 基于默认按钮样式
        myStyle.fontSize = 20;
        myStyle.normal.textColor = Color.white;
        myStyle.alignment = TextAnchor.MiddleCenter;
    }

    GUI.Button(new Rect(10, 10, 200, 50), "自定义按钮", myStyle);
}
```

> **注意**：避免在 `OnGUI` 中每帧 `new GUIStyle()`，应当在 `Awake`/`Start` 中初始化一次，或在首次使用时创建并缓存。

### 7.4 GUI.skin 全局皮肤

Unity 默认提供了一套 GUI Skin，通过 `GUI.skin` 访问。可以创建自定义的 `GUISkin` 资源文件来全局替换样式：

```csharp
public GUISkin customSkin;

private void OnGUI()
{
    GUI.skin = customSkin;  // 切换全局皮肤
    // 后续所有控件使用 customSkin 中的样式
}
```

---

## 8. 补充知识：GUIContent 详解

### 8.1 GUIContent 的作用

`GUIContent` 是对控件显示内容的封装，包含**文本**、**图片**和 **Tooltip** 三部分：

```csharp
// 创建 GUIContent
GUIContent content = new GUIContent("按钮文字", texture, "这是工具提示");

GUI.Button(rect, content);
```

### 8.2 GUIContent 常用构造

```csharp
// 纯文本
new GUIContent("文本内容")

// 纯图片
new GUIContent(texture)

// 文本 + 图片
new GUIContent("文本", texture)

// 文本 + Tooltip
new GUIContent("文本", "提示信息")

// 全部参数
new GUIContent("文本", texture, "提示信息")
```

---

## 9. 常见问题与注意事项

### 9.1 OnGUI 性能

- OnGUI **每帧可能被调用多次**（每个 Event 一次），所以不要在其中写复杂逻辑
- 不要每帧 `new GUIStyle()`，应当缓存
- 大量控件时应考虑使用 `GUI.changed` 来判断是否有变化再执行逻辑

### 9.2 GUI 坐标系

- GUI 坐标系**原点在屏幕左上角**，x 向右，y 向下
- 与 Unity 世界坐标（y 向上）不同，需要特别留意

### 9.3 控件不可见/不可交互的常见原因

1. **位置/尺寸为 0**：Rect 未正确设置
2. **被其他控件遮挡**：IMGUI 的绘制顺序就是层级顺序，后绘制的在上面
3. **GUIStyle 的 overflow/padding 过大**：导致内容被挤到不可见区域

### 9.4 GUI.changed 与 GUI.enabled

```csharp
// 检测本帧是否有 GUI 控件的值发生了变化
if (GUI.changed)
{
    Debug.Log("有控件值发生了变化");
}

// 禁用/启用后续控件的交互
GUI.enabled = false;
GUI.Button(rect, "这个按钮不可点击");
GUI.enabled = true;
```

### 9.5 IMGUI vs UGUI 选择建议

| 场景 | 推荐方案 |
|------|----------|
| 编辑器工具、Inspector 面板 | IMGUI |
| 游戏内调试工具 | IMGUI |
| 游戏正式 UI（HUD、菜单、背包等） | UGUI（Canvas） |
| 跨平台适配需求高的 UI | UGUI |
| 快速原型验证 | IMGUI 或 UGUI 均可 |

### 9.6 EditorWindow 中的 IMGUI

除了在 `MonoBehaviour.OnGUI` 中使用，IMGUI 更常用于编辑器扩展：

```csharp
using UnityEditor;

public class MyToolWindow : EditorWindow
{
    [MenuItem("Tools/My Tool")]
    public static void ShowWindow()
    {
        GetWindow<MyToolWindow>("我的工具");
    }

    private void OnGUI()
    {
        GUILayout.Label("这是一个编辑器工具窗口");
        if (GUILayout.Button("执行操作"))
        {
            Debug.Log("执行了操作");
        }
    }
}
```

> 在 EditorWindow 中，推荐使用 `GUILayout`（自动布局）代替 `GUI`（固定布局），能更好地适配窗口大小变化。

---

> **文档说明**：本文档第 1-5 节的核心代码来源于 `基础控件知识点练习题代码汇总`，第 6-9 节为补充知识。建议读者先按顺序学习前 5 节的基本控件，再阅读补充内容加深理解。
