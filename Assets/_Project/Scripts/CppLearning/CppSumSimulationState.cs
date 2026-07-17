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
