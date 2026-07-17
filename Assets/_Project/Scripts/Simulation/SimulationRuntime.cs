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
