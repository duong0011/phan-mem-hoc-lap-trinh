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
            UnwireButtons();

            inputAField = inputA;
            inputBField = inputB;
            runButton = run;
            stepButton = step;
            resetButton = reset;
            nodeBackgrounds = nodes ?? new List<Image>();
            valueAText = valueA;
            valueBText = valueB;
            valueSumText = valueSum;
            consoleText = console;
            explanationText = explanation;
            statusBadgeText = statusBadge;

            WireButtons();
            ResetSimulation();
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

        private void OnDestroy()
        {
            StopRunRoutine();
            UnwireButtons();
        }

        private void UnwireButtons()
        {
            if (runButton != null)
            {
                runButton.onClick.RemoveListener(RunSimulation);
            }

            if (stepButton != null)
            {
                stepButton.onClick.RemoveListener(StepSimulation);
            }

            if (resetButton != null)
            {
                resetButton.onClick.RemoveListener(ResetSimulation);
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
            if (nodeBackgrounds == null)
            {
                return;
            }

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
