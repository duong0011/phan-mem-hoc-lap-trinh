# Unity C++ Flowchart Learning MVP Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Build a Unity UI-based educational simulation app with a left feature sidebar and right detail area, including a working C++ flowchart simulation MVP plus structured panels for all required future feature groups.

**Architecture:** Use one Unity scene with a persistent two-column UI shell. The left sidebar selects feature panels; the right content area displays lesson lists, flowchart simulation, quizzes, progress, operating-system practice, application-tool practice, virtual labs, algorithm simulation, and interactive programming panels. The first working vertical slice is C++ input/process/output flowchart playback backed by ScriptableObject data.

**Tech Stack:** Unity 6000.3.10f1, C#, UGUI, TextMeshPro, ScriptableObject, PlayerPrefs or local JSON, Unity Test Framework.

---

## Scope

This plan implements the MVP foundation. It does not complete every advanced simulation in full. It creates:

- A full UI shell showing all required feature groups.
- Working C++ lesson + flowchart playback + variable/output + quiz + progress.
- Structured content panels for operating system practice, application tools, virtual labs, algorithm simulation, and interactive programming so each feature has a clear place in the software.
- A path to replace each structured panel with full simulation logic in later plans.

## File Structure

Create the following project structure under `Assets/_Project`:

```text
Assets/_Project/
  Scripts/
    Core/
      AppBootstrap.cs
      AppFeature.cs
      MainLayoutController.cs
    UI/
      BasePanel.cs
      FeatureSidebarView.cs
      FeatureButtonView.cs
      ContentAreaController.cs
      StaticFeaturePanel.cs
    Lessons/
      LessonData.cs
      LessonDatabase.cs
      LessonManager.cs
      LessonListPanel.cs
      LessonCardView.cs
      LessonDetailPanel.cs
    Flowchart/
      FlowchartData.cs
      FlowchartNodeData.cs
      FlowchartConnectionData.cs
      FlowchartNodeType.cs
      FlowchartView.cs
      FlowchartNodeView.cs
    Simulation/
      InputFieldData.cs
      RuntimeValueType.cs
      VariableState.cs
      SimulationStepData.cs
      VariableUpdateData.cs
      SimpleExpressionEvaluator.cs
      SimulationRuntime.cs
      SimulationController.cs
      InputPanelView.cs
      VariableTableView.cs
      OutputPanelView.cs
      SimulationPanel.cs
    Quiz/
      QuizData.cs
      QuizQuestionData.cs
      QuizQuestionType.cs
      QuizController.cs
      QuizPanel.cs
      QuizResultPanel.cs
    Progress/
      LessonProgress.cs
      ProgressService.cs
      ProgressPanel.cs
    Algorithms/
      AlgorithmSimulationPanel.cs
    OperatingSystem/
      OperatingSystemPracticePanel.cs
    ApplicationTools/
      ApplicationToolsPanel.cs
    VirtualLabs/
      VirtualLabPanel.cs
    InteractiveProgramming/
      InteractiveProgrammingPanel.cs
  ScriptableObjects/
    Databases/
    Lessons/
  Prefabs/
    UI/
    Flowchart/
  Scenes/
    Main.unity
```

Tests should be added under:

```text
Assets/_Project/Tests/EditMode/
  SimpleExpressionEvaluatorTests.cs
  SimulationRuntimeTests.cs
  ProgressServiceTests.cs
```

---

### Task 1: Create Core Types And Feature Navigation Model

**Files:**
- Create: `Assets/_Project/Scripts/Core/AppFeature.cs`
- Create: `Assets/_Project/Scripts/UI/BasePanel.cs`
- Create: `Assets/_Project/Scripts/Core/MainLayoutController.cs`
- Create: `Assets/_Project/Scripts/UI/ContentAreaController.cs`

- [ ] **Step 1: Create feature enum**

Create `Assets/_Project/Scripts/Core/AppFeature.cs`:

```csharp
namespace Project.Core
{
    public enum AppFeature
    {
        Overview,
        CppLearning,
        AlgorithmSimulation,
        OperatingSystemPractice,
        ApplicationTools,
        VirtualLabs,
        InteractiveProgramming,
        Quiz,
        Progress,
        Guide
    }
}
```

- [ ] **Step 2: Create base panel contract**

Create `Assets/_Project/Scripts/UI/BasePanel.cs`:

```csharp
using UnityEngine;

namespace Project.UI
{
    public abstract class BasePanel : MonoBehaviour
    {
        public virtual void Show()
        {
            gameObject.SetActive(true);
        }

        public virtual void Hide()
        {
            gameObject.SetActive(false);
        }
    }
}
```

- [ ] **Step 3: Create content area controller**

Create `Assets/_Project/Scripts/UI/ContentAreaController.cs`:

```csharp
using System;
using System.Collections.Generic;
using Project.Core;
using UnityEngine;

namespace Project.UI
{
    [Serializable]
    public class FeaturePanelBinding
    {
        public AppFeature feature;
        public BasePanel panel;
    }

    public class ContentAreaController : MonoBehaviour
    {
        [SerializeField] private FeaturePanelBinding[] bindings;

        private readonly Dictionary<AppFeature, BasePanel> panels = new Dictionary<AppFeature, BasePanel>();
        private BasePanel activePanel;

        private void Awake()
        {
            panels.Clear();
            foreach (FeaturePanelBinding binding in bindings)
            {
                if (binding.panel == null)
                {
                    continue;
                }

                panels[binding.feature] = binding.panel;
                binding.panel.Hide();
            }
        }

        public void ShowFeature(AppFeature feature)
        {
            if (activePanel != null)
            {
                activePanel.Hide();
            }

            if (!panels.TryGetValue(feature, out BasePanel nextPanel))
            {
                Debug.LogWarning($"No content panel registered for feature {feature}");
                return;
            }

            activePanel = nextPanel;
            activePanel.Show();
        }
    }
}
```

- [ ] **Step 4: Create main layout controller**

Create `Assets/_Project/Scripts/Core/MainLayoutController.cs`:

```csharp
using Project.UI;
using UnityEngine;

namespace Project.Core
{
    public class MainLayoutController : MonoBehaviour
    {
        [SerializeField] private ContentAreaController contentArea;
        [SerializeField] private AppFeature defaultFeature = AppFeature.Overview;

        private void Start()
        {
            SelectFeature(defaultFeature);
        }

        public void SelectFeature(AppFeature feature)
        {
            if (contentArea == null)
            {
                Debug.LogError("ContentAreaController is not assigned.");
                return;
            }

            contentArea.ShowFeature(feature);
        }
    }
}
```

- [ ] **Step 5: Compile in Unity**

Run Unity editor or execute a compile check through Unity Test Runner.
Expected: no C# compile errors.

- [ ] **Step 6: Commit**

```bash
git add Assets/_Project/Scripts/Core Assets/_Project/Scripts/UI
git commit -m "feat: add core UI navigation model"
```

---

### Task 2: Build Left Sidebar Feature UI

**Files:**
- Create: `Assets/_Project/Scripts/UI/FeatureButtonView.cs`
- Create: `Assets/_Project/Scripts/UI/FeatureSidebarView.cs`
- Modify scene: `Assets/_Project/Scenes/Main.unity`

- [ ] **Step 1: Create feature button component**

Create `Assets/_Project/Scripts/UI/FeatureButtonView.cs`:

```csharp
using System;
using Project.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Project.UI
{
    public class FeatureButtonView : MonoBehaviour
    {
        [SerializeField] private Button button;
        [SerializeField] private TMP_Text label;
        [SerializeField] private Image background;
        [SerializeField] private Color normalColor = new Color(0.12f, 0.16f, 0.22f);
        [SerializeField] private Color activeColor = new Color(0.18f, 0.42f, 0.66f);

        private AppFeature feature;
        private Action<AppFeature> clicked;

        public void Initialize(AppFeature featureValue, string displayText, Action<AppFeature> onClicked)
        {
            feature = featureValue;
            clicked = onClicked;
            label.text = displayText;
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(() => clicked?.Invoke(feature));
            SetActiveState(false);
        }

        public void SetActiveState(bool isActive)
        {
            if (background != null)
            {
                background.color = isActive ? activeColor : normalColor;
            }
        }
    }
}
```

- [ ] **Step 2: Create sidebar component**

Create `Assets/_Project/Scripts/UI/FeatureSidebarView.cs`:

```csharp
using System;
using System.Collections.Generic;
using Project.Core;
using UnityEngine;

namespace Project.UI
{
    [Serializable]
    public class FeatureMenuItem
    {
        public AppFeature feature;
        public string label;
    }

    public class FeatureSidebarView : MonoBehaviour
    {
        [SerializeField] private MainLayoutController layoutController;
        [SerializeField] private FeatureButtonView buttonPrefab;
        [SerializeField] private Transform buttonRoot;
        [SerializeField] private FeatureMenuItem[] menuItems;

        private readonly List<FeatureButtonView> buttons = new List<FeatureButtonView>();
        private AppFeature activeFeature;

        private void Start()
        {
            BuildMenu();
        }

        private void BuildMenu()
        {
            foreach (FeatureMenuItem item in menuItems)
            {
                FeatureButtonView button = Instantiate(buttonPrefab, buttonRoot);
                button.Initialize(item.feature, item.label, SelectFeature);
                buttons.Add(button);
            }
        }

        private void SelectFeature(AppFeature feature)
        {
            activeFeature = feature;
            layoutController.SelectFeature(feature);
            RefreshActiveState();
        }

        private void RefreshActiveState()
        {
            for (int i = 0; i < menuItems.Length && i < buttons.Count; i++)
            {
                buttons[i].SetActiveState(menuItems[i].feature == activeFeature);
            }
        }
    }
}
```

- [ ] **Step 3: Configure scene UI manually**

In `Assets/_Project/Scenes/Main.unity`, create:

```text
Canvas
  MainLayout
    SidebarPanel
      TitleText
      FeatureButtonRoot
    ContentPanel
      HeaderText
      PanelRoot
```

Set anchors:

- `SidebarPanel`: left stretch, width 320.
- `ContentPanel`: stretch remaining area.
- `FeatureButtonRoot`: vertical layout group.
- `PanelRoot`: stretch full content body.

Add `MainLayoutController`, `FeatureSidebarView`, and `ContentAreaController` to suitable GameObjects.

- [ ] **Step 4: Add menu items in inspector**

Configure `FeatureSidebarView.menuItems` with labels:

```text
Overview -> Tong quan
CppLearning -> Hoc lap trinh C++
AlgorithmSimulation -> Mo phong thuat toan
OperatingSystemPractice -> Thuc hanh he dieu hanh
ApplicationTools -> Cong cu tin hoc co ban
VirtualLabs -> Thi nghiem ao
InteractiveProgramming -> Lap trinh tuong tac
Quiz -> Bai kiem tra
Progress -> Tien do hoc tap
Guide -> Huong dan su dung
```

- [ ] **Step 5: Verify sidebar navigation**

Run scene.
Expected: clicking any left menu item calls `MainLayoutController.SelectFeature` without errors. Panels may be empty until Task 3.

- [ ] **Step 6: Commit**

```bash
git add Assets/_Project/Scripts/UI Assets/_Project/Scenes/Main.unity
git commit -m "feat: add two-panel feature sidebar UI"
```

---

### Task 3: Add Static Panels For Required Feature Groups

**Files:**
- Create: `Assets/_Project/Scripts/UI/StaticFeaturePanel.cs`
- Create: `Assets/_Project/Scripts/Algorithms/AlgorithmSimulationPanel.cs`
- Create: `Assets/_Project/Scripts/OperatingSystem/OperatingSystemPracticePanel.cs`
- Create: `Assets/_Project/Scripts/ApplicationTools/ApplicationToolsPanel.cs`
- Create: `Assets/_Project/Scripts/VirtualLabs/VirtualLabPanel.cs`
- Create: `Assets/_Project/Scripts/InteractiveProgramming/InteractiveProgrammingPanel.cs`
- Modify scene: `Assets/_Project/Scenes/Main.unity`

- [ ] **Step 1: Create reusable static panel**

Create `Assets/_Project/Scripts/UI/StaticFeaturePanel.cs`:

```csharp
using TMPro;
using UnityEngine;

namespace Project.UI
{
    public class StaticFeaturePanel : BasePanel
    {
        [SerializeField] private TMP_Text titleText;
        [SerializeField] private TMP_Text bodyText;
        [SerializeField] private string title;
        [TextArea(5, 15)]
        [SerializeField] private string body;

        private void Awake()
        {
            ApplyText();
        }

        private void OnValidate()
        {
            ApplyText();
        }

        private void ApplyText()
        {
            if (titleText != null)
            {
                titleText.text = title;
            }

            if (bodyText != null)
            {
                bodyText.text = body;
            }
        }
    }
}
```

- [ ] **Step 2: Create typed algorithm panel**

Create `Assets/_Project/Scripts/Algorithms/AlgorithmSimulationPanel.cs`:

```csharp
using Project.UI;

namespace Project.Algorithms
{
    public class AlgorithmSimulationPanel : StaticFeaturePanel
    {
    }
}
```

- [ ] **Step 3: Create operating system panel**

Create `Assets/_Project/Scripts/OperatingSystem/OperatingSystemPracticePanel.cs`:

```csharp
using Project.UI;

namespace Project.OperatingSystem
{
    public class OperatingSystemPracticePanel : StaticFeaturePanel
    {
    }
}
```

- [ ] **Step 4: Create application tools panel**

Create `Assets/_Project/Scripts/ApplicationTools/ApplicationToolsPanel.cs`:

```csharp
using Project.UI;

namespace Project.ApplicationTools
{
    public class ApplicationToolsPanel : StaticFeaturePanel
    {
    }
}
```

- [ ] **Step 5: Create virtual lab panel**

Create `Assets/_Project/Scripts/VirtualLabs/VirtualLabPanel.cs`:

```csharp
using Project.UI;

namespace Project.VirtualLabs
{
    public class VirtualLabPanel : StaticFeaturePanel
    {
    }
}
```

- [ ] **Step 6: Create interactive programming panel**

Create `Assets/_Project/Scripts/InteractiveProgramming/InteractiveProgrammingPanel.cs`:

```csharp
using Project.UI;

namespace Project.InteractiveProgramming
{
    public class InteractiveProgrammingPanel : StaticFeaturePanel
    {
    }
}
```

- [ ] **Step 7: Configure static panel content in scene**

Create one panel GameObject per feature under `PanelRoot`. Assign titles and bodies:

```text
Tong quan:
Phan mem mo phong tin hoc bang UI truc quan. Chon tinh nang ben trai de hoc, quan sat, thuc hanh va kiem tra.

Mo phong thuat toan:
Module nay se mo phong tim kiem, sap xep, dem, tong, max/min va so nguyen to bang mang truc quan, con tro va bang trang thai.

Thuc hanh he dieu hanh:
Module nay se mo phong desktop, file, folder, cua so va cac thao tac copy, paste, rename, delete, search trong moi truong an toan.

Cong cu tin hoc co ban:
Module nay se mo phong soan thao van ban, bang tinh va trinh chieu voi cac nhiem vu thao tac co cham ket qua.

Thi nghiem ao:
Module nay se mo phong mang may tinh, goi tin, topo ket noi va cac tham so de hoc sinh quan sat ket qua khac nhau.

Lap trinh tuong tac:
Module nay se hien code gia C++, flowchart lien ket, input/output va test case de hoc sinh chay thu bang engine mo phong noi bo.

Huong dan su dung:
Chon tinh nang ben trai, doc noi dung ben phai, bam Run/Step de quan sat mo phong, lam quiz de kiem tra kien thuc.
```

- [ ] **Step 8: Register all panels**

In `ContentAreaController.bindings`, map each `AppFeature` to the corresponding panel.

- [ ] **Step 9: Verify full feature list**

Run scene.
Expected: every left sidebar item shows a right-side panel with correct text.

- [ ] **Step 10: Commit**

```bash
git add Assets/_Project/Scripts Assets/_Project/Scenes/Main.unity
git commit -m "feat: add structured panels for all feature groups"
```

---

### Task 4: Define Lesson, Flowchart, Simulation, And Quiz Data Types

**Files:**
- Create files listed in `Lessons`, `Flowchart`, `Simulation`, and `Quiz` folders.

- [ ] **Step 1: Create runtime value type**

Create `Assets/_Project/Scripts/Simulation/RuntimeValueType.cs`:

```csharp
namespace Project.Simulation
{
    public enum RuntimeValueType
    {
        Integer,
        Float,
        Text
    }
}
```

- [ ] **Step 2: Create input field data**

Create `Assets/_Project/Scripts/Simulation/InputFieldData.cs`:

```csharp
using System;

namespace Project.Simulation
{
    [Serializable]
    public class InputFieldData
    {
        public string variableName;
        public string displayName;
        public RuntimeValueType valueType;
        public string defaultValue;
    }
}
```

- [ ] **Step 3: Create flowchart node type**

Create `Assets/_Project/Scripts/Flowchart/FlowchartNodeType.cs`:

```csharp
namespace Project.Flowchart
{
    public enum FlowchartNodeType
    {
        Start,
        Input,
        Process,
        Output,
        End,
        Decision,
        LoopStart,
        LoopEnd
    }
}
```

- [ ] **Step 4: Create flowchart data classes**

Create `Assets/_Project/Scripts/Flowchart/FlowchartNodeData.cs`:

```csharp
using System;
using UnityEngine;

namespace Project.Flowchart
{
    [Serializable]
    public class FlowchartNodeData
    {
        public string id;
        public FlowchartNodeType type;
        public string title;
        public string content;
        public Vector2 position;
    }
}
```

Create `Assets/_Project/Scripts/Flowchart/FlowchartConnectionData.cs`:

```csharp
using System;

namespace Project.Flowchart
{
    [Serializable]
    public class FlowchartConnectionData
    {
        public string fromNodeId;
        public string toNodeId;
    }
}
```

Create `Assets/_Project/Scripts/Flowchart/FlowchartData.cs`:

```csharp
using System;
using Project.Simulation;

namespace Project.Flowchart
{
    [Serializable]
    public class FlowchartData
    {
        public string startNodeId;
        public FlowchartNodeData[] nodes;
        public FlowchartConnectionData[] connections;
        public SimulationStepData[] steps;
    }
}
```

- [ ] **Step 5: Create simulation step data**

Create `Assets/_Project/Scripts/Simulation/VariableUpdateData.cs`:

```csharp
using System;

namespace Project.Simulation
{
    [Serializable]
    public class VariableUpdateData
    {
        public string variableName;
        public string valueExpression;
        public RuntimeValueType valueType;
    }
}
```

Create `Assets/_Project/Scripts/Simulation/SimulationStepData.cs`:

```csharp
using System;

namespace Project.Simulation
{
    [Serializable]
    public class SimulationStepData
    {
        public string activeNodeId;
        public VariableUpdateData[] variableUpdates;
        public string outputAppend;
        public string explanation;
    }
}
```

- [ ] **Step 6: Create quiz data**

Create `Assets/_Project/Scripts/Quiz/QuizQuestionType.cs`:

```csharp
namespace Project.Quiz
{
    public enum QuizQuestionType
    {
        MultipleChoice,
        PredictOutput,
        FillMissingBlock
    }
}
```

Create `Assets/_Project/Scripts/Quiz/QuizQuestionData.cs`:

```csharp
using System;

namespace Project.Quiz
{
    [Serializable]
    public class QuizQuestionData
    {
        public QuizQuestionType type;
        public string questionText;
        public string[] options;
        public int correctOptionIndex;
        public string correctTextAnswer;
        public string explanation;
    }
}
```

Create `Assets/_Project/Scripts/Quiz/QuizData.cs`:

```csharp
using System;

namespace Project.Quiz
{
    [Serializable]
    public class QuizData
    {
        public QuizQuestionData[] questions;
    }
}
```

- [ ] **Step 7: Create lesson data assets**

Create `Assets/_Project/Scripts/Lessons/LessonData.cs`:

```csharp
using Project.Flowchart;
using Project.Quiz;
using Project.Simulation;
using UnityEngine;

namespace Project.Lessons
{
    [CreateAssetMenu(menuName = "Project/Lesson Data")]
    public class LessonData : ScriptableObject
    {
        public string id;
        public string title;
        [TextArea(2, 5)] public string description;
        public string[] objectives;
        [TextArea(5, 15)] public string theoryText;
        public InputFieldData[] inputFields;
        public FlowchartData flowchart;
        public QuizData quiz;
    }
}
```

Create `Assets/_Project/Scripts/Lessons/LessonDatabase.cs`:

```csharp
using UnityEngine;

namespace Project.Lessons
{
    [CreateAssetMenu(menuName = "Project/Lesson Database")]
    public class LessonDatabase : ScriptableObject
    {
        public LessonData[] lessons;
    }
}
```

- [ ] **Step 8: Compile**

Expected: Unity compiles without errors.

- [ ] **Step 9: Commit**

```bash
git add Assets/_Project/Scripts/Lessons Assets/_Project/Scripts/Flowchart Assets/_Project/Scripts/Simulation Assets/_Project/Scripts/Quiz
git commit -m "feat: define lesson and simulation data model"
```

---

### Task 5: Implement Expression Evaluator With Tests

**Files:**
- Create: `Assets/_Project/Scripts/Simulation/SimpleExpressionEvaluator.cs`
- Create: `Assets/_Project/Tests/EditMode/SimpleExpressionEvaluatorTests.cs`

- [ ] **Step 1: Write tests**

Create `Assets/_Project/Tests/EditMode/SimpleExpressionEvaluatorTests.cs`:

```csharp
using System.Collections.Generic;
using NUnit.Framework;
using Project.Simulation;

namespace Project.Tests.EditMode
{
    public class SimpleExpressionEvaluatorTests
    {
        [Test]
        public void Evaluate_ReturnsInputValue()
        {
            var inputs = new Dictionary<string, string> { { "a", "3" } };
            var variables = new Dictionary<string, string>();
            Assert.AreEqual("3", SimpleExpressionEvaluator.Evaluate("input:a", inputs, variables));
        }

        [Test]
        public void Evaluate_AddsTwoVariables()
        {
            var inputs = new Dictionary<string, string>();
            var variables = new Dictionary<string, string> { { "a", "3" }, { "b", "5" } };
            Assert.AreEqual("8", SimpleExpressionEvaluator.Evaluate("a + b", inputs, variables));
        }

        [Test]
        public void Evaluate_MultipliesVariableByNumber()
        {
            var inputs = new Dictionary<string, string>();
            var variables = new Dictionary<string, string> { { "meter", "2" } };
            Assert.AreEqual("200", SimpleExpressionEvaluator.Evaluate("meter * 100", inputs, variables));
        }
    }
}
```

- [ ] **Step 2: Run tests and verify failure**

Run Unity EditMode tests.
Expected: tests fail because `SimpleExpressionEvaluator` does not exist.

- [ ] **Step 3: Implement evaluator**

Create `Assets/_Project/Scripts/Simulation/SimpleExpressionEvaluator.cs`:

```csharp
using System;
using System.Collections.Generic;
using System.Globalization;

namespace Project.Simulation
{
    public static class SimpleExpressionEvaluator
    {
        public static string Evaluate(string expression, IReadOnlyDictionary<string, string> inputs, IReadOnlyDictionary<string, string> variables)
        {
            if (string.IsNullOrWhiteSpace(expression))
            {
                return string.Empty;
            }

            string trimmed = expression.Trim();
            if (trimmed.StartsWith("input:", StringComparison.Ordinal))
            {
                string inputName = trimmed.Substring("input:".Length).Trim();
                return inputs.TryGetValue(inputName, out string inputValue) ? inputValue : string.Empty;
            }

            string[] operators = { " + ", " - ", " * ", " / " };
            foreach (string op in operators)
            {
                int index = trimmed.IndexOf(op, StringComparison.Ordinal);
                if (index > 0)
                {
                    string leftToken = trimmed.Substring(0, index).Trim();
                    string rightToken = trimmed.Substring(index + op.Length).Trim();
                    decimal left = ResolveNumber(leftToken, inputs, variables);
                    decimal right = ResolveNumber(rightToken, inputs, variables);
                    decimal result = Apply(left, right, op.Trim()[0]);
                    return FormatDecimal(result);
                }
            }

            if (variables.TryGetValue(trimmed, out string variableValue))
            {
                return variableValue;
            }

            if (inputs.TryGetValue(trimmed, out string inputValueDirect))
            {
                return inputValueDirect;
            }

            return trimmed;
        }

        public static string ResolveTemplate(string template, IReadOnlyDictionary<string, string> variables)
        {
            string result = template ?? string.Empty;
            foreach (KeyValuePair<string, string> variable in variables)
            {
                result = result.Replace("{" + variable.Key + "}", variable.Value);
            }

            return result;
        }

        private static decimal ResolveNumber(string token, IReadOnlyDictionary<string, string> inputs, IReadOnlyDictionary<string, string> variables)
        {
            string value = Evaluate(token, inputs, variables);
            return decimal.Parse(value, CultureInfo.InvariantCulture);
        }

        private static decimal Apply(decimal left, decimal right, char op)
        {
            switch (op)
            {
                case '+': return left + right;
                case '-': return left - right;
                case '*': return left * right;
                case '/': return right == 0 ? 0 : left / right;
                default: return left;
            }
        }

        private static string FormatDecimal(decimal value)
        {
            return value % 1 == 0
                ? decimal.ToInt64(value).ToString(CultureInfo.InvariantCulture)
                : value.ToString(CultureInfo.InvariantCulture);
        }
    }
}
```

- [ ] **Step 4: Run tests and verify pass**

Run Unity EditMode tests.
Expected: all `SimpleExpressionEvaluatorTests` pass.

- [ ] **Step 5: Commit**

```bash
git add Assets/_Project/Scripts/Simulation/SimpleExpressionEvaluator.cs Assets/_Project/Tests/EditMode/SimpleExpressionEvaluatorTests.cs
git commit -m "feat: add simple expression evaluator"
```

---

### Task 6: Implement Simulation Runtime With Tests

**Files:**
- Create: `Assets/_Project/Scripts/Simulation/VariableState.cs`
- Create: `Assets/_Project/Scripts/Simulation/SimulationRuntime.cs`
- Create: `Assets/_Project/Tests/EditMode/SimulationRuntimeTests.cs`

- [ ] **Step 1: Create runtime variable class**

Create `Assets/_Project/Scripts/Simulation/VariableState.cs`:

```csharp
namespace Project.Simulation
{
    public class VariableState
    {
        public string Name { get; }
        public RuntimeValueType ValueType { get; }
        public string Value { get; private set; }

        public VariableState(string name, RuntimeValueType valueType, string value)
        {
            Name = name;
            ValueType = valueType;
            Value = value;
        }

        public void SetValue(string value)
        {
            Value = value;
        }
    }
}
```

- [ ] **Step 2: Write runtime tests**

Create `Assets/_Project/Tests/EditMode/SimulationRuntimeTests.cs`:

```csharp
using System.Collections.Generic;
using NUnit.Framework;
using Project.Simulation;

namespace Project.Tests.EditMode
{
    public class SimulationRuntimeTests
    {
        [Test]
        public void Step_AppliesVariableUpdatesAndOutput()
        {
            var runtime = new SimulationRuntime();
            runtime.Reset(new Dictionary<string, string> { { "a", "3" }, { "b", "5" } });

            var step = new SimulationStepData
            {
                activeNodeId = "process_sum",
                variableUpdates = new[]
                {
                    new VariableUpdateData { variableName = "sum", valueExpression = "a + b", valueType = RuntimeValueType.Integer }
                },
                outputAppend = "Tong = {sum}",
                explanation = "Cong a va b."
            };

            runtime.ApplyStep(step);

            Assert.AreEqual("8", runtime.GetVariableValue("sum"));
            Assert.AreEqual("Tong = 8", runtime.Output);
        }
    }
}
```

- [ ] **Step 3: Run test and verify failure**

Run Unity EditMode tests.
Expected: test fails because `SimulationRuntime` does not exist.

- [ ] **Step 4: Implement runtime**

Create `Assets/_Project/Scripts/Simulation/SimulationRuntime.cs`:

```csharp
using System.Collections.Generic;
using System.Linq;

namespace Project.Simulation
{
    public class SimulationRuntime
    {
        private readonly Dictionary<string, string> inputs = new Dictionary<string, string>();
        private readonly Dictionary<string, VariableState> variables = new Dictionary<string, VariableState>();

        public string Output { get; private set; } = string.Empty;
        public IReadOnlyCollection<VariableState> Variables => variables.Values.ToArray();

        public void Reset(Dictionary<string, string> inputValues)
        {
            inputs.Clear();
            variables.Clear();
            Output = string.Empty;

            foreach (KeyValuePair<string, string> input in inputValues)
            {
                inputs[input.Key] = input.Value;
                variables[input.Key] = new VariableState(input.Key, RuntimeValueType.Integer, input.Value);
            }
        }

        public void ApplyStep(SimulationStepData step)
        {
            if (step.variableUpdates != null)
            {
                foreach (VariableUpdateData update in step.variableUpdates)
                {
                    string value = SimpleExpressionEvaluator.Evaluate(update.valueExpression, inputs, ToValueDictionary());
                    if (variables.TryGetValue(update.variableName, out VariableState existing))
                    {
                        existing.SetValue(value);
                    }
                    else
                    {
                        variables[update.variableName] = new VariableState(update.variableName, update.valueType, value);
                    }
                }
            }

            if (!string.IsNullOrWhiteSpace(step.outputAppend))
            {
                Output += SimpleExpressionEvaluator.ResolveTemplate(step.outputAppend, ToValueDictionary());
            }
        }

        public string GetVariableValue(string variableName)
        {
            return variables.TryGetValue(variableName, out VariableState variable) ? variable.Value : string.Empty;
        }

        private Dictionary<string, string> ToValueDictionary()
        {
            return variables.ToDictionary(pair => pair.Key, pair => pair.Value.Value);
        }
    }
}
```

- [ ] **Step 5: Run tests and verify pass**

Run Unity EditMode tests.
Expected: `SimulationRuntimeTests` and `SimpleExpressionEvaluatorTests` pass.

- [ ] **Step 6: Commit**

```bash
git add Assets/_Project/Scripts/Simulation Assets/_Project/Tests/EditMode/SimulationRuntimeTests.cs
git commit -m "feat: add simulation runtime"
```

---

### Task 7: Build Flowchart And Simulation UI Panels

**Files:**
- Create: `Assets/_Project/Scripts/Flowchart/FlowchartNodeView.cs`
- Create: `Assets/_Project/Scripts/Flowchart/FlowchartView.cs`
- Create: `Assets/_Project/Scripts/Simulation/InputPanelView.cs`
- Create: `Assets/_Project/Scripts/Simulation/VariableTableView.cs`
- Create: `Assets/_Project/Scripts/Simulation/OutputPanelView.cs`
- Create: `Assets/_Project/Scripts/Simulation/SimulationController.cs`
- Create: `Assets/_Project/Scripts/Simulation/SimulationPanel.cs`

- [ ] **Step 1: Create flowchart node view**

Create `Assets/_Project/Scripts/Flowchart/FlowchartNodeView.cs`:

```csharp
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Project.Flowchart
{
    public class FlowchartNodeView : MonoBehaviour
    {
        [SerializeField] private TMP_Text titleText;
        [SerializeField] private TMP_Text contentText;
        [SerializeField] private Image background;
        [SerializeField] private Color normalColor = Color.white;
        [SerializeField] private Color activeColor = new Color(1f, 0.82f, 0.25f);
        [SerializeField] private Color completedColor = new Color(0.65f, 0.9f, 0.65f);

        public string NodeId { get; private set; }

        public void Bind(FlowchartNodeData data)
        {
            NodeId = data.id;
            titleText.text = data.title;
            contentText.text = data.content;
            ((RectTransform)transform).anchoredPosition = data.position;
            SetNormal();
        }

        public void SetNormal() => background.color = normalColor;
        public void SetActive() => background.color = activeColor;
        public void SetCompleted() => background.color = completedColor;
    }
}
```

- [ ] **Step 2: Create flowchart view**

Create `Assets/_Project/Scripts/Flowchart/FlowchartView.cs`:

```csharp
using System.Collections.Generic;
using UnityEngine;

namespace Project.Flowchart
{
    public class FlowchartView : MonoBehaviour
    {
        [SerializeField] private FlowchartNodeView nodePrefab;
        [SerializeField] private RectTransform nodeRoot;

        private readonly Dictionary<string, FlowchartNodeView> nodes = new Dictionary<string, FlowchartNodeView>();
        private readonly HashSet<string> completedNodes = new HashSet<string>();

        public void Build(FlowchartData data)
        {
            Clear();
            foreach (FlowchartNodeData nodeData in data.nodes)
            {
                FlowchartNodeView node = Instantiate(nodePrefab, nodeRoot);
                node.Bind(nodeData);
                nodes[nodeData.id] = node;
            }
        }

        public void Highlight(string nodeId)
        {
            foreach (FlowchartNodeView node in nodes.Values)
            {
                node.SetNormal();
            }

            foreach (string completedNodeId in completedNodes)
            {
                if (nodes.TryGetValue(completedNodeId, out FlowchartNodeView completedNode))
                {
                    completedNode.SetCompleted();
                }
            }

            if (nodes.TryGetValue(nodeId, out FlowchartNodeView activeNode))
            {
                activeNode.SetActive();
                completedNodes.Add(nodeId);
            }
        }

        public void ClearHighlight()
        {
            completedNodes.Clear();
            foreach (FlowchartNodeView node in nodes.Values)
            {
                node.SetNormal();
            }
        }

        private void Clear()
        {
            foreach (Transform child in nodeRoot)
            {
                Destroy(child.gameObject);
            }

            nodes.Clear();
            completedNodes.Clear();
        }
    }
}
```

- [ ] **Step 3: Create input panel**

Create `Assets/_Project/Scripts/Simulation/InputPanelView.cs`:

```csharp
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace Project.Simulation
{
    public class InputPanelView : MonoBehaviour
    {
        [SerializeField] private TMP_InputField inputPrefab;
        [SerializeField] private Transform inputRoot;

        private readonly Dictionary<string, TMP_InputField> fields = new Dictionary<string, TMP_InputField>();

        public void Build(InputFieldData[] inputFields)
        {
            foreach (Transform child in inputRoot)
            {
                Destroy(child.gameObject);
            }

            fields.Clear();
            foreach (InputFieldData input in inputFields)
            {
                TMP_InputField field = Instantiate(inputPrefab, inputRoot);
                field.text = input.defaultValue;
                field.placeholder.GetComponent<TMP_Text>().text = input.displayName;
                fields[input.variableName] = field;
            }
        }

        public Dictionary<string, string> ReadValues()
        {
            var values = new Dictionary<string, string>();
            foreach (KeyValuePair<string, TMP_InputField> field in fields)
            {
                values[field.Key] = string.IsNullOrWhiteSpace(field.Value.text) ? "0" : field.Value.text;
            }

            return values;
        }
    }
}
```

- [ ] **Step 4: Create variable and output panels**

Create `Assets/_Project/Scripts/Simulation/VariableTableView.cs`:

```csharp
using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;

namespace Project.Simulation
{
    public class VariableTableView : MonoBehaviour
    {
        [SerializeField] private TMP_Text tableText;

        public void Render(IEnumerable<VariableState> variables)
        {
            var builder = new StringBuilder();
            builder.AppendLine("Bien | Gia tri");
            foreach (VariableState variable in variables)
            {
                builder.AppendLine($"{variable.Name} | {variable.Value}");
            }

            tableText.text = builder.ToString();
        }

        public void Clear()
        {
            tableText.text = "Bien | Gia tri";
        }
    }
}
```

Create `Assets/_Project/Scripts/Simulation/OutputPanelView.cs`:

```csharp
using TMPro;
using UnityEngine;

namespace Project.Simulation
{
    public class OutputPanelView : MonoBehaviour
    {
        [SerializeField] private TMP_Text outputText;

        public void Render(string output)
        {
            outputText.text = output;
        }

        public void Clear()
        {
            outputText.text = string.Empty;
        }
    }
}
```

- [ ] **Step 5: Create simulation controller**

Create `Assets/_Project/Scripts/Simulation/SimulationController.cs`:

```csharp
using System.Collections;
using Project.Flowchart;
using TMPro;
using UnityEngine;

namespace Project.Simulation
{
    public class SimulationController : MonoBehaviour
    {
        [SerializeField] private FlowchartView flowchartView;
        [SerializeField] private InputPanelView inputPanel;
        [SerializeField] private VariableTableView variableTable;
        [SerializeField] private OutputPanelView outputPanel;
        [SerializeField] private TMP_Text explanationText;
        [SerializeField] private float stepDelay = 1f;

        private readonly SimulationRuntime runtime = new SimulationRuntime();
        private FlowchartData flowchartData;
        private int currentStepIndex;
        private Coroutine runRoutine;

        public void Load(FlowchartData data, InputFieldData[] inputFields)
        {
            flowchartData = data;
            currentStepIndex = 0;
            flowchartView.Build(data);
            inputPanel.Build(inputFields);
            ResetSimulation();
        }

        public void StepSimulation()
        {
            if (flowchartData == null || currentStepIndex >= flowchartData.steps.Length)
            {
                return;
            }

            SimulationStepData step = flowchartData.steps[currentStepIndex];
            flowchartView.Highlight(step.activeNodeId);
            runtime.ApplyStep(step);
            variableTable.Render(runtime.Variables);
            outputPanel.Render(runtime.Output);
            explanationText.text = step.explanation;
            currentStepIndex++;
        }

        public void RunSimulation()
        {
            if (runRoutine != null)
            {
                StopCoroutine(runRoutine);
            }

            runRoutine = StartCoroutine(RunRoutine());
        }

        public void PauseSimulation()
        {
            if (runRoutine != null)
            {
                StopCoroutine(runRoutine);
                runRoutine = null;
            }
        }

        public void ResetSimulation()
        {
            PauseSimulation();
            currentStepIndex = 0;
            runtime.Reset(inputPanel.ReadValues());
            flowchartView.ClearHighlight();
            variableTable.Clear();
            outputPanel.Clear();
            explanationText.text = string.Empty;
        }

        private IEnumerator RunRoutine()
        {
            while (flowchartData != null && currentStepIndex < flowchartData.steps.Length)
            {
                StepSimulation();
                yield return new WaitForSeconds(stepDelay);
            }
        }
    }
}
```

- [ ] **Step 6: Create simulation panel wrapper**

Create `Assets/_Project/Scripts/Simulation/SimulationPanel.cs`:

```csharp
using Project.Lessons;
using Project.UI;
using UnityEngine;

namespace Project.Simulation
{
    public class SimulationPanel : BasePanel
    {
        [SerializeField] private SimulationController controller;

        public void LoadLesson(LessonData lesson)
        {
            controller.Load(lesson.flowchart, lesson.inputFields);
        }
    }
}
```

- [ ] **Step 7: Wire UI buttons manually**

In scene, connect button `OnClick` events:

```text
RunButton -> SimulationController.RunSimulation
PauseButton -> SimulationController.PauseSimulation
StepButton -> SimulationController.StepSimulation
ResetButton -> SimulationController.ResetSimulation
```

- [ ] **Step 8: Verify simulation UI**

Create temporary serialized lesson data in inspector or wait for Task 8 assets.
Expected: flowchart nodes render, buttons call methods without null reference errors.

- [ ] **Step 9: Commit**

```bash
git add Assets/_Project/Scripts/Flowchart Assets/_Project/Scripts/Simulation Assets/_Project/Scenes/Main.unity
git commit -m "feat: add flowchart simulation UI"
```

---

### Task 8: Build Lesson List And Detail Flow

**Files:**
- Create: `Assets/_Project/Scripts/Lessons/LessonManager.cs`
- Create: `Assets/_Project/Scripts/Lessons/LessonCardView.cs`
- Create: `Assets/_Project/Scripts/Lessons/LessonListPanel.cs`
- Create: `Assets/_Project/Scripts/Lessons/LessonDetailPanel.cs`

- [ ] **Step 1: Create lesson manager**

Create `Assets/_Project/Scripts/Lessons/LessonManager.cs`:

```csharp
using System;
using Project.Simulation;
using UnityEngine;

namespace Project.Lessons
{
    public class LessonManager : MonoBehaviour
    {
        [SerializeField] private LessonDatabase database;
        [SerializeField] private LessonDetailPanel detailPanel;
        [SerializeField] private SimulationPanel simulationPanel;

        public LessonDatabase Database => database;
        public LessonData CurrentLesson { get; private set; }
        public event Action<LessonData> LessonSelected;

        public void SelectLesson(LessonData lesson)
        {
            CurrentLesson = lesson;
            LessonSelected?.Invoke(lesson);
            detailPanel.Load(lesson);
            detailPanel.Show();
        }

        public void StartSimulation()
        {
            if (CurrentLesson == null)
            {
                return;
            }

            simulationPanel.LoadLesson(CurrentLesson);
            simulationPanel.Show();
        }
    }
}
```

- [ ] **Step 2: Create lesson card view**

Create `Assets/_Project/Scripts/Lessons/LessonCardView.cs`:

```csharp
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Project.Lessons
{
    public class LessonCardView : MonoBehaviour
    {
        [SerializeField] private TMP_Text titleText;
        [SerializeField] private TMP_Text descriptionText;
        [SerializeField] private Button openButton;

        private LessonData lesson;
        private Action<LessonData> clicked;

        public void Bind(LessonData lessonData, Action<LessonData> onClicked)
        {
            lesson = lessonData;
            clicked = onClicked;
            titleText.text = lesson.title;
            descriptionText.text = lesson.description;
            openButton.onClick.RemoveAllListeners();
            openButton.onClick.AddListener(() => clicked?.Invoke(lesson));
        }
    }
}
```

- [ ] **Step 3: Create lesson list panel**

Create `Assets/_Project/Scripts/Lessons/LessonListPanel.cs`:

```csharp
using Project.UI;
using UnityEngine;

namespace Project.Lessons
{
    public class LessonListPanel : BasePanel
    {
        [SerializeField] private LessonManager lessonManager;
        [SerializeField] private LessonCardView cardPrefab;
        [SerializeField] private Transform cardRoot;

        private void Start()
        {
            BuildList();
        }

        private void BuildList()
        {
            foreach (Transform child in cardRoot)
            {
                Destroy(child.gameObject);
            }

            foreach (LessonData lesson in lessonManager.Database.lessons)
            {
                LessonCardView card = Instantiate(cardPrefab, cardRoot);
                card.Bind(lesson, lessonManager.SelectLesson);
            }
        }
    }
}
```

- [ ] **Step 4: Create lesson detail panel**

Create `Assets/_Project/Scripts/Lessons/LessonDetailPanel.cs`:

```csharp
using System.Text;
using Project.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Project.Lessons
{
    public class LessonDetailPanel : BasePanel
    {
        [SerializeField] private LessonManager lessonManager;
        [SerializeField] private TMP_Text titleText;
        [SerializeField] private TMP_Text objectivesText;
        [SerializeField] private TMP_Text theoryText;
        [SerializeField] private Button startSimulationButton;

        private void Awake()
        {
            startSimulationButton.onClick.RemoveAllListeners();
            startSimulationButton.onClick.AddListener(lessonManager.StartSimulation);
        }

        public void Load(LessonData lesson)
        {
            titleText.text = lesson.title;
            theoryText.text = lesson.theoryText;

            var builder = new StringBuilder();
            foreach (string objective in lesson.objectives)
            {
                builder.AppendLine("- " + objective);
            }

            objectivesText.text = builder.ToString();
        }
    }
}
```

- [ ] **Step 5: Wire scene panels**

Connect `LessonManager`, `LessonListPanel`, `LessonDetailPanel`, and `SimulationPanel` in inspector.

- [ ] **Step 6: Verify lesson selection**

Run scene.
Expected: selecting a lesson card fills detail panel; clicking start simulation loads the lesson simulation panel.

- [ ] **Step 7: Commit**

```bash
git add Assets/_Project/Scripts/Lessons Assets/_Project/Scenes/Main.unity
git commit -m "feat: add lesson list and detail flow"
```

---

### Task 9: Create Sample Lessons In ScriptableObject Assets

**Files:**
- Create assets manually under `Assets/_Project/ScriptableObjects/Lessons/`
- Create asset manually: `Assets/_Project/ScriptableObjects/Databases/LessonDatabase.asset`

- [ ] **Step 1: Create lesson asset SumTwoNumbers**

In Unity, create `LessonData` asset named `Lesson_SumTwoNumbers` with values:

```text
id: sum_two_numbers
title: Tinh tong hai so
description: Hoc cach nhap hai so, cong hai bien va xuat ket qua.
objectives:
  - Hieu bien int trong C++.
  - Hieu phep cong hai bien.
  - Quan sat output thay doi theo input.
theoryText: Chuong trinh nhap a va b, sau do tinh sum = a + b va in ket qua Tong = sum.
inputFields:
  a, So thu nhat, Integer, 3
  b, So thu hai, Integer, 5
flowchart nodes:
  start, Start, Bat dau, (0, 220)
  input, Input, Nhap a, b, (0, 110)
  process, Process, sum = a + b, (0, 0)
  output, Output, In Tong, (0, -110)
  end, End, Ket thuc, (0, -220)
steps:
  active start, no update, explanation Bat dau chuong trinh.
  active input, updates a=input:a and b=input:b, explanation Doc gia tri a va b.
  active process, update sum=a + b, explanation Cong a va b de tao sum.
  active output, outputAppend Tong = {sum}, explanation In ket qua ra man hinh.
  active end, no update, explanation Ket thuc chuong trinh.
quiz:
  Q1 MultipleChoice: Bien nao luu tong hai so? options a,b,sum; correct sum.
  Q2 PredictOutput: Neu a=3 b=5 output la gi? correct Tong = 8.
```

- [ ] **Step 2: Create lesson asset RectangleArea**

Create `Lesson_RectangleArea` with values:

```text
id: rectangle_area
title: Tinh dien tich hinh chu nhat
description: Hoc phep nhan va cong thuc area = width * height.
inputFields:
  width, Chieu rong, Integer, 4
  height, Chieu cao, Integer, 6
steps:
  start -> input -> process area = width * height -> output Dien tich = {area} -> end
quiz:
  Q1: Cong thuc dien tich hinh chu nhat la gi? correct width * height.
  Q2: width=4 height=6 output la gi? correct Dien tich = 24.
```

- [ ] **Step 3: Create lesson asset MeterToCentimeter**

Create `Lesson_MeterToCentimeter` with values:

```text
id: meter_to_centimeter
title: Doi met sang centimet
description: Hoc phep nhan voi hang so 100.
inputFields:
  meter, So met, Integer, 2
steps:
  start -> input -> process centimeter = meter * 100 -> output {centimeter} cm -> end
quiz:
  Q1: 1 met bang bao nhieu centimet? correct 100.
  Q2: meter=2 output la gi? correct 200 cm.
```

- [ ] **Step 4: Create LessonDatabase asset**

Create `LessonDatabase.asset` and assign the three lesson assets in order:

```text
Lesson_SumTwoNumbers
Lesson_RectangleArea
Lesson_MeterToCentimeter
```

- [ ] **Step 5: Assign database**

Assign `LessonDatabase.asset` to `LessonManager.database` in scene.

- [ ] **Step 6: Verify data-driven lesson flow**

Run scene.
Expected: three lesson cards appear; each opens detail and simulation.

- [ ] **Step 7: Commit**

```bash
git add Assets/_Project/ScriptableObjects Assets/_Project/Scenes/Main.unity
git commit -m "feat: add sample lesson content"
```

---

### Task 10: Implement Quiz And Result Flow

**Files:**
- Create: `Assets/_Project/Scripts/Quiz/QuizController.cs`
- Create: `Assets/_Project/Scripts/Quiz/QuizPanel.cs`
- Create: `Assets/_Project/Scripts/Quiz/QuizResultPanel.cs`

- [ ] **Step 1: Create quiz controller**

Create `Assets/_Project/Scripts/Quiz/QuizController.cs`:

```csharp
using Project.Lessons;
using TMPro;
using UnityEngine;

namespace Project.Quiz
{
    public class QuizController : MonoBehaviour
    {
        [SerializeField] private TMP_Text questionText;
        [SerializeField] private TMP_Text feedbackText;

        private LessonData lesson;
        private int questionIndex;
        private int score;

        public int Score => score;
        public int TotalQuestions => lesson != null && lesson.quiz.questions != null ? lesson.quiz.questions.Length : 0;

        public void Load(LessonData lessonData)
        {
            lesson = lessonData;
            questionIndex = 0;
            score = 0;
            ShowCurrentQuestion();
        }

        public void SubmitOption(int optionIndex)
        {
            QuizQuestionData question = lesson.quiz.questions[questionIndex];
            bool correct = question.correctOptionIndex == optionIndex;
            if (correct)
            {
                score++;
            }

            feedbackText.text = correct ? "Dung. " + question.explanation : "Sai. " + question.explanation;
        }

        public void NextQuestion()
        {
            questionIndex++;
            ShowCurrentQuestion();
        }

        private void ShowCurrentQuestion()
        {
            if (lesson == null || questionIndex >= lesson.quiz.questions.Length)
            {
                questionText.text = "Da hoan thanh bai kiem tra.";
                return;
            }

            QuizQuestionData question = lesson.quiz.questions[questionIndex];
            questionText.text = question.questionText;
            feedbackText.text = string.Empty;
        }
    }
}
```

- [ ] **Step 2: Create quiz panel wrapper**

Create `Assets/_Project/Scripts/Quiz/QuizPanel.cs`:

```csharp
using Project.Lessons;
using Project.UI;
using UnityEngine;

namespace Project.Quiz
{
    public class QuizPanel : BasePanel
    {
        [SerializeField] private QuizController controller;

        public void LoadLesson(LessonData lesson)
        {
            controller.Load(lesson);
        }
    }
}
```

- [ ] **Step 3: Create quiz result panel**

Create `Assets/_Project/Scripts/Quiz/QuizResultPanel.cs`:

```csharp
using Project.UI;
using TMPro;
using UnityEngine;

namespace Project.Quiz
{
    public class QuizResultPanel : BasePanel
    {
        [SerializeField] private TMP_Text resultText;

        public void Render(int score, int total)
        {
            resultText.text = $"Diem: {score}/{total}";
        }
    }
}
```

- [ ] **Step 4: Wire quiz UI**

Create buttons `OptionA`, `OptionB`, `OptionC`, `NextQuestion`. Connect option buttons to `SubmitOption(0/1/2)` and next button to `NextQuestion`.

- [ ] **Step 5: Verify quiz**

Run scene and load a lesson quiz.
Expected: question text appears, option buttons produce feedback.

- [ ] **Step 6: Commit**

```bash
git add Assets/_Project/Scripts/Quiz Assets/_Project/Scenes/Main.unity
git commit -m "feat: add quiz flow"
```

---

### Task 11: Implement Local Progress Save

**Files:**
- Create: `Assets/_Project/Scripts/Progress/LessonProgress.cs`
- Create: `Assets/_Project/Scripts/Progress/ProgressService.cs`
- Create: `Assets/_Project/Scripts/Progress/ProgressPanel.cs`
- Create: `Assets/_Project/Tests/EditMode/ProgressServiceTests.cs`

- [ ] **Step 1: Create progress model**

Create `Assets/_Project/Scripts/Progress/LessonProgress.cs`:

```csharp
using System;

namespace Project.Progress
{
    [Serializable]
    public class LessonProgress
    {
        public string lessonId;
        public bool completed;
        public int bestScore;
        public string lastPlayedAt;
    }
}
```

- [ ] **Step 2: Create progress service**

Create `Assets/_Project/Scripts/Progress/ProgressService.cs`:

```csharp
using System;
using UnityEngine;

namespace Project.Progress
{
    public class ProgressService
    {
        private const string Prefix = "lesson_progress_";

        public void SaveLessonResult(string lessonId, int score, bool completed)
        {
            LessonProgress current = LoadLessonProgress(lessonId);
            current.lessonId = lessonId;
            current.completed = current.completed || completed;
            current.bestScore = Math.Max(current.bestScore, score);
            current.lastPlayedAt = DateTime.UtcNow.ToString("O");
            PlayerPrefs.SetString(Prefix + lessonId, JsonUtility.ToJson(current));
            PlayerPrefs.Save();
        }

        public LessonProgress LoadLessonProgress(string lessonId)
        {
            string key = Prefix + lessonId;
            if (!PlayerPrefs.HasKey(key))
            {
                return new LessonProgress { lessonId = lessonId, completed = false, bestScore = 0, lastPlayedAt = string.Empty };
            }

            return JsonUtility.FromJson<LessonProgress>(PlayerPrefs.GetString(key));
        }
    }
}
```

- [ ] **Step 3: Create progress panel**

Create `Assets/_Project/Scripts/Progress/ProgressPanel.cs`:

```csharp
using Project.Lessons;
using Project.UI;
using TMPro;
using UnityEngine;

namespace Project.Progress
{
    public class ProgressPanel : BasePanel
    {
        [SerializeField] private LessonDatabase database;
        [SerializeField] private TMP_Text progressText;

        private readonly ProgressService progressService = new ProgressService();

        public override void Show()
        {
            base.Show();
            Render();
        }

        private void Render()
        {
            string text = "Tien do hoc tap\n";
            foreach (LessonData lesson in database.lessons)
            {
                LessonProgress progress = progressService.LoadLessonProgress(lesson.id);
                text += $"{lesson.title}: {(progress.completed ? "Hoan thanh" : "Chua hoan thanh")} - Diem tot nhat {progress.bestScore}\n";
            }

            progressText.text = text;
        }
    }
}
```

- [ ] **Step 4: Verify progress panel**

Run scene.
Expected: Progress panel lists all lessons with completion state and score.

- [ ] **Step 5: Commit**

```bash
git add Assets/_Project/Scripts/Progress Assets/_Project/Scenes/Main.unity
git commit -m "feat: add local progress tracking"
```

---

### Task 12: Final Integration And Windows Build

**Files:**
- Modify: `Assets/_Project/Scenes/Main.unity`
- Modify: sample ScriptableObject assets as needed
- Optional docs update: `docs/superpowers/specs/2026-07-17-unity-cpp-flowchart-mvp-design.md`

- [ ] **Step 1: Verify full navigation flow**

Run scene and test:

```text
Open app -> left sidebar visible -> select every feature -> right content changes -> no console errors.
```

- [ ] **Step 2: Verify C++ learning flow**

Run:

```text
Hoc lap trinh C++ -> Tinh tong hai so -> Bat dau mo phong -> Step through all nodes -> output Tong = 8.
```

Expected:

```text
Flowchart highlights Start, Input, Process, Output, End.
Variable table shows a=3, b=5, sum=8.
Output panel shows Tong = 8.
```

- [ ] **Step 3: Verify other sample lessons**

Run rectangle and unit conversion lessons.
Expected:

```text
Rectangle: width=4, height=6, area=24.
Unit conversion: meter=2, centimeter=200.
```

- [ ] **Step 4: Verify quiz flow**

Run quiz for at least one lesson.
Expected: answer buttons show correct/incorrect feedback and score updates.

- [ ] **Step 5: Verify progress save**

Complete one quiz, close play mode, enter play mode again.
Expected: Progress panel still shows best score through PlayerPrefs.

- [ ] **Step 6: Build Windows demo**

In Unity:

```text
File -> Build Profiles -> Windows -> Build
Output folder: Builds/Windows
```

Expected: Windows build completes and executable launches.

- [ ] **Step 7: Commit final integration**

```bash
git add Assets/_Project docs/superpowers
git commit -m "feat: integrate Unity learning simulation MVP"
```

---

## Self-Review

- Spec coverage: The plan covers two-panel UI, full feature sidebar, C++ flowchart simulation, variable/output state, quiz, progress, and structured panels for OS practice, application tools, virtual labs, algorithms, and interactive programming.
- Deferred scope: Advanced OS/application/network simulations are represented as structured panels in this MVP plan and should receive separate implementation plans after the flowchart learning vertical slice is stable.
- Type consistency: `AppFeature`, `LessonData`, `FlowchartData`, `SimulationStepData`, `VariableUpdateData`, `QuizData`, and `ProgressService` are used consistently across tasks.
- Test coverage: Expression evaluation and simulation runtime have EditMode tests. UI behavior is verified through Unity play-mode/manual integration steps because the current project has no existing UI test harness.
