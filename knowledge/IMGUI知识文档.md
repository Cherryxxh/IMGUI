# Unity IMGUI 知识文档

> 整理自基础控件知识点练习题代码，并补充额外知识点与注意事项。

---

## 目录

1. [GUI 概述：工作原理和主要作用](#1-gui-概述工作原理和主要作用)
2. [文本和按钮控件](#2-文本和按钮控件)
3. [多选框和单选框](#3-多选框和单选框)
4. [输入框和拖动条](#4-输入框和拖动条)
5. [图片绘制和框](#5-图片绘制和框)
6. [工具栏和选择网格](#6-工具栏和选择网格)
7. [滚动列表和分组](#7-滚动列表和分组)
8. [窗口](#8-窗口)
9. [自定义皮肤](#9-自定义皮肤)
10. [自动布局 GUILayout](#10-自动布局-guilayout)
11. [补充知识：面板管理](#11-补充知识面板管理)
12. [补充知识：GUIStyle 详解](#12-补充知识guistyle-详解)
13. [补充知识：GUIContent 详解](#13-补充知识guicontent-详解)
14. [常见问题与注意事项](#14-常见问题与注意事项)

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

## 6. 工具栏和选择网格

### 6.1 工具栏 Toolbar

`GUI.Toolbar` 是一组互斥按钮的集合，点击任意一个自动选中，**返回选中项的索引**（从 0 开始）：

```csharp
private int toolbarIndex = 0;
private string[] toolbarInfos = new string[] { "强化", "进阶", "幻化" };

private void OnGUI()
{
    toolbarIndex = GUI.Toolbar(
        new Rect(0, 0, 200, 30),  // 位置和尺寸
        toolbarIndex,              // 当前选中的索引
        toolbarInfos               // 各选项的文字数组
    );

    // 根据索引执行不同逻辑
    switch (toolbarIndex)
    {
        case 0:
            // "强化" 被选中 → 显示强化面板
            break;
        case 1:
            // "进阶" 被选中 → 显示进阶面板
            break;
        case 2:
            // "幻化" 被选中 → 显示幻化面板
            break;
    }
}
```

### 6.2 选择网格 SelectionGrid

`GUI.SelectionGrid` 是 Toolbar 的**多行版本**，多了一个参数 `xCount` 控制**每行最多几个按钮**：

```csharp
private int selGridIndex = 0;

// xCount=1 → 竖排，每行1个按钮
selGridIndex = GUI.SelectionGrid(
    new Rect(0, 50, 200, 60),
    selGridIndex,
    toolbarInfos,
    1                           // 每行最多1个 → 竖排
);

// xCount=3 → 横排，每行最多3个按钮
selGridIndex = GUI.SelectionGrid(
    new Rect(0, 120, 200, 60),
    selGridIndex,
    toolbarInfos,
    3                           // 每行最多3个 → 横排
);
```

### 6.3 Toolbar vs SelectionGrid vs Toggle

| 控件 | 特点 | 适用场景 |
|------|------|----------|
| `GUI.Toggle` | 手动管理每个选项的选中状态 | 独立开关（音乐开/关） |
| `GUI.Toolbar` | 自动互斥，只能横排 | 顶部标签页切换 |
| `GUI.SelectionGrid` | 自动互斥，可横可竖 | 侧边栏菜单、技能选择面板 |

### 6.4 实战示例：配合面板切换

```csharp
public class TestPanel : MonoBehaviour
{
    public Rect toolbarPos;
    public Rect selGridPos;
    public string[] strs = new string[] { "装备", "进阶", "幻化" };
    private int nowSelIndex = 0;
    public Rect labelPos;

    private void OnGUI()
    {
        // 上面一行 Toolbar（横排）
        nowSelIndex = GUI.Toolbar(toolbarPos, nowSelIndex, strs);

        // 左边一列 SelectionGrid（竖排）
        nowSelIndex = GUI.SelectionGrid(selGridPos, nowSelIndex, strs, 1);

        // 根据选中项切换内容
        switch (nowSelIndex)
        {
            case 0:
                GUI.Label(labelPos, "装备信息");
                break;
            case 1:
                GUI.Label(labelPos, "进阶信息");
                break;
            case 2:
                GUI.Label(labelPos, "幻化信息");
                break;
        }
    }
}
```

> **注意**：Toolbar 和 SelectionGrid 共享同一个 `nowSelIndex`，所以点工具栏和点网格会**同步更新**选中状态。

---

## 7. 滚动列表和分组

### 7.1 分组 BeginGroup / EndGroup

用于批量控制一组控件的位置。可以把一组控件"打包"，统一偏移：

```csharp
public Rect groupPos;  // 比如 (300, 200, 200, 100)

private void OnGUI()
{
    // BeginGroup 之后，内部所有控件的坐标都以 groupPos 的左上角为原点
    GUI.BeginGroup(groupPos);

    // 这里 (0, 0) 实际在屏幕上的 (300, 200)
    GUI.Button(new Rect(0, 0, 100, 50), "测试按钮");
    GUI.Label(new Rect(0, 60, 100, 20), "Label信息");

    GUI.EndGroup();
}
```

**核心理解**：
- `BeginGroup` ≠ "创建一块区域来裁剪绘制" — 它只做**坐标偏移**
- 超出 Group 范围的控件**仍然会被绘制**（不会自动裁剪）
- Group 可以嵌套

**典型用途**：移动整个面板时，只需修改 `groupPos` 的 x/y，内部所有控件自动跟随。

### 7.2 滚动列表 BeginScrollView / EndScrollView

当内容超出可视区域时，提供滚动功能：

```csharp
public Rect scPos;      // 可见区域（窗口大小），比如 (0, 0, 200, 120)
public Rect showPos;    // 内容总区域（大于可见区域才会出现滚动条）
private Vector2 nowPos; // 当前滚动位置

private void OnGUI()
{
    nowPos = GUI.BeginScrollView(scPos, nowPos, showPos);

    // 内部控件的坐标基于 showPos 的左上角
    GUI.Toolbar(new Rect(0, 0, 300, 50), 0, strs);
    GUI.Toolbar(new Rect(0, 60, 300, 50), 0, strs);
    GUI.Toolbar(new Rect(0, 120, 300, 50), 0, strs);
    GUI.Toolbar(new Rect(0, 180, 300, 50), 0, strs);

    GUI.EndScrollView();
}
```

**三个参数的含义**：

```
scPos    → 你手机上看到的屏幕（可视窗口）
showPos  → 整个网页的总面积（内容区域，大于 scPos 时才出现滚动条）
nowPos   → 当前手指滑到了哪里（滚动偏移量，由 BeginScrollView 返回更新）
```

### 7.3 实战：动态高度的滚动列表

```csharp
public class ScrollViewTestPanel : MonoBehaviour
{
    public Rect svPos;        // 可视区域
    public Rect showPos;      // 内容区域（高度动态计算）
    private Vector2 nowPos;   // 滚动位置
    public string[] strs;     // 数据源

    private void OnGUI()
    {
        // 根据数据量动态计算内容区域高度
        showPos.height = strs.Length * 30;

        nowPos = GUI.BeginScrollView(svPos, nowPos, showPos);

        for (int i = 0; i < strs.Length; i++)
        {
            GUI.Label(new Rect(0, i * 30, 100, 30), strs[i]);
        }

        GUI.EndScrollView();
    }
}
```

> **关键点**：如果 `showPos.height` ≤ `svPos.height`，滚动条不会出现；只有内容大于可视区域时才能滚动。

### 7.4 Group 与 ScrollView 配合使用

```csharp
// 常见组合：先分组定位，再在组内放滚动区域
GUI.BeginGroup(new Rect(200, 150, 250, 300));

nowPos = GUI.BeginScrollView(
    new Rect(0, 0, 250, 300),  // 组内滚动视口
    nowPos,
    new Rect(0, 0, 230, 500)   // 内容
);
// ... 绘制滚动内容
GUI.EndScrollView();

GUI.EndGroup();
```

---

## 8. 窗口

### 8.1 普通窗口 GUI.Window

创建一个可独立绘制的矩形面板，通过**委托函数**绘制其内部内容：

```csharp
private void OnGUI()
{
    // 参数：唯一ID, 位置与大小, 绘制函数, 标题文字
    GUI.Window(1, new Rect(100, 100, 200, 150), DrawWindow, "测试窗口");
    GUI.Window(2, new Rect(100, 350, 200, 150), DrawWindow, "测试窗口2");
}

// 窗口绘制函数 —— 通过 id 区分不同窗口
private void DrawWindow(int id)
{
    switch (id)
    {
        case 1:
            GUI.Button(new Rect(0, 30, 30, 20), "1");
            break;
        case 2:
            GUI.Button(new Rect(0, 30, 30, 20), "2");
            break;
    }
}
```

**窗口内控件的坐标**：原点在**窗口标题栏下方内容的左上角**，x 向右，y 向下。

### 8.2 模态窗口 GUI.ModalWindow

```csharp
GUI.ModalWindow(3, new Rect(300, 100, 200, 150), DrawWindow, "模态窗口");
```

**作用**：打开后，窗口**之外的所有控件都无法被点击**，只能操作窗口内的控件。非常适合"确认退出"、"提示框"这类场景。

### 8.3 拖动窗口 + GUI.DragWindow

```csharp
private Rect dragWinPos = new Rect(400, 400, 200, 150);

private void OnGUI()
{
    // 把 Rect 赋值给 Window 的返回值，拖动后位置会更新
    dragWinPos = GUI.Window(4, dragWinPos, DrawWindow, "拖动窗口");
}

private void DrawWindow(int id)
{
    // DragWindow 必须写在窗口绘制函数内部
    // 无参重载 = 整个窗口区域都能拖动
    GUI.DragWindow();

    // 有参重载 = 只有指定 Rect 区域可拖动
    // 这里设置只有顶部 1000x20 的标题栏区域可拖动
    GUI.DragWindow(new Rect(0, 0, 1000, 20));
}
```

> **重要**：`GUI.DragWindow()` **必须写在窗口绘制函数内部**才能生效。通常只让标题栏区域可拖动，避免拖按钮时误触窗口移动。

### 8.4 实战：模态窗口做退出确认

```csharp
public class QuitTipPanel : MonoBehaviour
{
    private static QuitTipPanel instance;

    public static void ShowMe() { /* 激活对象 */ }
    public static void HideMe() { /* 隐藏对象 */ }

    public Rect winPos;
    public Rect labPos;
    public Rect btnPos1;
    public Rect btnPos2;

    private void Awake()
    {
        instance = this;
        HideMe();  // 默认隐藏
    }

    private void OnGUI()
    {
        // 模态窗口 —— 打开时下方按钮点不到
        GUI.ModalWindow(1, winPos, DrawWindow, "提示");
    }

    private void DrawWindow(int id)
    {
        GUI.Label(labPos, "是否退出");

        if (GUI.Button(btnPos1, "退出"))
        {
            Application.Quit();
        }

        if (GUI.Button(btnPos2, "取消"))
        {
            HideMe();
            BeginPanel.ShowMe();  // 回到开始界面
        }
    }
}
```

### 8.5 窗口总结

| 类型 | 方法 | 使用场景 |
|------|------|----------|
| 普通窗口 | `GUI.Window` | 可拖动的面板、工具浮窗 |
| 模态窗口 | `GUI.ModalWindow` | 确认对话框、警告提示（必须处理才能继续） |
| 拖动 | `GUI.DragWindow` | 让窗口可被玩家拖动（写在窗口函数内） |

---

## 9. 自定义皮肤

### 9.1 全局颜色控制

三个静态属性用于批量改变控件颜色：

```csharp
// 全局颜色 —— 同时影响背景和文字（与下面两个相乘）
GUI.color = Color.red;

// 文字着色 —— 仅影响文字颜色
GUI.contentColor = Color.yellow;

// 背景着色 —— 仅影响背景元素颜色
GUI.backgroundColor = Color.red;
```

**颜色计算公式**：

```
最终文字颜色 = 状态颜色 × GUI.color × GUI.contentColor
最终背景颜色 = 状态颜色 × GUI.color × GUI.backgroundColor
```

> **注意**：设置了全局颜色后，后续所有控件都会受影响。用完记得恢复：
> ```csharp
> Color oldColor = GUI.color;
> GUI.color = Color.red;
> // ... 绘制 ...
> GUI.color = oldColor;
> ```

### 9.2 整体皮肤 GUISkin

```csharp
public GUISkin skin;

private void OnGUI()
{
    // 切换全局皮肤
    GUI.skin = skin;
    GUI.Button(new Rect(0, 0, 100, 30), "测试按钮");   // 使用 skin 的 button 风格
    GUI.Label(new Rect(0, 50, 100, 30), "测试文本");    // 使用 skin 的 label 风格

    // 恢复默认皮肤
    GUI.skin = null;
    GUI.Button(new Rect(0, 100, 100, 30), "默认按钮");   // 使用 Unity 默认风格
}
```

**重要规则**：

| 情况 | 结果 |
|------|------|
| `GUI.skin = skin` 后，不传 GUIStyle | ✅ 使用皮肤中的对应控件风格 |
| `GUI.skin = skin` 后，传了自定义 GUIStyle | ❌ 皮肤无效，使用传入的 GUIStyle |

### 9.3 创建 GUISkin 资源

1. 在 Project 窗口右键 → `Create` → `GUI Skin`
2. 选中资源，在 Inspector 中可以编辑每种控件的默认样式（Label、Button、Toggle、Box 等）
3. 拖到脚本的 `public GUISkin skin` 字段中

**GUISkin 的结构**：

```
GUISkin 资源
├── Font               —— 默认字体
├── Box                —— GUI.Box 的默认样式
├── Button             —— GUI.Button 的默认样式
├── Label              —— GUI.Label 的默认样式
├── Toggle             —— GUI.Toggle 的默认样式
├── Window             —— GUI.Window 的默认样式
├── TextField          —— GUI.TextField 的默认样式
├── HorizontalSlider   —— 水平滑块的默认样式
├── VerticalSlider     —— 垂直滑块的默认样式
├── HorizontalScrollbar—— 水平滚动条样式
├── VerticalScrollbar  —— 垂直滚动条样式
└── customStyles[]     —— 自定义命名样式数组
```

### 9.4 GUIStyle 单控件定制 vs GUISkin 全局换肤

| 方式 | 粒度 | 适用场景 |
|------|------|----------|
| `GUIStyle` | 单个控件 | 个别按钮需要特殊外观 |
| `GUI.color` | 影响后续所有 | 临时变色、高亮提示 |
| `GUISkin` | 整套替换 | 整个游戏/工具统一换风格 |

---

## 10. 自动布局 GUILayout

### 10.1 基本概念

`GUILayout` 是自动布局版本的控件，**不需要手动指定 Rect 位置**，控件自动按顺序排列：

```csharp
// 固定布局（之前学的）
GUI.Button(new Rect(0, 0, 100, 30), "按钮1");   // 必须指定位置
GUI.Button(new Rect(0, 40, 100, 30), "按钮2");  // 必须手动算 y 偏移

// 自动布局（新学）
GUILayout.Button("按钮1");   // 自动排在下面
GUILayout.Button("按钮2");   // 自动排在下面
```

> **注意**：GUILayout 主要用于**编辑器开发**，做游戏 UI 不太合适（性能不如 Canvas/UGUI）。

### 10.2 水平/垂直排列

```csharp
// 垂直排列（从上到下）
GUILayout.BeginVertical();
GUILayout.Button("第一行");
GUILayout.Button("第二行");
GUILayout.Button("第三行");
GUILayout.EndVertical();

// 水平排列（从左到右）
GUILayout.BeginHorizontal();
GUILayout.Button("左");
GUILayout.Button("中");
GUILayout.Button("右");
GUILayout.EndHorizontal();
```

### 10.3 配合 GUI.BeginGroup 使用

```csharp
GUI.BeginGroup(new Rect(100, 100, 200, 300));

GUILayout.BeginVertical();
GUILayout.Button("123", GUILayout.Width(200));
GUILayout.Button("245666656565");              // 自动宽度
GUILayout.Button("235", GUILayout.ExpandWidth(false)); // 不自动扩展
GUILayout.EndVertical();

GUI.EndGroup();
```

### 10.4 GUILayoutOption 布局选项

| 选项 | 说明 |
|------|------|
| `GUILayout.Width(200)` | 固定宽度 200 |
| `GUILayout.Height(100)` | 固定高度 100 |
| `GUILayout.MinWidth(50)` | 最小宽度 50 |
| `GUILayout.MinHeight(50)` | 最小高度 50 |
| `GUILayout.MaxWidth(100)` | 最大宽度 100 |
| `GUILayout.MaxHeight(100)` | 最大高度 100 |
| `GUILayout.ExpandWidth(true)` | 允许自动扩展宽度以填充剩余空间 |
| `GUILayout.ExpandWidth(false)` | 禁止扩展宽度 |
| `GUILayout.ExpandHeight(true)` | 允许自动扩展高度 |
| `GUILayout.ExpandHeight(false)` | 禁止扩展高度 |

### 10.5 弹性空间 FlexibleSpace

```csharp
GUILayout.BeginHorizontal();

GUILayout.Button("左对齐");
GUILayout.FlexibleSpace();    // 弹性空间，把左右两端推开
GUILayout.Button("右对齐");

GUILayout.EndHorizontal();
```

### 10.6 GUI vs GUILayout 选择

| 特性 | GUI（固定布局） | GUILayout（自动布局） |
|------|-----------------|----------------------|
| 位置控制 | 手动计算 Rect | 自动排列 |
| 适用场景 | 游戏内调试 UI | 编辑器工具窗口 |
| 灵活性 | 高，精确控制每个像素 | 中，依赖布局规则 |
| 代码量 | 多（需要算坐标） | 少（自动排列） |

---

## 11. 补充知识：面板管理

### 11.1 面板显隐的三种方法

从课程实战代码中总结的三种面板管理方式：

| 方法 | 说明 | 适用场景 |
|------|------|----------|
| 同一 OnGUI 中控制 | 通过 `bool` 标识在同一函数中控制哪些控件显示 | 简单界面，控件较少 |
| 控制脚本 enable | 挂载在同一个对象上，通过 `enabled` 控制脚本是否执行 | 中等复杂度 |
| 控制对象 active | 挂载在不同对象上，通过 `SetActive()` 控制对象显隐 | 多面板大型界面 |

### 11.2 面板间通信的标准模式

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

## 12. 补充知识：GUIStyle 详解

### 12.1 什么是 GUIStyle

`GUIStyle` 是控制 IMGUI 控件外观的类，可以自定义字体、颜色、背景、边距、对齐等属性。

### 12.2 常用属性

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

### 12.3 代码中创建 GUIStyle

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

### 12.4 GUI.skin 全局皮肤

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

## 13. 补充知识：GUIContent 详解

### 13.1 GUIContent 的作用

`GUIContent` 是对控件显示内容的封装，包含**文本**、**图片**和 **Tooltip** 三部分：

```csharp
// 创建 GUIContent
GUIContent content = new GUIContent("按钮文字", texture, "这是工具提示");

GUI.Button(rect, content);
```

### 13.2 GUIContent 常用构造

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

## 14. 常见问题与注意事项

### 14.1 OnGUI 性能

- OnGUI **每帧可能被调用多次**（每个 Event 一次），所以不要在其中写复杂逻辑
- 不要每帧 `new GUIStyle()`，应当缓存
- 大量控件时应考虑使用 `GUI.changed` 来判断是否有变化再执行逻辑

### 14.2 GUI 坐标系

- GUI 坐标系**原点在屏幕左上角**，x 向右，y 向下
- 与 Unity 世界坐标（y 向上）不同，需要特别留意

### 14.3 控件不可见/不可交互的常见原因

1. **位置/尺寸为 0**：Rect 未正确设置
2. **被其他控件遮挡**：IMGUI 的绘制顺序就是层级顺序，后绘制的在上面
3. **GUIStyle 的 overflow/padding 过大**：导致内容被挤到不可见区域

### 14.4 GUI.changed 与 GUI.enabled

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

### 14.5 IMGUI vs UGUI 选择建议

| 场景 | 推荐方案 |
|------|----------|
| 编辑器工具、Inspector 面板 | IMGUI |
| 游戏内调试工具 | IMGUI |
| 游戏正式 UI（HUD、菜单、背包等） | UGUI（Canvas） |
| 跨平台适配需求高的 UI | UGUI |
| 快速原型验证 | IMGUI 或 UGUI 均可 |

### 14.6 EditorWindow 中的 IMGUI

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

> **文档说明**：本文档第 1-10 节的核心代码来源于 `所有知识点代码` Lesson1~10，第 11-14 节为补充知识。建议读者先按顺序学习前 10 节的基本控件，再阅读补充内容加深理解。
