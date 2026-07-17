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
