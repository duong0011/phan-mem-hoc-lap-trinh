# Main Scene Manual UI Prototype Design

## Goal

Build the first production-style Unity scene for the educational simulation software. The scene should be a real hierarchy of GameObjects and attached components, not only a runtime-generated mockup. It will show the main application layout, Learning Dashboard button style, and the first working vertical slice: a C++ flowchart simulation for calculating the sum of two numbers.

## Scope

This design focuses on one main scene and one runnable lesson. It does not attempt to finish every future module. Non-primary modules appear as clear placeholder panels so the application already feels complete and ready for later expansion.

Included:

- Create or replace a main scene under `Assets/_Project/Scenes`.
- Build the UI as real GameObjects under a Canvas.
- Attach existing project components where practical.
- Use a Learning Dashboard visual style for sidebar and action buttons.
- Implement the `Tinh tong hai so` vertical slice with flowchart, variables, output, explanation, and controls.
- Save the scene and verify it through Unity MCP.

Not included:

- C++ compilation or execution.
- Full lesson authoring tools.
- Full algorithm library beyond the first sum example.
- Account, server sync, or online features.

## Scene Structure

The main scene will contain:

```text
EventSystem
MainApp
  Canvas
    MainLayout
      SidebarPanel
        AppTitle
        FeatureButtonRoot
      ContentPanel
        HeaderText
        PanelRoot
          OverviewPanel
          CppLearningPanel
          AlgorithmSimulationPanel
          OperatingSystemPracticePanel
          ApplicationToolsPanel
          VirtualLabsPanel
          InteractiveProgrammingPanel
          QuizPanel
          ProgressPanel
          GuidePanel
```

The layout uses a fixed-width left sidebar and a responsive right content area. The default selected feature is `Hoc lap trinh C++` so the first visible screen demonstrates the working flowchart lesson immediately.

## Visual Design

The UI uses the Learning Dashboard style:

- Sidebar background: dark navy.
- Content background: soft blue-gray or off-white.
- Sidebar buttons: rounded, high contrast, readable from classroom distance.
- Active sidebar button: cyan/blue highlight with stronger contrast and a visible selected state.
- Action controls: `Run demo` as primary, `Step` as secondary, `Reset` as neutral.
- Flowchart nodes: white cards with clear borders and active-step highlight.

This style matches an educational dashboard, stays serious enough for classroom use, and gives students a clear visual hierarchy.

## Components

Use existing scripts as much as possible:

- `MainLayoutController` selects the active feature.
- `FeatureSidebarView` builds or manages the sidebar menu.
- `FeatureButtonView` applies button labels and active states.
- `ContentAreaController` switches visible panels.
- `BasePanel` is the shared show/hide contract.
- `StaticFeaturePanel` powers placeholder feature panels.
- `SimulationPanel`, `SimulationController`, `FlowchartView`, `VariableTableView`, and `OutputPanelView` are used for the C++ learning panel if their serialized dependencies can be wired safely.

If an existing component is not ready for direct scene wiring, the scene builder may create the visual GameObjects and attach only the stable components first. The result should still be a real scene hierarchy that can be edited in Inspector.

## C++ Sum Vertical Slice

The first lesson is `Tinh tong hai so`:

- Input: `a = 3`, `b = 5`.
- Process: `sum = a + b`.
- Output: `Tong = 8`.
- Flowchart: `Start -> Input a,b -> Process sum = a + b -> Output Tong = 8 -> End`.

Controls:

- `Step`: advance one step and update active node, variables, output, and explanation.
- `Reset`: return to the first state and clear derived values/output.
- `Run demo`: advance through the full flow quickly or instantly for prototype verification.

Panels:

- Flowchart area in the main content region.
- Variable table on the right side of the simulation panel.
- Output area below variables.
- Explanation area for the current step.

## Data Flow

The scene starts with `MainLayoutController` selecting the default feature. The sidebar sends feature selections to the layout controller. The content controller hides all inactive panels and shows the matching panel.

Within the C++ panel, the simulation controls update the current step. Each step refreshes:

- Active flowchart node highlight.
- Variable values.
- Output text.
- Explanation text.

The prototype may use hardcoded lesson data for this first slice, but the UI structure should leave room for replacing it with `LessonData`, `FlowchartData`, and `SimulationStepData` later.

## Error Handling

- Missing component references should log clear Unity warnings or errors.
- Scene-building scripts should create required parents before child objects.
- If TextMeshPro resources are missing, the scene should still fail visibly with logs rather than silently creating blank controls.
- If a panel binding is missing, content navigation should warn and keep the current UI stable.

## Testing And Verification

Verification should include:

- Refresh/compile the Unity project.
- Open the main scene.
- Confirm no compile errors in Unity logs.
- Confirm the scene contains `Canvas`, `SidebarPanel`, `ContentPanel`, and the C++ learning panel.
- Enter Play Mode or trigger the relevant scene setup through MCP.
- Verify sidebar button active state changes.
- Verify `Step`, `Reset`, and `Run demo` update the C++ sum flowchart state.
- Capture a screenshot if the MCP screenshot tools are available.

## Implementation Notes

The preferred implementation path is to use a Unity editor script or MCP `script-execute` call to construct the scene through Unity APIs. This keeps the final result as editable GameObjects while reducing manual serialization mistakes. After the scene is generated and saved, later iterations can extract repeated UI pieces into prefabs.

## Scene Path Decision

Use `Assets/_Project/Scenes/Main.unity` as the main scene for this prototype. If the folder does not exist yet, create it during implementation. Existing Unity starter scenes are not the target scene for this work.
