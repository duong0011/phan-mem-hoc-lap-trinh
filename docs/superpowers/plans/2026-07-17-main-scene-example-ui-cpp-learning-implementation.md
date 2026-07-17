# Main Scene Example UI C++ Learning Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Build the Unity main scene from the `docs/ExampleUI` dashboard reference, then implement the first runnable C++ learning module for `Tinh tong hai so`.

**Architecture:** Use real Unity GameObjects and components in `Assets/_Project/Scenes/Main.unity`. Add a small testable simulation state model, a MonoBehaviour controller that binds real UI controls, and an editor-only scene builder that constructs the ExampleUI-inspired hierarchy through Unity APIs so the scene remains editable in the Inspector.

**Tech Stack:** Unity 6000.3.10f1, C#, UGUI, TextMeshPro, Unity Editor SceneManagement APIs, Unity Test Framework, Unity MCP.

---

## ExampleUI Reference Summary

The reference in `docs/ExampleUI/public/index.html`, `docs/ExampleUI/public/styles.css`, and `docs/ExampleUI/public/app.js` defines the target design:

- Left sidebar: width about 288 px, dark navy `#001f3f`, title `FlowCode C++`, active lesson button with blue highlight.
- Header: white 64 px bar with tabs `Mo phong`, `Ly thuyet` and right-aligned controls.
- Controls: `Reset` neutral, `Buoc tiep` secondary blue, `Chay` primary blue.
- Workspace: 12-column feel; flowchart card on the left, variable table and terminal/explanation stack on the right.
- Flowchart nodes: `BAT DAU`, `Khai bao`, `Nhap a, b`, `sum = a + b`, `Xuat sum`, `KET THUC`.
- Runtime behavior: step highlights one node, updates variables `a`, `b`, `sum`, appends terminal lines, and changes explanation text.

## File Structure

Create these focused files:

```text
Assets/_Project/Scripts/CppLearning/
  CppSumSimulationState.cs
  CppSumSimulationController.cs

Assets/_Project/Scripts/Editor/
  MainSceneExampleUiBuilder.cs

Assets/_Project/Tests/EditMode/
  CppSumSimulationStateTests.cs

Assets/_Project/Scenes/
  Main.unity
```

Responsibilities:

- `CppSumSimulationState.cs`: pure C# state machine for the sum lesson. No Unity UI dependencies.
- `CppSumSimulationController.cs`: MonoBehaviour that connects buttons, input fields, node cards, variable texts, console text, and explanation text.
- `MainSceneExampleUiBuilder.cs`: editor-only utility that creates `Main.unity` using real GameObjects and attaches `CppSumSimulationController`.
- `CppSumSimulationStateTests.cs`: edit-mode tests for step/reset/run behavior.

---

### Task 1: Add Testable C++ Sum Simulation State

**Files:**
- Create: `Assets/_Project/Scripts/CppLearning/CppSumSimulationState.cs`
- Test: `Assets/_Project/Tests/EditMode/CppSumSimulationStateTests.cs`

- [ ] **Step 1: Write the failing tests**

Create `Assets/_Project/Tests/EditMode/CppSumSimulationStateTests.cs`:

```csharp
using NUnit.Framework;
using Project.CppLearning;

namespace Project.Tests.EditMode
{
    public class CppSumSimulationStateTests
    {
        [Test]
        public void Reset_ClearsRuntimeValuesAndUsesInputs()
        {
            var state = new CppSumSimulationState();

            state.Reset(7, 9);

            Assert.AreEqual(-1, state.CurrentStepIndex);
            Assert.AreEqual(7, state.InputA);
            Assert.AreEqual(9, state.InputB);
            Assert.IsNull(state.ValueA);
            Assert.IsNull(state.ValueB);
            Assert.IsNull(state.ValueSum);
            Assert.AreEqual("Nhan Chay hoac Buoc tiep de bat dau mo phong.", state.Explanation);
            Assert.AreEqual(1, state.ConsoleLines.Count);
        }

        [Test]
        public void Step_DeclareStepInitializesVariablesToZero()
        {
            var state = new CppSumSimulationState();
            state.Reset(3, 5);

            state.Step();
            state.Step();

            Assert.AreEqual("node-declare", state.ActiveNodeId);
            Assert.AreEqual(0, state.ValueA);
            Assert.AreEqual(0, state.ValueB);
            Assert.AreEqual(0, state.ValueSum);
            CollectionAssert.Contains(state.ConsoleLines, "Khai bao bien: int a, b, sum;");
        }

        [Test]
        public void Step_InputAndProcessProduceExpectedSum()
        {
            var state = new CppSumSimulationState();
            state.Reset(3, 5);

            state.Step();
            state.Step();
            state.Step();
            state.Step();

            Assert.AreEqual("node-process", state.ActiveNodeId);
            Assert.AreEqual(3, state.ValueA);
            Assert.AreEqual(5, state.ValueB);
            Assert.AreEqual(8, state.ValueSum);
            CollectionAssert.Contains(state.ConsoleLines, "Tinh toan: sum = 3 + 5 = 8");
        }

        [Test]
        public void RunToEnd_CompletesAllStepsAndOutputsResult()
        {
            var state = new CppSumSimulationState();
            state.Reset(4, 6);

            state.RunToEnd();

            Assert.AreEqual("node-end", state.ActiveNodeId);
            Assert.AreEqual(10, state.ValueSum);
            Assert.IsTrue(state.IsComplete);
            CollectionAssert.Contains(state.ConsoleLines, ">>> Ket qua: 10");
        }
    }
}
```

- [ ] **Step 2: Run tests to verify they fail**

Run through Unity MCP:

```text
tests-run testMode=EditMode testClass=Project.Tests.EditMode.CppSumSimulationStateTests
```

Expected: compile/test failure because `Project.CppLearning.CppSumSimulationState` does not exist.

- [ ] **Step 3: Implement the pure state model**

Create `Assets/_Project/Scripts/CppLearning/CppSumSimulationState.cs`:

```csharp
using System.Collections.Generic;

namespace Project.CppLearning
{
    public class CppSumSimulationState
    {
        private const string InitialExplanation = "Nhan Chay hoac Buoc tiep de bat dau mo phong.";

        private readonly List<string> consoleLines = new List<string>();

        public int CurrentStepIndex { get; private set; } = -1;
        public int InputA { get; private set; } = 3;
        public int InputB { get; private set; } = 5;
        public int? ValueA { get; private set; }
        public int? ValueB { get; private set; }
        public int? ValueSum { get; private set; }
        public string ActiveNodeId { get; private set; }
        public string Explanation { get; private set; } = InitialExplanation;
        public IReadOnlyList<string> ConsoleLines => consoleLines;
        public bool IsComplete => CurrentStepIndex >= Steps.Length - 1;

        public static readonly CppSumStep[] Steps =
        {
            new CppSumStep("node-start", "BAT DAU", "Chuong trinh C++ bat dau tu ham main()."),
            new CppSumStep("node-declare", "Khai bao", "Cap phat bo nho cho 3 bien kieu so nguyen int."),
            new CppSumStep("node-input", "Nhap a, b", "Doc hai gia tri dau vao va gan vao bien a, b."),
            new CppSumStep("node-process", "sum = a + b", "CPU thuc hien phep cong va luu ket qua vao bien sum."),
            new CppSumStep("node-output", "Xuat sum", "In gia tri cua bien sum ra man hinh console."),
            new CppSumStep("node-end", "KET THUC", "Chuong trinh ket thuc thanh cong voi return 0.")
        };

        public void Reset(int inputA, int inputB)
        {
            CurrentStepIndex = -1;
            InputA = inputA;
            InputB = inputB;
            ValueA = null;
            ValueB = null;
            ValueSum = null;
            ActiveNodeId = null;
            Explanation = InitialExplanation;
            consoleLines.Clear();
            consoleLines.Add("// Chuong trinh da san sang.");
        }

        public bool Step()
        {
            if (IsComplete)
            {
                return false;
            }

            CurrentStepIndex++;
            CppSumStep step = Steps[CurrentStepIndex];
            ActiveNodeId = step.NodeId;
            Explanation = step.Explanation;

            switch (step.NodeId)
            {
                case "node-start":
                    consoleLines.Add("Bat dau chuong trinh...");
                    break;
                case "node-declare":
                    ValueA = 0;
                    ValueB = 0;
                    ValueSum = 0;
                    consoleLines.Add("Khai bao bien: int a, b, sum;");
                    break;
                case "node-input":
                    ValueA = InputA;
                    ValueB = InputB;
                    consoleLines.Add($"cin >> a; Gia tri: {InputA}");
                    consoleLines.Add($"cin >> b; Gia tri: {InputB}");
                    break;
                case "node-process":
                    ValueSum = (ValueA ?? 0) + (ValueB ?? 0);
                    consoleLines.Add($"Tinh toan: sum = {ValueA} + {ValueB} = {ValueSum}");
                    break;
                case "node-output":
                    consoleLines.Add($"cout << sum; Gia tri: {ValueSum}");
                    consoleLines.Add($">>> Ket qua: {ValueSum}");
                    break;
                case "node-end":
                    consoleLines.Add("Chuong trinh hoan tat.");
                    break;
            }

            return true;
        }

        public void RunToEnd()
        {
            while (Step())
            {
            }
        }
    }

    public readonly struct CppSumStep
    {
        public CppSumStep(string nodeId, string title, string explanation)
        {
            NodeId = nodeId;
            Title = title;
            Explanation = explanation;
        }

        public string NodeId { get; }
        public string Title { get; }
        public string Explanation { get; }
    }
}
```

- [ ] **Step 4: Run tests to verify they pass**

Run through Unity MCP:

```text
tests-run testMode=EditMode testClass=Project.Tests.EditMode.CppSumSimulationStateTests includePassingTests=true
```

Expected: all four tests pass.

- [ ] **Step 5: Commit**

```bash
git add Assets/_Project/Scripts/CppLearning/CppSumSimulationState.cs Assets/_Project/Tests/EditMode/CppSumSimulationStateTests.cs
git commit -m "feat: add c++ sum simulation state"
```

---

### Task 2: Add UI Controller For C++ Learning Panel

**Files:**
- Create: `Assets/_Project/Scripts/CppLearning/CppSumSimulationController.cs`

- [ ] **Step 1: Create the controller script**

Create `Assets/_Project/Scripts/CppLearning/CppSumSimulationController.cs`:

```csharp
using System.Collections;
using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Project.CppLearning
{
    public class CppSumSimulationController : MonoBehaviour
    {
        [Header("Inputs")]
        [SerializeField] private TMP_InputField inputAField;
        [SerializeField] private TMP_InputField inputBField;

        [Header("Controls")]
        [SerializeField] private Button runButton;
        [SerializeField] private Button stepButton;
        [SerializeField] private Button resetButton;

        [Header("Flowchart")]
        [SerializeField] private List<Image> nodeBackgrounds = new List<Image>();
        [SerializeField] private Color nodeNormalColor = new Color(0.972f, 0.98f, 0.988f);
        [SerializeField] private Color nodeActiveColor = new Color(0.86f, 0.93f, 1f);
        [SerializeField] private Color nodeCompletedColor = new Color(0.9f, 0.98f, 0.93f);

        [Header("State Text")]
        [SerializeField] private TMP_Text valueAText;
        [SerializeField] private TMP_Text valueBText;
        [SerializeField] private TMP_Text valueSumText;
        [SerializeField] private TMP_Text consoleText;
        [SerializeField] private TMP_Text explanationText;
        [SerializeField] private TMP_Text statusBadgeText;

        [SerializeField] private float runDelay = 0.75f;

        private readonly CppSumSimulationState state = new CppSumSimulationState();
        private Coroutine runRoutine;

        public void Configure(
            TMP_InputField inputA,
            TMP_InputField inputB,
            Button run,
            Button step,
            Button reset,
            List<Image> nodes,
            TMP_Text valueA,
            TMP_Text valueB,
            TMP_Text valueSum,
            TMP_Text console,
            TMP_Text explanation,
            TMP_Text statusBadge)
        {
            inputAField = inputA;
            inputBField = inputB;
            runButton = run;
            stepButton = step;
            resetButton = reset;
            nodeBackgrounds = nodes;
            valueAText = valueA;
            valueBText = valueB;
            valueSumText = valueSum;
            consoleText = console;
            explanationText = explanation;
            statusBadgeText = statusBadge;
        }

        private void Awake()
        {
            WireButtons();
            ResetSimulation();
        }

        private void OnValidate()
        {
            if (!Application.isPlaying)
            {
                return;
            }

            SyncUi();
        }

        private void WireButtons()
        {
            if (runButton != null)
            {
                runButton.onClick.RemoveListener(RunSimulation);
                runButton.onClick.AddListener(RunSimulation);
            }

            if (stepButton != null)
            {
                stepButton.onClick.RemoveListener(StepSimulation);
                stepButton.onClick.AddListener(StepSimulation);
            }

            if (resetButton != null)
            {
                resetButton.onClick.RemoveListener(ResetSimulation);
                resetButton.onClick.AddListener(ResetSimulation);
            }
        }

        public void ResetSimulation()
        {
            StopRunRoutine();
            int inputA = ReadInput(inputAField, 3);
            int inputB = ReadInput(inputBField, 5);
            state.Reset(inputA, inputB);
            SyncUi();
        }

        public void StepSimulation()
        {
            StopRunRoutine();
            state.Step();
            SyncUi();
        }

        public void RunSimulation()
        {
            StopRunRoutine();
            runRoutine = StartCoroutine(RunRoutine());
        }

        private IEnumerator RunRoutine()
        {
            while (!state.IsComplete)
            {
                state.Step();
                SyncUi();
                yield return new WaitForSeconds(runDelay);
            }

            runRoutine = null;
            SyncUi();
        }

        private void StopRunRoutine()
        {
            if (runRoutine == null)
            {
                return;
            }

            StopCoroutine(runRoutine);
            runRoutine = null;
        }

        private static int ReadInput(TMP_InputField field, int fallback)
        {
            if (field == null || string.IsNullOrWhiteSpace(field.text))
            {
                return fallback;
            }

            return int.TryParse(field.text, out int value) ? value : fallback;
        }

        private void SyncUi()
        {
            SetText(valueAText, state.ValueA.HasValue ? state.ValueA.Value.ToString() : "?");
            SetText(valueBText, state.ValueB.HasValue ? state.ValueB.Value.ToString() : "?");
            SetText(valueSumText, state.ValueSum.HasValue ? state.ValueSum.Value.ToString() : "?");
            SetText(explanationText, state.Explanation);
            SetText(statusBadgeText, state.IsComplete ? "Done" : "Active");
            SetText(consoleText, BuildConsoleText());
            SyncNodeColors();

            if (stepButton != null)
            {
                stepButton.interactable = !state.IsComplete && runRoutine == null;
            }

            if (runButton != null)
            {
                runButton.interactable = !state.IsComplete && runRoutine == null;
            }
        }

        private string BuildConsoleText()
        {
            var builder = new StringBuilder();
            foreach (string line in state.ConsoleLines)
            {
                builder.Append("> ");
                builder.AppendLine(line);
            }

            return builder.ToString();
        }

        private void SyncNodeColors()
        {
            for (int i = 0; i < nodeBackgrounds.Count; i++)
            {
                Image node = nodeBackgrounds[i];
                if (node == null)
                {
                    continue;
                }

                if (i < state.CurrentStepIndex)
                {
                    node.color = nodeCompletedColor;
                }
                else if (i == state.CurrentStepIndex)
                {
                    node.color = nodeActiveColor;
                }
                else
                {
                    node.color = nodeNormalColor;
                }
            }
        }

        private static void SetText(TMP_Text text, string value)
        {
            if (text != null)
            {
                text.text = value;
            }
        }
    }
}
```

- [ ] **Step 2: Refresh and compile**

Run through Unity MCP:

```text
assets-refresh options=ForceSynchronousImport
```

Expected: Unity compiles without C# errors.

- [ ] **Step 3: Run state tests again**

Run through Unity MCP:

```text
tests-run testMode=EditMode testClass=Project.Tests.EditMode.CppSumSimulationStateTests includePassingTests=true
```

Expected: all tests pass.

- [ ] **Step 4: Commit**

```bash
git add Assets/_Project/Scripts/CppLearning/CppSumSimulationController.cs
git commit -m "feat: add c++ sum simulation UI controller"
```

---

### Task 3: Add Editor Builder For ExampleUI-Inspired Main Scene

**Files:**
- Create: `Assets/_Project/Scripts/Editor/MainSceneExampleUiBuilder.cs`
- Create/modify by running builder: `Assets/_Project/Scenes/Main.unity`

- [ ] **Step 1: Create the editor scene builder**

Create `Assets/_Project/Scripts/Editor/MainSceneExampleUiBuilder.cs`:

```csharp
#if UNITY_EDITOR
using System.Collections.Generic;
using Project.CppLearning;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Project.EditorTools
{
    public static class MainSceneExampleUiBuilder
    {
        private const string ScenePath = "Assets/_Project/Scenes/Main.unity";

        private static readonly Color SidebarColor = Hex("#001F3F");
        private static readonly Color ContentBackground = Hex("#F1F5F9");
        private static readonly Color CardColor = Color.white;
        private static readonly Color PrimaryBlue = Hex("#2563EB");
        private static readonly Color SecondaryBlue = Hex("#EFF6FF");
        private static readonly Color TextDark = Hex("#0F172A");
        private static readonly Color TextMuted = Hex("#64748B");
        private static readonly Color BorderColor = Hex("#E2E8F0");

        [MenuItem("Project/Build Main Example UI Scene")]
        public static void BuildMainScene()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            EnsureFolder("Assets/_Project");
            EnsureFolder("Assets/_Project/Scenes");

            GameObject eventSystem = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
            eventSystem.transform.SetAsFirstSibling();

            GameObject mainApp = new GameObject("MainApp");
            GameObject canvasObject = new GameObject("Canvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvasObject.transform.SetParent(mainApp.transform, false);
            Canvas canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1600f, 900f);
            scaler.matchWidthOrHeight = 0.5f;

            GameObject mainLayout = CreatePanel("MainLayout", canvasObject.transform, ContentBackground);
            Stretch(mainLayout.GetComponent<RectTransform>());

            GameObject sidebar = CreatePanel("SidebarPanel", mainLayout.transform, SidebarColor);
            RectTransform sidebarRect = sidebar.GetComponent<RectTransform>();
            sidebarRect.anchorMin = new Vector2(0f, 0f);
            sidebarRect.anchorMax = new Vector2(0f, 1f);
            sidebarRect.pivot = new Vector2(0f, 0.5f);
            sidebarRect.sizeDelta = new Vector2(288f, 0f);
            sidebarRect.anchoredPosition = Vector2.zero;
            VerticalLayoutGroup sidebarLayout = sidebar.AddComponent<VerticalLayoutGroup>();
            sidebarLayout.padding = new RectOffset(24, 24, 24, 24);
            sidebarLayout.spacing = 12f;
            sidebarLayout.childControlHeight = false;
            sidebarLayout.childForceExpandHeight = false;

            BuildSidebar(sidebar.transform);

            GameObject content = CreatePanel("ContentPanel", mainLayout.transform, ContentBackground);
            RectTransform contentRect = content.GetComponent<RectTransform>();
            contentRect.anchorMin = new Vector2(0f, 0f);
            contentRect.anchorMax = new Vector2(1f, 1f);
            contentRect.offsetMin = new Vector2(288f, 0f);
            contentRect.offsetMax = Vector2.zero;

            BuildContent(content.transform);

            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.Refresh();
            Selection.activeObject = canvasObject;
            Debug.Log($"Built main ExampleUI scene at {ScenePath}");
        }

        private static void BuildSidebar(Transform parent)
        {
            GameObject titleRow = new GameObject("TitleRow", typeof(RectTransform));
            titleRow.transform.SetParent(parent, false);
            RectTransform titleRect = titleRow.GetComponent<RectTransform>();
            titleRect.sizeDelta = new Vector2(0f, 64f);
            HorizontalLayoutGroup titleLayout = titleRow.AddComponent<HorizontalLayoutGroup>();
            titleLayout.spacing = 12f;
            titleLayout.childAlignment = TextAnchor.MiddleLeft;

            TMP_Text icon = CreateText("AppIcon", titleRow.transform, "</>", 22, FontStyles.Bold, Color.white);
            icon.alignment = TextAlignmentOptions.Center;
            Image iconBg = icon.gameObject.AddComponent<Image>();
            iconBg.color = PrimaryBlue;
            RectTransform iconRect = icon.rectTransform;
            iconRect.sizeDelta = new Vector2(44f, 44f);

            TMP_Text title = CreateText("AppTitle", titleRow.transform, "FlowCode C++", 22, FontStyles.Bold, Color.white);
            title.alignment = TextAlignmentOptions.MidlineLeft;
            title.rectTransform.sizeDelta = new Vector2(170f, 44f);

            TMP_Text section = CreateText("SidebarSectionLabel", parent, "BAI HOC CO BAN", 12, FontStyles.Bold, Hex("#94A3B8"));
            section.rectTransform.sizeDelta = new Vector2(0f, 28f);

            CreateSidebarButton(parent, "Tinh tong 2 so", true);
            CreateSidebarButton(parent, "Cau truc dieu kien", false);
            CreateSidebarButton(parent, "Vong lap For", false);
            CreateSidebarButton(parent, "Mo phong thuat toan", false);
            CreateSidebarButton(parent, "Tien do hoc tap", false);

            GameObject spacer = new GameObject("SidebarSpacer", typeof(RectTransform), typeof(LayoutElement));
            spacer.transform.SetParent(parent, false);
            spacer.GetComponent<LayoutElement>().flexibleHeight = 1f;

            GameObject progress = CreatePanel("CourseProgressCard", parent, Hex("#082F5F"));
            RectTransform progressRect = progress.GetComponent<RectTransform>();
            progressRect.sizeDelta = new Vector2(0f, 116f);
            VerticalLayoutGroup progressLayout = progress.AddComponent<VerticalLayoutGroup>();
            progressLayout.padding = new RectOffset(16, 16, 14, 14);
            progressLayout.spacing = 8f;
            CreateText("ProgressTitle", progress.transform, "Tien do khoa hoc", 14, FontStyles.Normal, Hex("#BFDBFE"));
            CreateProgressBar(progress.transform);
            CreateText("ProgressDetail", progress.transform, "1 / 12 bai hoan thanh", 12, FontStyles.Normal, Hex("#94A3B8"));
        }

        private static void BuildContent(Transform parent)
        {
            GameObject header = CreatePanel("Header", parent, Color.white);
            RectTransform headerRect = header.GetComponent<RectTransform>();
            headerRect.anchorMin = new Vector2(0f, 1f);
            headerRect.anchorMax = new Vector2(1f, 1f);
            headerRect.pivot = new Vector2(0.5f, 1f);
            headerRect.offsetMin = new Vector2(0f, -64f);
            headerRect.offsetMax = Vector2.zero;

            TMP_Text tab = CreateText("ActiveTab", header.transform, "Mo phong", 18, FontStyles.Bold, PrimaryBlue);
            RectTransform tabRect = tab.rectTransform;
            tabRect.anchorMin = new Vector2(0f, 0f);
            tabRect.anchorMax = new Vector2(0f, 1f);
            tabRect.offsetMin = new Vector2(32f, 0f);
            tabRect.offsetMax = new Vector2(160f, 0f);

            TMP_Text theory = CreateText("TheoryTab", header.transform, "Ly thuyet", 18, FontStyles.Normal, TextMuted);
            RectTransform theoryRect = theory.rectTransform;
            theoryRect.anchorMin = new Vector2(0f, 0f);
            theoryRect.anchorMax = new Vector2(0f, 1f);
            theoryRect.offsetMin = new Vector2(170f, 0f);
            theoryRect.offsetMax = new Vector2(300f, 0f);

            GameObject controls = new GameObject("HeaderControls", typeof(RectTransform));
            controls.transform.SetParent(header.transform, false);
            RectTransform controlsRect = controls.GetComponent<RectTransform>();
            controlsRect.anchorMin = new Vector2(1f, 0.5f);
            controlsRect.anchorMax = new Vector2(1f, 0.5f);
            controlsRect.pivot = new Vector2(1f, 0.5f);
            controlsRect.sizeDelta = new Vector2(440f, 44f);
            controlsRect.anchoredPosition = new Vector2(-32f, 0f);
            HorizontalLayoutGroup controlsLayout = controls.AddComponent<HorizontalLayoutGroup>();
            controlsLayout.spacing = 12f;
            controlsLayout.childControlWidth = false;
            controlsLayout.childForceExpandWidth = false;

            Button resetButton = CreateButton(controls.transform, "ResetButton", "Reset", new Vector2(104f, 40f), Color.white, TextMuted, BorderColor);
            Button stepButton = CreateButton(controls.transform, "StepButton", "Buoc tiep", new Vector2(128f, 40f), SecondaryBlue, PrimaryBlue, Hex("#BFDBFE"));
            Button runButton = CreateButton(controls.transform, "RunButton", "Chay", new Vector2(112f, 40f), PrimaryBlue, Color.white, PrimaryBlue);

            GameObject workspace = new GameObject("Workspace", typeof(RectTransform));
            workspace.transform.SetParent(parent, false);
            RectTransform workspaceRect = workspace.GetComponent<RectTransform>();
            workspaceRect.anchorMin = new Vector2(0f, 0f);
            workspaceRect.anchorMax = new Vector2(1f, 1f);
            workspaceRect.offsetMin = new Vector2(24f, 24f);
            workspaceRect.offsetMax = new Vector2(-24f, -88f);

            CppSumSimulationController controller = workspace.AddComponent<CppSumSimulationController>();
            BuildWorkspacePanels(workspace.transform, controller, runButton, stepButton, resetButton);
        }

        private static void BuildWorkspacePanels(Transform workspace, CppSumSimulationController controller, Button runButton, Button stepButton, Button resetButton)
        {
            GameObject flowCard = CreatePanel("FlowchartPanel", workspace, CardColor);
            RectTransform flowRect = flowCard.GetComponent<RectTransform>();
            flowRect.anchorMin = new Vector2(0f, 0f);
            flowRect.anchorMax = new Vector2(0.58f, 1f);
            flowRect.offsetMin = Vector2.zero;
            flowRect.offsetMax = new Vector2(-12f, 0f);
            CreateCardHeader(flowCard.transform, "So do thuat toan", "Active");

            GameObject flowBody = CreatePanel("FlowchartBody", flowCard.transform, Hex("#F8FAFC"));
            RectTransform flowBodyRect = flowBody.GetComponent<RectTransform>();
            flowBodyRect.anchorMin = new Vector2(0f, 0f);
            flowBodyRect.anchorMax = new Vector2(1f, 1f);
            flowBodyRect.offsetMin = new Vector2(20f, 20f);
            flowBodyRect.offsetMax = new Vector2(-20f, -72f);

            List<Image> nodes = BuildFlowchart(flowBody.transform);

            GameObject rightColumn = new GameObject("RightColumn", typeof(RectTransform));
            rightColumn.transform.SetParent(workspace, false);
            RectTransform rightRect = rightColumn.GetComponent<RectTransform>();
            rightRect.anchorMin = new Vector2(0.58f, 0f);
            rightRect.anchorMax = new Vector2(1f, 1f);
            rightRect.offsetMin = new Vector2(12f, 0f);
            rightRect.offsetMax = Vector2.zero;

            GameObject variablesCard = CreatePanel("VariableTablePanel", rightColumn.transform, CardColor);
            RectTransform varsRect = variablesCard.GetComponent<RectTransform>();
            varsRect.anchorMin = new Vector2(0f, 0.55f);
            varsRect.anchorMax = new Vector2(1f, 1f);
            varsRect.offsetMin = Vector2.zero;
            varsRect.offsetMax = Vector2.zero;
            CreateCardHeader(variablesCard.transform, "Bang bien (RAM)", string.Empty);
            (TMP_Text valueA, TMP_Text valueB, TMP_Text valueSum) = BuildVariableTable(variablesCard.transform);

            GameObject terminalCard = CreatePanel("TerminalPanel", rightColumn.transform, Hex("#0F172A"));
            RectTransform terminalRect = terminalCard.GetComponent<RectTransform>();
            terminalRect.anchorMin = new Vector2(0f, 0f);
            terminalRect.anchorMax = new Vector2(1f, 0.52f);
            terminalRect.offsetMin = Vector2.zero;
            terminalRect.offsetMax = Vector2.zero;
            TMP_Text consoleText = BuildTerminal(terminalCard.transform);

            GameObject inputRow = new GameObject("InputRow", typeof(RectTransform));
            inputRow.transform.SetParent(flowCard.transform, false);
            RectTransform inputRowRect = inputRow.GetComponent<RectTransform>();
            inputRowRect.anchorMin = new Vector2(0f, 0f);
            inputRowRect.anchorMax = new Vector2(1f, 0f);
            inputRowRect.pivot = new Vector2(0.5f, 0f);
            inputRowRect.offsetMin = new Vector2(20f, 20f);
            inputRowRect.offsetMax = new Vector2(-20f, 72f);
            HorizontalLayoutGroup inputLayout = inputRow.AddComponent<HorizontalLayoutGroup>();
            inputLayout.spacing = 12f;
            inputLayout.childControlWidth = false;
            inputLayout.childForceExpandWidth = false;
            CreateText("InputLabel", inputRow.transform, "Input:", 16, FontStyles.Bold, TextDark).rectTransform.sizeDelta = new Vector2(70f, 42f);
            TMP_InputField inputA = CreateInput(inputRow.transform, "InputA", "3");
            TMP_InputField inputB = CreateInput(inputRow.transform, "InputB", "5");

            TMP_Text explanation = CreateText("ExplanationText", terminalCard.transform, "Nhan Chay hoac Buoc tiep de bat dau mo phong.", 14, FontStyles.Normal, Hex("#E2E8F0"));
            RectTransform explanationRect = explanation.rectTransform;
            explanationRect.anchorMin = new Vector2(0f, 0f);
            explanationRect.anchorMax = new Vector2(1f, 0f);
            explanationRect.pivot = new Vector2(0.5f, 0f);
            explanationRect.offsetMin = new Vector2(18f, 16f);
            explanationRect.offsetMax = new Vector2(-18f, 88f);

            TMP_Text statusBadge = flowCard.transform.Find("Header/StatusBadge").GetComponentInChildren<TMP_Text>();
            controller.Configure(inputA, inputB, runButton, stepButton, resetButton, nodes, valueA, valueB, valueSum, consoleText, explanation, statusBadge);
            EditorUtility.SetDirty(controller);
        }

        private static List<Image> BuildFlowchart(Transform parent)
        {
            var nodes = new List<Image>();
            string[] names = { "BAT DAU", "Khai bao: int a, b, sum", "Nhap a, b", "sum = a + b", "Xuat sum", "KET THUC" };
            string[] objectNames = { "node-start", "node-declare", "node-input", "node-process", "node-output", "node-end" };
            for (int i = 0; i < names.Length; i++)
            {
                GameObject node = CreatePanel(objectNames[i], parent, Hex("#F8FAFC"));
                RectTransform nodeRect = node.GetComponent<RectTransform>();
                nodeRect.anchorMin = new Vector2(0.5f, 1f);
                nodeRect.anchorMax = new Vector2(0.5f, 1f);
                nodeRect.pivot = new Vector2(0.5f, 1f);
                nodeRect.sizeDelta = new Vector2(i == 0 || i == names.Length - 1 ? 180f : 260f, 58f);
                nodeRect.anchoredPosition = new Vector2(0f, -36f - i * 78f);
                Image nodeImage = node.GetComponent<Image>();
                nodeImage.color = Hex("#F8FAFC");
                nodes.Add(nodeImage);
                TMP_Text nodeText = CreateText("Label", node.transform, names[i], 15, FontStyles.Bold, TextDark);
                Stretch(nodeText.rectTransform);

                if (i < names.Length - 1)
                {
                    TMP_Text arrow = CreateText("Arrow", parent, "v", 22, FontStyles.Bold, Hex("#CBD5E1"));
                    RectTransform arrowRect = arrow.rectTransform;
                    arrowRect.anchorMin = new Vector2(0.5f, 1f);
                    arrowRect.anchorMax = new Vector2(0.5f, 1f);
                    arrowRect.pivot = new Vector2(0.5f, 1f);
                    arrowRect.sizeDelta = new Vector2(40f, 28f);
                    arrowRect.anchoredPosition = new Vector2(0f, -96f - i * 78f);
                }
            }

            return nodes;
        }

        private static (TMP_Text valueA, TMP_Text valueB, TMP_Text valueSum) BuildVariableTable(Transform parent)
        {
            GameObject table = new GameObject("VariableRows", typeof(RectTransform));
            table.transform.SetParent(parent, false);
            RectTransform tableRect = table.GetComponent<RectTransform>();
            tableRect.anchorMin = new Vector2(0f, 0f);
            tableRect.anchorMax = new Vector2(1f, 1f);
            tableRect.offsetMin = new Vector2(20f, 20f);
            tableRect.offsetMax = new Vector2(-20f, -72f);
            VerticalLayoutGroup layout = table.AddComponent<VerticalLayoutGroup>();
            layout.spacing = 8f;
            layout.childControlHeight = false;
            layout.childForceExpandHeight = false;

            CreateVariableHeader(table.transform);
            TMP_Text valueA = CreateVariableRow(table.transform, "a", "int", "?");
            TMP_Text valueB = CreateVariableRow(table.transform, "b", "int", "?");
            TMP_Text valueSum = CreateVariableRow(table.transform, "sum", "int", "?");
            return (valueA, valueB, valueSum);
        }

        private static TMP_Text BuildTerminal(Transform parent)
        {
            TMP_Text title = CreateText("TerminalTitle", parent, "SIMULATED TERMINAL", 11, FontStyles.Bold, Hex("#64748B"));
            RectTransform titleRect = title.rectTransform;
            titleRect.anchorMin = new Vector2(0f, 1f);
            titleRect.anchorMax = new Vector2(1f, 1f);
            titleRect.pivot = new Vector2(0.5f, 1f);
            titleRect.offsetMin = new Vector2(18f, -48f);
            titleRect.offsetMax = new Vector2(-18f, -16f);

            TMP_Text console = CreateText("ConsoleOutput", parent, "> // Chuong trinh da san sang.", 15, FontStyles.Normal, Hex("#4ADE80"));
            console.font = TMP_Settings.defaultFontAsset;
            console.alignment = TextAlignmentOptions.TopLeft;
            RectTransform consoleRect = console.rectTransform;
            consoleRect.anchorMin = new Vector2(0f, 0f);
            consoleRect.anchorMax = new Vector2(1f, 1f);
            consoleRect.offsetMin = new Vector2(18f, 104f);
            consoleRect.offsetMax = new Vector2(-18f, -56f);
            return console;
        }

        private static void CreateVariableHeader(Transform parent)
        {
            GameObject row = new GameObject("HeaderRow", typeof(RectTransform));
            row.transform.SetParent(parent, false);
            row.GetComponent<RectTransform>().sizeDelta = new Vector2(0f, 28f);
            HorizontalLayoutGroup layout = row.AddComponent<HorizontalLayoutGroup>();
            layout.childControlWidth = false;
            layout.childForceExpandWidth = false;
            CreateText("Name", row.transform, "Ten bien", 12, FontStyles.Bold, TextMuted).rectTransform.sizeDelta = new Vector2(150f, 28f);
            CreateText("Type", row.transform, "Kieu", 12, FontStyles.Bold, TextMuted).rectTransform.sizeDelta = new Vector2(90f, 28f);
            CreateText("Value", row.transform, "Gia tri", 12, FontStyles.Bold, TextMuted).rectTransform.sizeDelta = new Vector2(90f, 28f);
        }

        private static TMP_Text CreateVariableRow(Transform parent, string variableName, string type, string value)
        {
            GameObject row = CreatePanel(variableName + "Row", parent, Hex("#F8FAFC"));
            row.GetComponent<RectTransform>().sizeDelta = new Vector2(0f, 42f);
            HorizontalLayoutGroup layout = row.AddComponent<HorizontalLayoutGroup>();
            layout.padding = new RectOffset(10, 10, 6, 6);
            layout.childControlWidth = false;
            layout.childForceExpandWidth = false;
            CreateText("Name", row.transform, variableName, 15, FontStyles.Bold, TextDark).rectTransform.sizeDelta = new Vector2(140f, 30f);
            CreateText("Type", row.transform, type, 14, FontStyles.Italic, TextMuted).rectTransform.sizeDelta = new Vector2(88f, 30f);
            TMP_Text valueText = CreateText("Value", row.transform, value, 15, FontStyles.Bold, PrimaryBlue);
            valueText.rectTransform.sizeDelta = new Vector2(90f, 30f);
            return valueText;
        }

        private static void CreateCardHeader(Transform parent, string title, string badge)
        {
            GameObject header = CreatePanel("Header", parent, Color.white);
            RectTransform headerRect = header.GetComponent<RectTransform>();
            headerRect.anchorMin = new Vector2(0f, 1f);
            headerRect.anchorMax = new Vector2(1f, 1f);
            headerRect.pivot = new Vector2(0.5f, 1f);
            headerRect.offsetMin = new Vector2(0f, -56f);
            headerRect.offsetMax = Vector2.zero;
            TMP_Text titleText = CreateText("Title", header.transform, title, 17, FontStyles.Bold, TextDark);
            titleText.rectTransform.offsetMin = new Vector2(18f, 0f);
            titleText.rectTransform.offsetMax = new Vector2(-120f, 0f);
            Stretch(titleText.rectTransform);
            if (!string.IsNullOrEmpty(badge))
            {
                GameObject badgeObject = CreatePanel("StatusBadge", header.transform, Hex("#EFF6FF"));
                RectTransform badgeRect = badgeObject.GetComponent<RectTransform>();
                badgeRect.anchorMin = new Vector2(1f, 0.5f);
                badgeRect.anchorMax = new Vector2(1f, 0.5f);
                badgeRect.pivot = new Vector2(1f, 0.5f);
                badgeRect.sizeDelta = new Vector2(74f, 28f);
                badgeRect.anchoredPosition = new Vector2(-18f, 0f);
                TMP_Text badgeText = CreateText("Label", badgeObject.transform, badge, 12, FontStyles.Bold, PrimaryBlue);
                Stretch(badgeText.rectTransform);
            }
        }

        private static Button CreateSidebarButton(Transform parent, string label, bool active)
        {
            Color background = active ? Hex("#1D4ED8") : Hex("#062A52");
            Color text = active ? Color.white : Hex("#CBD5E1");
            Button button = CreateButton(parent, label.Replace(" ", string.Empty) + "Button", label, new Vector2(0f, 42f), background, text, active ? Hex("#60A5FA") : Hex("#0B3A6B"));
            button.GetComponent<RectTransform>().sizeDelta = new Vector2(0f, 42f);
            return button;
        }

        private static Button CreateButton(Transform parent, string name, string label, Vector2 size, Color background, Color textColor, Color borderColor)
        {
            GameObject buttonObject = CreatePanel(name, parent, background);
            RectTransform rect = buttonObject.GetComponent<RectTransform>();
            rect.sizeDelta = size;
            Button button = buttonObject.AddComponent<Button>();
            ColorBlock colors = button.colors;
            colors.normalColor = background;
            colors.highlightedColor = Color.Lerp(background, Color.white, 0.12f);
            colors.pressedColor = Color.Lerp(background, Color.black, 0.12f);
            colors.selectedColor = colors.highlightedColor;
            button.colors = colors;
            Outline outline = buttonObject.AddComponent<Outline>();
            outline.effectColor = borderColor;
            outline.effectDistance = new Vector2(1f, -1f);
            TMP_Text text = CreateText("Label", buttonObject.transform, label, 15, FontStyles.Bold, textColor);
            Stretch(text.rectTransform);
            return button;
        }

        private static TMP_InputField CreateInput(Transform parent, string name, string defaultText)
        {
            GameObject root = CreatePanel(name, parent, Color.white);
            RectTransform rootRect = root.GetComponent<RectTransform>();
            rootRect.sizeDelta = new Vector2(104f, 42f);
            Outline outline = root.AddComponent<Outline>();
            outline.effectColor = BorderColor;
            outline.effectDistance = new Vector2(1f, -1f);
            TMP_InputField input = root.AddComponent<TMP_InputField>();
            TMP_Text text = CreateText("Text", root.transform, defaultText, 16, FontStyles.Bold, TextDark);
            text.alignment = TextAlignmentOptions.Center;
            Stretch(text.rectTransform);
            TMP_Text placeholder = CreateText("Placeholder", root.transform, defaultText, 16, FontStyles.Normal, TextMuted);
            placeholder.alignment = TextAlignmentOptions.Center;
            Stretch(placeholder.rectTransform);
            input.textComponent = text;
            input.placeholder = placeholder;
            input.text = defaultText;
            input.contentType = TMP_InputField.ContentType.IntegerNumber;
            return input;
        }

        private static void CreateProgressBar(Transform parent)
        {
            GameObject track = CreatePanel("ProgressTrack", parent, Hex("#334155"));
            track.GetComponent<RectTransform>().sizeDelta = new Vector2(0f, 8f);
            GameObject fill = CreatePanel("ProgressFill", track.transform, PrimaryBlue);
            RectTransform fillRect = fill.GetComponent<RectTransform>();
            fillRect.anchorMin = new Vector2(0f, 0f);
            fillRect.anchorMax = new Vector2(0.33f, 1f);
            fillRect.offsetMin = Vector2.zero;
            fillRect.offsetMax = Vector2.zero;
        }

        private static GameObject CreatePanel(string name, Transform parent, Color color)
        {
            GameObject gameObject = new GameObject(name, typeof(RectTransform), typeof(Image));
            gameObject.transform.SetParent(parent, false);
            Image image = gameObject.GetComponent<Image>();
            image.color = color;
            return gameObject;
        }

        private static TMP_Text CreateText(string name, Transform parent, string text, int size, FontStyles style, Color color)
        {
            GameObject gameObject = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
            gameObject.transform.SetParent(parent, false);
            TMP_Text tmp = gameObject.GetComponent<TMP_Text>();
            tmp.text = text;
            tmp.fontSize = size;
            tmp.fontStyle = style;
            tmp.color = color;
            tmp.alignment = TextAlignmentOptions.MidlineLeft;
            tmp.raycastTarget = false;
            return tmp;
        }

        private static void Stretch(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }

        private static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path))
            {
                return;
            }

            string parent = System.IO.Path.GetDirectoryName(path).Replace('\\', '/');
            string folder = System.IO.Path.GetFileName(path);
            AssetDatabase.CreateFolder(parent, folder);
        }

        private static Color Hex(string hex)
        {
            return ColorUtility.TryParseHtmlString(hex, out Color color) ? color : Color.white;
        }
    }
}
#endif
```

- [ ] **Step 2: Refresh and compile**

Run through Unity MCP:

```text
assets-refresh options=ForceSynchronousImport
```

Expected: Unity compiles without C# errors.

- [ ] **Step 3: Build the scene using MCP script execution**

Run through Unity MCP `script-execute` with this full code:

```csharp
using Project.EditorTools;

public class BuildMainSceneRequest
{
    public static void Main()
    {
        MainSceneExampleUiBuilder.BuildMainScene();
    }
}
```

Expected: Unity logs `Built main ExampleUI scene at Assets/_Project/Scenes/Main.unity` and the scene asset exists.

- [ ] **Step 4: Open the generated scene**

Run through Unity MCP:

```text
scene-open sceneRef.assetPath=Assets/_Project/Scenes/Main.unity loadSceneMode=Single
```

Expected: `Main` scene is open and active.

- [ ] **Step 5: Inspect the scene hierarchy**

Run through Unity MCP:

```text
scene-get-data openedSceneName=Main includeRootGameObjects=true includeChildrenDepth=4 includeBounds=false includeData=false
```

Expected hierarchy contains `EventSystem`, `MainApp/Canvas/MainLayout/SidebarPanel`, `MainApp/Canvas/MainLayout/ContentPanel`, `Workspace`, `FlowchartPanel`, `VariableTablePanel`, and `TerminalPanel`.

- [ ] **Step 6: Commit**

```bash
git add Assets/_Project/Scripts/Editor/MainSceneExampleUiBuilder.cs Assets/_Project/Scenes/Main.unity Assets/_Project/Scenes/Main.unity.meta
git commit -m "feat: build main example UI scene"
```

---

### Task 4: Verify Runtime Interaction In Unity

**Files:**
- Modify only if verification reveals a compile/runtime issue: `Assets/_Project/Scripts/CppLearning/CppSumSimulationController.cs`
- Modify only if scene wiring is wrong: `Assets/_Project/Scripts/Editor/MainSceneExampleUiBuilder.cs`

- [ ] **Step 1: Clear recent Unity logs if available**

Run through Unity MCP if the tool is enabled:

```text
console-clear-logs
```

Expected: console log cache is cleared. If the tool is unavailable, continue.

- [ ] **Step 2: Start Play Mode**

Run through Unity MCP:

```text
editor-application-set-state isPlaying=true
```

Expected: Unity enters Play Mode without compile errors.

- [ ] **Step 3: Trigger a single step by reflection or UI click equivalent**

If MCP supports component method calls directly, invoke `CppSumSimulationController.StepSimulation` on `MainApp/Canvas/MainLayout/ContentPanel/Workspace`. Otherwise use `script-execute`:

```csharp
using Project.CppLearning;
using UnityEngine;

public class StepMainSceneSimulation
{
    public static void Main()
    {
        CppSumSimulationController controller = Object.FindFirstObjectByType<CppSumSimulationController>();
        if (controller == null)
        {
            Debug.LogError("CppSumSimulationController not found.");
            return;
        }

        controller.StepSimulation();
        Debug.Log("Stepped C++ sum simulation once.");
    }
}
```

Expected: Unity logs `Stepped C++ sum simulation once.` and the first flowchart node becomes active.

- [ ] **Step 4: Run the full demo**

Run through Unity MCP `script-execute`:

```csharp
using Project.CppLearning;
using UnityEngine;

public class RunMainSceneSimulation
{
    public static void Main()
    {
        CppSumSimulationController controller = Object.FindFirstObjectByType<CppSumSimulationController>();
        if (controller == null)
        {
            Debug.LogError("CppSumSimulationController not found.");
            return;
        }

        controller.RunSimulation();
        Debug.Log("Started C++ sum simulation demo.");
    }
}
```

Expected: Unity logs `Started C++ sum simulation demo.` and the UI advances through all nodes during Play Mode.

- [ ] **Step 5: Capture a screenshot**

Run through Unity MCP:

```text
screenshot-game-view
```

Expected: screenshot shows dark navy sidebar, white header controls, flowchart panel, variable table, and terminal panel matching the ExampleUI structure.

- [ ] **Step 6: Stop Play Mode**

Run through Unity MCP:

```text
editor-application-set-state isPlaying=false
```

Expected: Unity exits Play Mode cleanly.

- [ ] **Step 7: Check logs for errors**

Run through Unity MCP:

```text
console-get-logs maxEntries=50 logTypeFilter=Error includeStackTrace=false
```

Expected: no errors related to the generated scene, `CppSumSimulationController`, missing TextMeshPro references, or null button references.

- [ ] **Step 8: Commit fixes if required**

If any script or scene fixes were necessary:

```bash
git add Assets/_Project/Scripts/CppLearning Assets/_Project/Scripts/Editor Assets/_Project/Scenes/Main.unity Assets/_Project/Scenes/Main.unity.meta
git commit -m "fix: wire main c++ learning scene interaction"
```

If no fixes were necessary, skip this commit.

---

### Task 5: Final Verification

**Files:**
- No expected file changes.

- [ ] **Step 1: Run C++ sum state tests**

Run through Unity MCP:

```text
tests-run testMode=EditMode testClass=Project.Tests.EditMode.CppSumSimulationStateTests includePassingTests=true includeMessages=true
```

Expected: all tests pass.

- [ ] **Step 2: Open the main scene**

Run through Unity MCP:

```text
scene-open sceneRef.assetPath=Assets/_Project/Scenes/Main.unity loadSceneMode=Single
```

Expected: `Main` scene opens successfully.

- [ ] **Step 3: Verify scene data**

Run through Unity MCP:

```text
scene-get-data openedSceneName=Main includeRootGameObjects=true includeChildrenDepth=3 includeBounds=false includeData=false
```

Expected: scene includes the saved real GameObject hierarchy, not just a runtime-only builder object.

- [ ] **Step 4: Verify git status only shows intentional changes**

Run:

```bash
git status --short
```

Expected: no uncommitted changes from this plan, or only unrelated pre-existing Unity project files already present before the work.

---

## Self-Review

- Spec coverage: The plan reads and applies `docs/ExampleUI`, creates `Assets/_Project/Scenes/Main.unity`, implements the `Hoc lap trinh C++` first module, adds code and components, and verifies through Unity MCP.
- Placeholder scan: No `TBD`, `TODO`, or unspecified implementation steps remain. Code snippets include full file contents for new scripts.
- Type consistency: `CppSumSimulationState`, `CppSumSimulationController`, `CppSumStep`, and `MainSceneExampleUiBuilder` names match across tests, runtime code, builder code, and MCP execution snippets.
