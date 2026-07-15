# SJXXM Custom GUI — 基于 Unity IMGUI 的控件系统

## 概述

这是一套在 Unity IMGUI 基础上封装的控件系统，目标是用**面向对象的方式**组织 GUI 代码，支持编辑器模式和运行模式的统一使用。

## 目录结构

```
customgui/
├── Base/                          # 基础层（框架核心）
│   ├── CustomGuiPos.cs            # 位置计算器
│   ├── CustomGuicontrol.cs        # 控件抽象基类
│   └── CustomGuiRoot.cs           # 总控制器
│
└── control/                       # 控件层（具体控件）
    ├── CustomGuiLab.cs            # 文本标签
    ├── CustomGuiButton.cs         # 按钮
    ├── CustomGuiinput.cs          # 输入框
    ├── CustomGuiToggle.cs         # 多选框
    ├── CustomGuiToggleGroup.cs    # 单选框组
    ├── CustomGuiSlider.cs         # 拖动条
    └── CustomGuiTexture.cs        # 图片绘制
```

---

## 架构设计

### 三层结构

```
CustomGuiRoot（挂在顶层对象上）
    │
    │  [ExecuteAlways] 编辑模式下也运行
    │  OnGUI → 遍历子对象 → 依次调用 DrawGUI()
    ▼
CustomGuicontrol（抽象类，挂在每个控件对象上）
    │
    │  包含：位置(CustomGuiPos)、内容(GUIContent)、样式(GUIStyle)
    │  对外：DrawGUI()、事件订阅
    ▼
CustomGuiPos（纯数据类，[Serializable]）
    │
    │  输入：9点锚点 + 偏移 + 宽高
    └  输出：Pos 属性 → 计算好的 Rect
```

### 为什么用 Root 模式而不是每个控件各自 OnGUI

| 方案 | OnGUI 调用次数 | 绘制顺序 |
|------|---------------|----------|
| 每个控件加 `[ExecuteAlways]` | 控件数 × 每帧事件数，浪费 | 不可控 |
| Root 统一管理 | 1 × 每帧事件数 | `for` 循环精确控制 |

---

## 基类详解

### CustomGuiPos — 位置计算

通过**9 点锚点系统**计算控件的屏幕坐标，无需手动计算 Rect。

**两个锚点：**

| 字段 | 含义 | 选项 |
|------|------|------|
| `screenCenterPosType` | 控件贴在屏幕哪个位置 | LeftTop / CenterCenter / RightBottom 等 9 种 |
| `ControlCenterPosType` | 控件的哪个点作为锚点 | 同上 |

**其他参数：**

| 字段 | 说明 |
|------|------|
| `pos` | 相对于锚点的像素偏移 |
| `width` / `height` | 控件尺寸 |

**使用示例：**

```csharp
// 屏幕正中间，偏移 (0, -50)，大小 200×100
guiPos.screenCenterPosType = CustomGuiPosType.CenterCenter;
guiPos.ControlCenterPosType = CustomGuiPosType.CenterCenter;
guiPos.pos = new Vector2(0, -50);
guiPos.width = 200;
guiPos.height = 100;

Rect r = guiPos.Pos;  // 自动计算好的 Rect
```

### CustomGuicontrol — 控件基类

**核心字段：**

| 字段 | 类型 | 说明 |
|------|------|------|
| `guipos` | `CustomGuiPos` | 位置数据 |
| `guicontent` | `GUIContent` | 显示内容（文本+图片） |
| `guistyle` | `GUIStyle` | 控件样式 |
| `guistyletype` | `E_style` | `on` = 使用样式，`off` = 不用样式 |

**抽象方法（子类必须实现）：**

```csharp
protected abstract void Drawstyleoff();   // 无样式时怎么画
protected abstract void Drawstyleon();    // 有样式时怎么画
```

### CustomGuiRoot — 总控制器

挂在一个顶层 GameObject 上，自动收集所有子对象上的控件并统一绘制。

```csharp
[ExecuteAlways]   // 编辑模式下也执行 OnGUI
public class CustomGuiRoot : MonoBehaviour
```

**使用方法：**

1. 场景中创建一个空对象，命名为 `GUI Root`
2. 挂上 `CustomGuiRoot` 脚本
3. 在它下面创建子对象，各自挂上具体控件（Button、Label 等）
4. 编辑模式下就能看到 UI 效果

---

## 控件详解

### CustomGuiLab — 文本标签

```csharp
public class CustomGuiLab : CustomGuicontrol
```

- 无样式：`GUI.Label(pos, content)`
- 有样式：`GUI.Label(pos, content, style)`
- 纯展示，不响应交互

### CustomGuiButton — 按钮

```csharp
public event UnityAction ClickEvent;
```

- 无样式：`GUI.Button(pos, content)`
- 有样式：`GUI.Button(pos, content, style)`
- 事件：点击时触发 `ClickEvent`

**使用示例：**

```csharp
button.ClickEvent += () =>
{
    SceneManager.LoadScene("GameScene");
};
```

### CustomGuiinput — 输入框

```csharp
public event UnityAction<string> textchange;
public string oldtext;
```

- 无样式：`GUI.TextField(pos, text)`
- 有样式：`GUI.TextField(pos, text, style)`
- 事件：文字内容变化时触发 `textchange`，携带新文本
- `oldtext` 用于比对，保证只在真正变化时触发

**使用示例：**

```csharp
input.textchange += (newText) =>
{
    Debug.Log($"输入了: {newText}");
};
```

### CustomGuiToggle — 多选框

```csharp
public bool issel;                    // 当前选中状态
public event UnityAction<bool> changevalue;
```

- 无样式：`GUI.Toggle(pos, issel, content)`
- 有样式：`GUI.Toggle(pos, issel, content, style)`
- 事件：选中状态变化时触发 `changevalue`，携带新状态

> **注意**：Toggle **不会自动更新** `issel`，需要从外部赋值或通过事件控制。GUI.Toggle 返回值需要赋值给 `issel`：

```csharp
// CustomGuiToggle 内部应该这样写
issel = GUI.Toggle(pos, issel, content);
```

### CustomGuiToggleGroup — 单选框组

```csharp
public class CustomGuiToggleGroup : MonoBehaviour
public CustomGuiToggle[] toggles;     // 绑定一组 Toggle
```

- 不是 `CustomGuicontrol` 的子类，是独立的 MonoBehaviour
- 订阅每个 Toggle 的 `changevalue` 事件
- 当某个 Toggle 被选中时，**取消其他所有 Toggle 的选中状态**
- 保证至少一个被选中（最后一个选中的不能被取消）

**使用方法：** 任意对象挂上此脚本，把要做成单选框的多个 Toggle 拖入数组即可。

### CustomGuiSlider — 拖动条

```csharp
public float minvalue = 0;
public float maxvalue = 1;
public float nowvalue = 0;
public E_SliderType sliderType;       // Horizontal / Vertical
public GUIStyle stylethumb;           // 滑块样式
public event UnityAction<float> ValueChange;
```

- 支持水平和竖直两种方向
- 有样式时需要两个 GUIStyle：`guistyle`（滑条）+ `stylethumb`（滑块）
- 事件：值变化时触发 `ValueChange`，携带新数值

### CustomGuiTexture — 图片绘制

```csharp
public ScaleMode scalemode = ScaleMode.StretchToFill;
```

- 使用 `GUI.DrawTexture` 绘制图片
- 图片来源：`guicontent.image`
- 支持三种 ScaleMode：`StretchToFill` / `ScaleToFit` / `ScaleAndCrop`

---

## 快速上手

### 1. 搭建框架

```
Hierarchy:
  GUI Root                          ← 挂 CustomGuiRoot
    ├── TitleLabel                  ← 挂 CustomGuiLab
    ├── StartButton                 ← 挂 CustomGuiButton
    └── VolumeSlider                ← 挂 CustomGuiSlider
```

### 2. 配置控件

以 Button 为例：

1. 选中 `StartButton` 对象
2. 在 Inspector 里配置 `Guipos` → 设置锚点为 `CenterCenter`，尺寸 200×50
3. 在 Inspector 里配置 `Guicontent` → Text 写 "开始游戏"
4. 自行创建 `GUIStyle` 资源并拖入（或留空用默认）

### 3. 绑定逻辑

在另一个脚本中拿到控件引用，订阅事件：

```csharp
public class MainMenu : MonoBehaviour
{
    public CustomGuiButton startBtn;
    public CustomGuiSlider volumeSlider;

    void Start()
    {
        startBtn.ClickEvent += () =>
        {
            SceneManager.LoadScene("GameScene");
        };

        volumeSlider.ValueChange += (val) =>
        {
            AudioListener.volume = val;
        };
    }
}
```

---

## 事件一览

| 控件 | 事件 | 参数 | 触发时机 |
|------|------|------|----------|
| CustomGuiButton | `ClickEvent` | 无 | 按钮被点击 |
| CustomGuiinput | `textchange` | `string`（新文本） | 输入文字变化 |
| CustomGuiToggle | `changevalue` | `bool`（选中状态） | 勾选状态变化 |
| CustomGuiSlider | `ValueChange` | `float`（当前值） | 滑块值变化 |

---

## 注意事项

1. **Root 必须挂**：如果没有 `CustomGuiRoot`（或其父对象未激活），控件不会渲染
2. **编辑模式可见**：`[ExecuteAlways]` 让 UI 在编辑器里也显示，方便调试布局
3. **OnGUI 性能**：每帧 OnGUI 被调用多次（Layout + Repaint + 事件），不要在 Draw 方法里做重计算
4. **Toggle 的 issel**：当前代码中 `CustomGuiToggle` 没有写入 `issel`，需要在 `Drawstyleoff/on` 中赋值 `issel = GUI.Toggle(...)`
5. **MonoBehaviour 不要用构造函数**：像 `CustomGuiLab` 以前那样，应该用 `Awake()` 或自定义 `Init()` 方法
