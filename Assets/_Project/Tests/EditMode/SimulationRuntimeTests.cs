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
