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
