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
